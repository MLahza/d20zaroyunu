using System.Collections.Generic;
using UnityEngine;

// El dağıtımı. Normal oyun: uyumlu kartlar + 1 güvenli + risk kartları (baskı arttıkça çoğalır).
// Duran top: sadece o duran topun kartları.
public static class HandDealer
{
    const float RiskIsNegativeChance = 0.6f;
    public const int PressureHigh = 3;   // bu kadar pastan sonra rakip baskıyı artırır (2 risk kartı)
    public const int PressureMax = 5;    // yoğun pres (3 risk kartı)

    public static List<CardData> Deal(List<CardData> deck, List<CardData> setPieces, PlayState s, int size, MatchTeam team)
    {
        var hand = new List<CardData>(size);

        if (s.setPiece != SetPiece.None && setPieces != null)
        {
            var options = setPieces.FindAll(c => ZoneRules.Fits(c, s));
            while (hand.Count < size && options.Count > 0) hand.Add(Pick(options, Weight, hand));
            if (hand.Count == size) { Shuffle(hand); return hand; }
            hand.Clear();   // duran top kartı yoksa normal dağıtıma düş
        }

        var compatible = deck.FindAll(c => ZoneRules.Fits(c, s));
        var safe = compatible.FindAll(c => c.safe);
        var attacking = compatible.FindAll(c => !c.safe);
        var negatives = deck.FindAll(c => c.isNegative);
        var incompatible = deck.FindAll(c => !c.isNegative && !ZoneRules.Fits(c, s));

        int pressure = s.passStreak;
        int riskCount = 1 + (pressure >= PressureHigh ? 1 : 0) + (pressure >= PressureMax ? 1 : 0);   // 1, 2, 3
        if (Random.value < team.Talk.extraRisk) riskCount = Mathf.Min(riskCount + 1, 3);   // devre arası konuşması
        int compatCount = 4 - riskCount;                                                                // 3, 2, 1
        float negChance = Mathf.Min(0.95f, RiskIsNegativeChance + 0.1f * pressure);

        // kombo yapan kartlar öne alınır: zincir kurma şansı
        for (int i = 0; i < compatCount && compatible.Count > 0; i++)
            hand.Add(PickFrom(attacking, c => Weight(c) * (ComboRules.IsCombo(c, s) ? 2f + team.Talk.comboWeight : 1f), hand) ?? Pick(compatible, Weight, hand));

        if (safe.Count > 0) hand.Add(Pick(safe, Weight, hand));
        else if (compatible.Count > 0) hand.Add(Pick(compatible, Weight, hand));

        bool afterForward = deck.Exists(c => c.cardName == s.lastCard && c.forward);
        for (int i = 0; i < riskCount; i++)
        {
            CardData risk = null;
            if (Random.value < negChance) risk = Pick(negatives, c => NegativeWeight(c, s, afterForward), hand);
            if (risk == null && incompatible.Count > 0) risk = Pick(incompatible, Weight, hand);
            if (risk != null) hand.Add(risk);
        }

        while (hand.Count < size && compatible.Count > 0) hand.Add(Pick(compatible, Weight, null));
        while (hand.Count < size && deck.Count > 0) hand.Add(deck[Random.Range(0, deck.Count)]);

        Shuffle(hand);
        return hand;
    }

    static float Weight(CardData c) => c.weight;

    static float NegativeWeight(CardData c, PlayState s, bool afterForward)
    {
        if (c.zones.Length > 0 && System.Array.IndexOf(c.zones, s.zone) < 0) return 0f;
        switch (c.trigger)
        {
            case NegativeTrigger.AfterForwardPass: return afterForward ? c.weight : 0f;
            case NegativeTrigger.BallInAir: return c.weight * (s.ball == BallHeight.Air ? 4f : 1f) + s.passStreak * 0.3f;
            case NegativeTrigger.Pressure: return c.weight * s.passStreak;
            default: return c.weight;
        }
    }

    static void Shuffle(List<CardData> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // Ağırlıklı seçim; 'avoid' içindeki kartlar mümkünse tekrar seçilmez
    static CardData Pick(List<CardData> pool, System.Func<CardData, float> weight, List<CardData> avoid)
        => PickFrom(pool, weight, avoid) ?? PickFrom(pool, weight, null);

    static CardData PickFrom(List<CardData> pool, System.Func<CardData, float> weight, List<CardData> avoid)
    {
        float total = 0f;
        foreach (var c in pool) if (avoid == null || !avoid.Contains(c)) total += Mathf.Max(0f, weight(c));
        if (total <= 0f) return null;
        float r = Random.value * total;
        CardData last = null;
        foreach (var c in pool)
        {
            if (avoid != null && avoid.Contains(c)) continue;
            float w = Mathf.Max(0f, weight(c));
            if (w <= 0f) continue;
            last = c;
            r -= w;
            if (r <= 0f) return c;
        }
        return last;
    }
}
