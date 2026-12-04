using System.Collections.Generic;
using UnityEngine;

// Topun sahadaki durumu: hangi bölgede, hangi kulvarda, yerde mi havada mı, duran top var mı.
public enum Zone { OwnHalf, Midfield, FinalThird, Box }
public enum Lane { Left, Center, Right }
public enum BallHeight { Ground, Air, OneOnOne }
public enum SetPiece { None, Corner, FreeKick, Penalty, ThrowIn }
public enum ShotOutcome { Goal, Save, Corner, Post, Wide }

public struct PlayState
{
    public Zone zone;
    public Lane lane;
    public BallHeight ball;
    public SetPiece setPiece;
    public string lastCard;   // bir önceki başarılı kart (ofsayt riski vb. için)
    public int passStreak;    // rakip yarı sahada art arda oynanan pas sayısı: savunmanın baskısı (pres)

    // Santra: maç başı ve golden sonra, orta sahadan
    public static PlayState Kickoff => new PlayState { zone = Zone.Midfield, lane = Lane.Center, ball = BallHeight.Ground };
    // Kaleci oyunu başlatır (kurtarış, aut, atak baştan): kendi yarı sahadan
    public static PlayState GoalKick => new PlayState { zone = Zone.OwnHalf, lane = Lane.Center, ball = BallHeight.Ground };

    public bool OnWing => lane != Lane.Center;
    public bool InOpponentHalf => zone >= Zone.FinalThird;

    public string Describe()
    {
        string z = zone == Zone.OwnHalf ? "Kendi yarı saha" : zone == Zone.Midfield ? "Orta saha" : zone == Zone.FinalThird ? "Hücum bölgesi" : "Ceza sahası";
        string l = lane == Lane.Left ? "sol kanat" : lane == Lane.Right ? "sağ kanat" : "merkez";
        string b = ball == BallHeight.Air ? "top havada" : ball == BallHeight.OneOnOne ? "kaleciyle karşı karşıya" : "top yerde";
        string sp = setPiece == SetPiece.None ? "" : ", " + SetPieceName(setPiece);
        return $"{z}, {l}, {b}{sp}";
    }

    public static string SetPieceName(SetPiece sp)
    {
        switch (sp)
        {
            case SetPiece.Corner: return "korner";
            case SetPiece.FreeKick: return "serbest vuruş";
            case SetPiece.Penalty: return "penaltı";
            case SetPiece.ThrowIn: return "taç";
            default: return "";
        }
    }
}

// Her kartın gerçek futboldaki mantığı: nereden oynanabilir, sonunda top nerede olur,
// maçta ne sıklıkla görülür, şutsa gol ihtimali. Kart dağıtımı, başarı ve şut sonucu buradan.
public static class CardRules
{
    enum LaneReq { Any, Wing, Center }

    static readonly Zone[] AllZones = { Zone.OwnHalf, Zone.Midfield, Zone.FinalThird, Zone.Box };
    static readonly BallHeight[] GroundOnly = { BallHeight.Ground };
    static readonly BallHeight[] AirOnly = { BallHeight.Air };
    static readonly BallHeight[] AnyBall = { BallHeight.Ground, BallHeight.Air, BallHeight.OneOnOne };

    class Rule
    {
        public Zone[] zones = AllZones;
        public BallHeight[] balls = GroundOnly;
        public LaneReq lane = LaneReq.Any;
        public SetPiece setPiece = SetPiece.None;   // duran top kartı ise hangi duran top
        public bool shot;
        public float xg;       // şutsa gol ihtimali
        public bool forward;   // ileri pas: sonrasında ofsayt riski
        public float weight;   // gerçek maçta görülme sıklığı
        public System.Func<PlayState, PlayState> apply;
    }

    static Zone Up(Zone z, Zone max = Zone.Box) => (Zone)Mathf.Min((int)z + 1, (int)max);
    static Zone Down(Zone z) => (Zone)Mathf.Max((int)z - 1, 0);
    static Lane RandomWing() => Random.value < 0.5f ? Lane.Left : Lane.Right;
    static Lane Drift(Lane l)
    {
        // kısa paslarla top kulvar değiştirebilir
        float r = Random.value;
        if (l == Lane.Center) return r < 0.25f ? Lane.Left : r < 0.5f ? Lane.Right : Lane.Center;
        return r < 0.3f ? Lane.Center : l;
    }

    static PlayState With(PlayState s, Zone z, Lane l, BallHeight b) { s.zone = z; s.lane = l; s.ball = b; return s; }

