using UnityEngine;

public enum TalkType { Fire, Calm, Tactic }
public enum TalkOutcome { Backfire, Weak, Good, Great }

// Konuşmanın ikinci yarıdaki etkisi
public struct TalkEffect
{
    public float xgBonus;         // kendi gol ihtimali
    public float concededXg;      // rakibin gol ihtimali
    public float extraRisk;       // ele fazladan riskli kart gelme ihtimali
    public float pressureResist;  // pasın rakip baskısını artırmama ihtimali
    public float comboWeight;     // kombo kartlarının ele gelme sıklığına ek

    public static TalkEffect None => default;
}

// Devre arası konuşmasının kuralları: zar bonusu, zarın sonucu ve etkisi.
public static class TeamTalk
{
    const float StatBase = 50f, StatPerPoint = 5f;   // takım ortalaması 50'nin üstündeki her 5 puan: zara +1
    const int ScoreBonus = 2;                        // skora uygun konuşma

    public static string Name(TalkType t) => t == TalkType.Fire ? "ATEŞLE" : t == TalkType.Calm ? "SAKİNLEŞTİR" : "TAKTİK VER";

    public static string Benefit(TalkType t) =>
        t == TalkType.Fire ? "Gol ihtimalin artar"
        : t == TalkType.Calm ? "Rakip baskısı daha yavaş birikir"
        : "Kombo kartları daha sık gelir";

    public static string Cost(TalkType t) =>
        t == TalkType.Fire ? "Eline daha çok riskli kart gelir"
        : t == TalkType.Calm ? "Gol ihtimalin biraz düşer"
        : "Rakibin gol ihtimali biraz artar";

    // Zar bonusu: konuşmaya uygun takım özelliği (güç, savunma, taktik) ve skor durumu
    public static int DiceBonus(TalkType t, MatchTeam team, int scoreDiff)
    {
        var avg = Formation.Average(team.Lineup);
        int stat = t == TalkType.Fire ? avg.x : t == TalkType.Calm ? avg.y : avg.z;
        bool fitsScore = t == TalkType.Fire ? scoreDiff < 0 : t == TalkType.Calm ? scoreDiff > 0 : scoreDiff == 0;
        return Mathf.Max(0, Mathf.RoundToInt((stat - StatBase) / StatPerPoint)) + (fitsScore ? ScoreBonus : 0);
    }

    public static TalkOutcome Outcome(int total) =>
        total <= 4 ? TalkOutcome.Backfire : total <= 9 ? TalkOutcome.Weak : total <= 17 ? TalkOutcome.Good : TalkOutcome.Great;

    public static string OutcomeText(TalkOutcome o) =>
        o == TalkOutcome.Backfire ? "<color=#ff6a5a>TERS TEPTİ!</color> Etkisi olmadı."
        : o == TalkOutcome.Weak ? "<color=#FFB347>ZAYIF KALDI.</color> Etkisi yarım."
        : o == TalkOutcome.Good ? "<color=#7CFC8A>TUTTU!</color> Takım seni dinledi."
        : "<color=#FFD84D>MÜTHİŞ KONUŞMA!</color> Etkisi iki kat.";

    // Zar sadece faydayı büyütür ya da küçültür, bedel hep aynıdır
    public static TalkEffect Effect(TalkType t, TalkOutcome o)
    {
        float k = o == TalkOutcome.Backfire ? 0f : o == TalkOutcome.Weak ? 0.5f : o == TalkOutcome.Good ? 1f : 2f;
        switch (t)
        {
            case TalkType.Fire: return new TalkEffect { xgBonus = 0.08f * k, extraRisk = 0.3f };
            case TalkType.Calm: return new TalkEffect { pressureResist = 0.35f * k, xgBonus = -0.03f };
            default: return new TalkEffect { comboWeight = 2f * k, concededXg = 0.03f };
        }
    }
}