    static readonly Dictionary<string, Rule> rules = new Dictionary<string, Rule>
    {
        // ---------- PAS ----------
        ["Geri Pas"] = new Rule { weight = 5,
            apply = s => With(s, Down(s.zone), Lane.Center, BallHeight.Ground) },
        ["Kısa Pas"] = new Rule { weight = 10,
            apply = s => With(s, s.zone == Zone.Box ? Zone.Box : Up(s.zone, Zone.FinalThird), Drift(s.lane), BallHeight.Ground) },
        ["Göğüs Kontrolü"] = new Rule { zones = new[] { Zone.Midfield, Zone.FinalThird, Zone.Box }, balls = AirOnly, weight = 4,
            apply = s => With(s, s.zone, s.lane, BallHeight.Ground) },
        ["Uzun Pas"] = new Rule { zones = new[] { Zone.OwnHalf, Zone.Midfield }, weight = 4, forward = true,
            // uzun top bir hat atlar: kendi yarıdan orta sahaya, orta sahadan hücum bölgesine; top havada gelir
            apply = s => With(s, Up(s.zone, Zone.FinalThird), Random.value < 0.6f ? RandomWing() : Lane.Center, BallHeight.Air) },
        ["Çapraz Pas"] = new Rule { zones = new[] { Zone.Midfield, Zone.FinalThird }, weight = 4,
            apply = s => With(s, s.zone, s.lane == Lane.Left ? Lane.Right : s.lane == Lane.Right ? Lane.Left : RandomWing(), BallHeight.Ground) },
        ["Ara Pası"] = new Rule { zones = new[] { Zone.Midfield, Zone.FinalThird }, weight = 4, forward = true,
            apply = s => s.zone == Zone.Midfield ? With(s, Zone.FinalThird, s.lane, BallHeight.Ground) : With(s, Zone.Box, Lane.Center, BallHeight.OneOnOne) },
        ["Duvar Pası"] = new Rule { zones = new[] { Zone.FinalThird }, lane = LaneReq.Center, weight = 3,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Ground) },

        // ---------- ASİST ----------
        ["Kanat Ortası"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, lane = LaneReq.Wing, weight = 5,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Air) },
        ["Kafa Pası"] = new Rule { zones = new[] { Zone.Midfield, Zone.FinalThird, Zone.Box }, balls = AirOnly, weight = 3,
            apply = s => With(s, Up(s.zone), s.zone == Zone.Midfield ? s.lane : Lane.Center, BallHeight.Ground) },
        ["Topuk Pası"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, weight = 2,
            apply = s => With(s, Zone.Box, s.lane, BallHeight.Ground) },
        ["Yerden Orta"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, lane = LaneReq.Wing, weight = 3,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Ground) },
        ["Gol Pası"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, weight = 3, forward = true,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.OneOnOne) },

        // ---------- ATAK (şut: sonucu ResolveShot belirler) ----------
        ["Uzaktan Şut"] = new Rule { zones = new[] { Zone.FinalThird }, shot = true, xg = 0.12f, weight = 3 },
        ["Plase Şut"] = new Rule { zones = new[] { Zone.Box }, balls = new[] { BallHeight.Ground, BallHeight.OneOnOne }, shot = true, xg = 0.36f, weight = 5 },
        ["Tek Vuruş"] = new Rule { zones = new[] { Zone.Box }, shot = true, xg = 0.32f, weight = 4 },
        ["Kafa Vuruşu"] = new Rule { zones = new[] { Zone.Box }, balls = AirOnly, shot = true, xg = 0.30f, weight = 4 },
        ["Vole"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, balls = AirOnly, shot = true, xg = 0.26f, weight = 3 },
        ["Aşırtma"] = new Rule { zones = new[] { Zone.FinalThird, Zone.Box }, balls = new[] { BallHeight.OneOnOne }, shot = true, xg = 0.42f, weight = 2 },
        ["Röveşata"] = new Rule { zones = new[] { Zone.Box }, balls = AirOnly, shot = true, xg = 0.22f, weight = 1 },

        // ---------- DURAN TOP (sadece ilgili duran topta ele gelir) ----------
        ["Korner"] = new Rule { setPiece = SetPiece.Corner, balls = AnyBall, weight = 6,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Air) },
        ["Kısa Korner"] = new Rule { setPiece = SetPiece.Corner, balls = AnyBall, weight = 2,
            apply = s => With(s, Zone.FinalThird, s.lane, BallHeight.Ground) },
        ["Serbest Vuruş"] = new Rule { setPiece = SetPiece.FreeKick, balls = AnyBall, shot = true, xg = 0.14f, weight = 2 },
        // serbest vuruş her zaman şut değil: kısa pas ya da kanada pasla da kullanılır
        ["Kısa Serbest Vuruş"] = new Rule { setPiece = SetPiece.FreeKick, balls = AnyBall, weight = 4,
            apply = s => With(s, s.zone, Drift(s.lane), BallHeight.Ground) },
        ["Serbest Vuruş Pası"] = new Rule { setPiece = SetPiece.FreeKick, balls = AnyBall, weight = 3,
            apply = s => With(s, s.zone, s.OnWing ? s.lane : RandomWing(), BallHeight.Ground) },
        ["Serbest Vuruş Ortası"] = new Rule { setPiece = SetPiece.FreeKick, balls = AnyBall, weight = 4,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Air) },
        ["Penaltı"] = new Rule { setPiece = SetPiece.Penalty, balls = AnyBall, shot = true, xg = 0.76f, weight = 1 },
        ["Taç Atışı"] = new Rule { setPiece = SetPiece.ThrowIn, balls = AnyBall, weight = 5,
            apply = s => With(s, s.zone, s.lane, BallHeight.Ground) },
        ["Uzun Taç"] = new Rule { setPiece = SetPiece.ThrowIn, zones = new[] { Zone.FinalThird }, balls = AnyBall, weight = 2,
            apply = s => With(s, Zone.Box, Lane.Center, BallHeight.Air) },
    };

    static readonly HashSet<string> SafeCards = new HashSet<string> { "Kısa Pas", "Geri Pas" };

    // ----- Sorgular -----

    public static bool Fits(CardData card, PlayState s)
    {
        if (card == null || card.isNegative) return false;
        if (!rules.TryGetValue(card.cardName, out var r)) return s.setPiece == SetPiece.None && !card.isSetPiece && FallbackFits(card, s);
        if (r.setPiece != s.setPiece) return false;   // duran topta sadece o duran topun kartları, normal oyunda hiçbiri
        if (System.Array.IndexOf(r.zones, s.zone) < 0) return false;
        if (System.Array.IndexOf(r.balls, s.ball) < 0) return false;
        if (r.lane == LaneReq.Wing && !s.OnWing) return false;
        if (r.lane == LaneReq.Center && s.OnWing) return false;
        return true;
    }

    public static bool IsShot(CardData card)
        => card != null && (rules.TryGetValue(card.cardName, out var r) ? r.shot : card.cardType == CardType.Attack);

    public static PlayState Apply(CardData card, PlayState s)
    {
        PlayState next = s;
        if (rules.TryGetValue(card.cardName, out var r) && r.apply != null) next = r.apply(s);
        else next.zone = Up(s.zone);
        next.setPiece = SetPiece.None;
        next.lastCard = card.cardName;
        // Pres: rakip yarı sahada her pas savunmanın baskısını artırır; top kendi yarına dönerse baskı kırılır
        next.passStreak = s.InOpponentHalf && next.InOpponentHalf ? s.passStreak + 1 : 0;
        return next;
    }

    // Şutun sonucu: kartın gol ihtimali (bire birde artar); gol değilse kurtarış, korner, direk ya da aut.
    public static ShotOutcome ResolveShot(CardData card, PlayState s)
    {
        float xg = rules.TryGetValue(card.cardName, out var r) ? r.xg : 0.3f;
        if (s.ball == BallHeight.OneOnOne && card.cardName != "Aşırtma") xg += 0.12f;

        if (Random.value < xg) return ShotOutcome.Goal;
        float m = Random.value;
        if (s.setPiece == SetPiece.Penalty)   // penaltıda korner olmaz
            return m < 0.6f ? ShotOutcome.Save : m < 0.75f ? ShotOutcome.Post : ShotOutcome.Wide;
        return m < 0.45f ? ShotOutcome.Save : m < 0.70f ? ShotOutcome.Corner : m < 0.80f ? ShotOutcome.Post : ShotOutcome.Wide;
    }

    // Top el değiştirince yeni hücum eden takımın gözünden aynı nokta:
    // kendi yarında kaybedilen top rakibin hücum bölgesindedir; kulvarlar ters döner.
    public static PlayState Mirror(PlayState s)
    {
        Zone z;
        switch (s.zone)
        {
            case Zone.OwnHalf: z = Zone.FinalThird; break;
            case Zone.Midfield: z = Zone.Midfield; break;
            default: z = Zone.OwnHalf; break;   // hücum bölgesi / ceza sahası → rakibin kendi yarısı
        }
        Lane l = s.lane == Lane.Left ? Lane.Right : s.lane == Lane.Right ? Lane.Left : Lane.Center;
        return new PlayState { zone = z, lane = l, ball = BallHeight.Ground };
    }

    static bool IsForward(string cardName) => cardName != null && rules.TryGetValue(cardName, out var r) && r.forward;

    // Listede olmayan yeni kartlar için türe göre kaba kural
    static bool FallbackFits(CardData card, PlayState s)
    {
        switch (card.cardType)
        {
            case CardType.Pass: return s.ball == BallHeight.Ground && s.zone != Zone.Box;
            case CardType.Assist: return s.zone >= Zone.FinalThird;
            case CardType.Attack:
            case CardType.Shot: return s.zone == Zone.Box;
            default: return true;
        }
    }

    static float Weight(CardData c) => rules.TryGetValue(c.cardName, out var r) ? r.weight : 2f;

    // Olumsuz kartların bağlama göre ağırlığı
    static float NegativeWeight(CardData c, PlayState s)
    {
        switch (c.cardName)
        {
            case "Ofsayt": return IsForward(s.lastCard) ? 4f : 0f;                 // sadece ileri pastan sonra
            case "Kötü Kontrol": return (s.ball == BallHeight.Air ? 4f : 1f) + s.passStreak * 0.3f;   // havadan gelen top zor kontrol edilir; baskı altında da
            case "Faul": return s.zone == Zone.Midfield ? 3f : 1.5f;                // orta saha mücadelesi
            case "Sarı Kart": return s.zone == Zone.Midfield ? 2f : 1f;
            case "Kırmızı Kart": return 0.3f;                                        // çok nadir
            case "Sakatlık": return 0.5f;
            // Baskı kartları: sadece rakip yarı sahada pas dönerken gelir, her pasla sıklaşır
            case "Araya Girme": return s.passStreak * 1.3f;
            case "Top Kapma": return s.passStreak * 0.9f;
            default: return 1f;
        }
    }

    // ----- El dağıtımı -----
    // Normal oyun: 3 uyumlu + 1 güvenli + 1 risk. Duran top: sadece o duran topun kartları.
    const float RiskIsNegativeChance = 0.6f;
    public const int PressureHigh = 3;   // bu kadar pastan sonra rakip baskıyı artırır (2 risk kartı)
    public const int PressureMax = 5;    // yoğun pres (3 risk kartı)

    public static List<CardData> DealHand(List<CardData> deck, List<CardData> setPieces, PlayState s, int size)
    {
        var hand = new List<CardData>(size);

        if (s.setPiece != SetPiece.None && setPieces != null)
        {
            var options = setPieces.FindAll(c => Fits(c, s));
            while (hand.Count < size && options.Count > 0) hand.Add(PickWeighted(options, Weight, hand));
            if (hand.Count == size) { Shuffle(hand); return hand; }
            hand.Clear();   // duran top kartı tanımsızsa normal dağıtıma düş
        }

        var compatible = deck.FindAll(c => Fits(c, s));
        var safe = compatible.FindAll(c => SafeCards.Contains(c.cardName));
        var attacking = compatible.FindAll(c => !SafeCards.Contains(c.cardName));
        var negatives = deck.FindAll(c => c.isNegative);
        var incompatible = deck.FindAll(c => !c.isNegative && !Fits(c, s));

        // Baskı (pres): rakip yarı sahada pas döndükçe ele daha çok risk kartı gelir
        int pressure = s.passStreak;
        int riskCount = 1 + (pressure >= PressureHigh ? 1 : 0) + (pressure >= PressureMax ? 1 : 0);   // 1, 2, 3
        int compatCount = 4 - riskCount;                                                                // 3, 2, 1
        float negChance = Mathf.Min(0.95f, RiskIsNegativeChance + 0.1f * pressure);

        // uyumlu kartlar: önce hücumu ilerleten farklı kartlar, yetmezse diğer uyumlu kartlar (tekrar etmeden)
        for (int i = 0; i < compatCount && compatible.Count > 0; i++)
        {
            var pick = PickFrom(attacking, Weight, hand) ?? PickWeighted(compatible, Weight, hand);
            hand.Add(pick);
        }

        // 1 güvenli kart: kısa / geri pas; yoksa bir uyumlu kart daha
        if (safe.Count > 0) hand.Add(PickWeighted(safe, Weight, hand));
        else if (compatible.Count > 0) hand.Add(PickWeighted(compatible, Weight, hand));

        // risk kartları: bağlama uygun olumsuz kart ya da duruma uymayan bir kart
        for (int i = 0; i < riskCount; i++)
        {
            CardData risk = null;
            if (Random.value < negChance) risk = PickWeighted(negatives, c => NegativeWeight(c, s), hand);
            if (risk == null && incompatible.Count > 0) risk = PickWeighted(incompatible, Weight, hand);
            if (risk != null) hand.Add(risk);
        }

        // eksik kalırsa (çok dar durumlarda) uyumlu kartlarla tamamla
        while (hand.Count < size && compatible.Count > 0) hand.Add(PickWeighted(compatible, Weight, null));
        while (hand.Count < size && deck.Count > 0) hand.Add(deck[Random.Range(0, deck.Count)]);

        Shuffle(hand);
        return hand;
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
    static CardData PickWeighted(List<CardData> pool, System.Func<CardData, float> weight, List<CardData> avoid)
    {
        CardData pick = PickFrom(pool, weight, avoid);
        return pick != null ? pick : PickFrom(pool, weight, null);
    }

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
        return last;   // kayan nokta yuvarlaması
    }
}
