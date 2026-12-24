using System.Collections.Generic;
using UnityEngine;

// Oyundaki kart destesi: 5 bölgeye göre Pas, Asist, Atak ve Olumsuz kartlar; ayrıca duran top kartları.
// Bağlantılar: Kombo(...) ile hangi karttan sonra oynanınca kombo olduğu yazılır.
public static class CardLibrary
{
    const Zone D = Zone.Defense, DM = Zone.DefensiveMid, M = Zone.Midfield, A = Zone.Attack, F = Zone.FinalAttack;

    public static List<CardData> CreateDeck() => new List<CardData>
    {
        // ---------- 1. KALE ----------
        Card("Kaleci Pası", "Kaleci topu stopere verir; kısa ve güvenli.", CardType.Pass, 3, 6).Cost(1).In(D).Stay().Safe(),
        Card("Stoper Pası", "Stoper topu ön savunmaya taşır.", CardType.Pass, 4, 6).Cost(1).In(D).Next().Combo("Kaleci Pası"),
        Card("Uzun Top", "Savunmadan hücum sahasına uzun top.", CardType.Pass, 5, 3).Cost(3).In(D, DM).To(A, LaneMove.Wing, BallHeight.Air).Forward(),
        Card("Degaj", "Kaleci ya da stoper topu uzağa gönderir; kontrolü zor.", CardType.Pass, 3, 4).Cost(1).In(D).Ball(BallReq.Any).To(M, LaneMove.Drift, BallHeight.Air),

        // ---------- 2. DEFANS ----------
        Card("Ön Libero Pası", "Ön libero oyunu merkezden orta sahaya taşır.", CardType.Pass, 4, 6).Cost(3).In(DM).Next(LaneMove.Center).Safe().Combo("Stoper Pası"),
        Card("Kanat Açılımı", "Top kanattaki beke açılır.", CardType.Pass, 4, 5).Cost(3).In(DM).Next(LaneMove.Wing).Combo("Stoper Pası"),
        Card("Top Taşıma", "Oyuncu topu sürerek orta sahaya çıkar.", CardType.Pass, 5, 5).Cost(3).In(DM).Next().Combo("Stoper Pası"),
        Card("Dikine Pas", "Hatları geçen dikine pas; hücum sahasına.", CardType.Pass, 6, 3).Cost(5).In(DM, M).Lane(LaneReq.Center).To(A, LaneMove.Center).Forward(),

        // ---------- 3. ORTA SAHA ----------
        Card("Kısa Pas", "Yakındaki oyuncuya güvenli pas; top bölgede kalır.", CardType.Pass, 3, 7).Cost(3).In(M, A).Stay(LaneMove.Drift).Safe(),
        Card("Göğüsle Kontrol", "Havadan gelen topu göğsüyle yere indirir.", CardType.Pass, 4, 4).Cost(3).In(M, A).Ball(BallReq.Air).Stay().Combo("Degaj", "Uzun Top"),
        Card("Çapraz Pas", "Oyunu diğer kanada çevirir, hücum sahasına.", CardType.Pass, 5, 4).Cost(5).In(M).Next(LaneMove.Switch),
        Card("Duvar Pası", "Ver-kaç ile savunmayı geçer.", CardType.Assist, 6, 4).Cost(5).In(M, A).Lane(LaneReq.Center).Next(LaneMove.Center).Combo("Ön Libero Pası", "Top Taşıma", "Dikine Pas"),
        Card("Ara Pası", "Savunma arkasına ara pası; forvet sahasına.", CardType.Assist, 7, 4).Cost(7).In(M, A).To(F, LaneMove.Center).Forward().Combo("Duvar Pası"),

        // ---------- 4. HÜCUM SAHASI ----------
        Card("Bindirme", "Bek kanattan bindirip çizgiye iner.", CardType.Pass, 5, 4).Cost(5).In(M, A).Lane(LaneReq.Wing).To(A).Combo("Kanat Açılımı"),
        Card("Bire Bir Çalım", "Merkezde adamını geçip ilerler.", CardType.Pass, 6, 3).Cost(5).In(M, A).Lane(LaneReq.Center).Next().Combo("Top Taşıma"),
        Card("Kafa İndirme", "Havadaki uzun topu arkadaşına indirir.", CardType.Assist, 6, 3).Cost(7).In(A).Ball(BallReq.Air).To(F, LaneMove.Center, BallHeight.Air).Combo("Uzun Top"),
        Card("Kanat Ortası", "Kanattan ceza sahasına havadan orta.", CardType.Assist, 6, 5).Cost(7).In(A).Lane(LaneReq.Wing).To(F, LaneMove.Center, BallHeight.Air).Combo("Bindirme", "Çapraz Pas"),
        Card("Yerden Orta", "Kanattan geriye, yerden çevirir.", CardType.Assist, 7, 4).Cost(7).In(A).Lane(LaneReq.Wing).To(F, LaneMove.Center).Combo("Bindirme", "Çapraz Pas"),
        Card("Uzaktan Şut", "Ceza sahası dışından sert şut.", CardType.Attack, 7, 3).Cost(7).In(A).Ball(BallReq.Any).Shot(0.10f).Combo("Dikine Pas"),

        // ---------- 5. FORVET SAHASI ----------
        Card("Plase Şut", "Köşeye yerden şut.", CardType.Attack, 8, 5).Cost(9).In(F).Shot(0.32f).Combo("Ara Pası", "Bire Bir Çalım"),
        Card("Tek Vuruş", "Topu yere değmeden kaleye gönderir.", CardType.Attack, 8, 4).Cost(9).In(F).Shot(0.30f).Combo("Yerden Orta"),
        Card("Kafa Vuruşu", "Ortaya kafayla son noktayı koyar.", CardType.Attack, 8, 4).Cost(9).In(F).Ball(BallReq.Air).Shot(0.28f).Combo("Kanat Ortası"),
        Card("Vole", "Havadan sert vuruş.", CardType.Attack, 9, 3).Cost(9).In(F).Ball(BallReq.Air).Shot(0.24f).Combo("Kafa İndirme"),
        Card("Rövaşata", "Akrobatik bitiriş.", CardType.Attack, 10, 1).Cost(9).In(F).Ball(BallReq.Air).Shot(0.20f),

        // ---------- OLUMSUZ: bölgeye özel ----------
        Negative("Hatalı Geri Pas", "Geri pas rakibe gitti.", NegativeEffect.Turnover, 3f, "Sadece kale bölgesinde gelir; rakip topu senin kalenin önünde kapar.").In(D),
        Negative("Pas Arası", "Rakip pas arasına girdi, kontraya çıkıyor.", NegativeEffect.CounterAttack, 3f, "Sadece defans bölgesinde gelir.").In(DM),
        Negative("Faul", "Orta saha mücadelesinde faul, top rakibe geçer.", NegativeEffect.Turnover, 3f, "Sadece orta sahada gelir.").In(M),
        Negative("Ofsayt", "Bayrak kalktı, atak durdu.", NegativeEffect.Turnover, 4f, "Hücum ve forvet sahasında, sadece ileri bir pastan sonra gelir.", NegativeTrigger.AfterForwardPass).In(A, F),
        Negative("Kaleci Çıkışı", "Kaleci önüne çıkıp topu aldı.", NegativeEffect.Turnover, 3f, "Sadece forvet sahasında gelir; rakip kendi savunmasından başlar.").In(F),

        // ---------- OLUMSUZ: genel ----------
        Negative("Sarı Kart", "Sert müdahale, hakem kartını çıkardı.", NegativeEffect.Turnover, 1.5f, "Her bölgede, ara sıra."),
        Negative("Kötü Kontrol", "Top ayaktan kaçtı, rakip kontraya çıkar.", NegativeEffect.CounterAttack, 1f, "Top havadayken sıklaşır; rakip baskısı arttıkça da.", NegativeTrigger.BallInAir),
        Negative("Kırmızı Kart", "Oyundan atıldın, rakip sayı üstünlüğüyle hücumda.", NegativeEffect.CounterAttack, 0.3f, "Çok nadir."),
        Negative("Sakatlık", "Oyun durdu, atak baştan kurulur.", NegativeEffect.Reset, 0.5f, "Nadir."),
        Negative("Araya Girme", "Rakip pas arasına girip topu kesti.", NegativeEffect.Turnover, 1.3f, "Sadece rakip yarıda art arda pas yaparken gelir; her pasla sıklaşır.", NegativeTrigger.Pressure),
        Negative("Top Kapma", "Rakip baskıyla topu kaptı, kontraya çıkıyor.", NegativeEffect.CounterAttack, 0.9f, "Sadece rakip yarıda art arda pas yaparken gelir; her pasla sıklaşır.", NegativeTrigger.Pressure),
    };

    // Duran top kartları: normal destede yok; korner, serbest vuruş, penaltı ve taç olunca ele gelir.
    public static List<CardData> CreateSetPieces() => new List<CardData>
    {
        Card("Korner", "Ceza sahasına korner ortası.", CardType.Assist, 6, 6).Cost(9).On(SetPiece.Corner).To(F, LaneMove.Center, BallHeight.Air),
        Card("Kısa Korner", "Kısa kullanıp kanattan yeniden kurar.", CardType.Pass, 4, 2).Cost(7).On(SetPiece.Corner).To(A, LaneMove.Keep),
        Card("Serbest Vuruş", "Barajın üstünden doğrudan kaleye.", CardType.Attack, 8, 2).Cost(7).On(SetPiece.FreeKick).Shot(0.14f),
        Card("Serbest Vuruş Ortası", "Serbest vuruştan ceza sahasına orta.", CardType.Assist, 6, 4).Cost(7).On(SetPiece.FreeKick).To(F, LaneMove.Center, BallHeight.Air),
        Card("Kısa Serbest Vuruş", "Kısa kullanıp yakındaki oyuncuya pas.", CardType.Pass, 3, 4).Cost(7).On(SetPiece.FreeKick).Stay(LaneMove.Drift),
        Card("Serbest Vuruş Pası", "Barajı geçmeden kanattaki oyuncuya pas.", CardType.Pass, 4, 3).Cost(7).On(SetPiece.FreeKick).Stay(LaneMove.Wing),
        Card("Penaltı", "Penaltı noktasından kaleciyle karşı karşıya.", CardType.Attack, 10, 1).Cost(9).On(SetPiece.Penalty).Shot(0.76f),
        Card("Taç Atışı", "Taçtan yakındaki oyuncuya.", CardType.Pass, 3, 5).Cost(1).On(SetPiece.ThrowIn).Stay(),
        Card("Uzun Taç", "Taçtan ceza sahasına uzun atış.", CardType.Assist, 5, 2).Cost(7).On(SetPiece.ThrowIn).In(A).To(F, LaneMove.Center, BallHeight.Air),
    };

    // ----- Kart kurucu -----

    static CardData Card(string name, string desc, CardType type, int power, float weight)
    {
        var c = ScriptableObject.CreateInstance<CardData>();
        c.id = $"Deck_{name}";
        c.cardName = name;
        c.description = desc;
        c.cardType = type;
        c.powerValue = power;
        c.weight = weight;
        return c;
    }

    static CardData Negative(string name, string desc, NegativeEffect effect, float weight, string note, NegativeTrigger trigger = NegativeTrigger.Always)
    {
        var c = Card(name, desc, CardType.Foul, 0, weight);
        c.isNegative = true;
        c.negativeEffect = effect;
        c.trigger = trigger;
        c.note = note;
        return c;
    }

    static CardData Cost(this CardData c, int morale) { c.moraleCost = morale; return c; }
    static CardData In(this CardData c, params Zone[] zones) { c.zones = zones; return c; }
    static CardData Ball(this CardData c, BallReq b) { c.ball = b; return c; }
    static CardData Lane(this CardData c, LaneReq l) { c.lane = l; return c; }
    static CardData On(this CardData c, SetPiece sp) { c.setPiece = sp; c.ball = BallReq.Any; return c; }
    static CardData Stay(this CardData c, LaneMove lane = LaneMove.Keep) { c.zoneMove = ZoneMove.Stay; c.laneMove = lane; return c; }
    static CardData Next(this CardData c, LaneMove lane = LaneMove.Keep) { c.zoneMove = ZoneMove.Next; c.laneMove = lane; return c; }
    static CardData To(this CardData c, Zone z, LaneMove lane = LaneMove.Keep, BallHeight ball = BallHeight.Ground)
    {
        c.zoneMove = ZoneMove.To;
        c.zoneTarget = z;
        c.laneMove = lane;
        c.ballOut = ball;
        return c;
    }
    static CardData Shot(this CardData c, float xg) { c.xg = xg; return c; }
    static CardData Forward(this CardData c) { c.forward = true; return c; }
    static CardData Safe(this CardData c) { c.safe = true; return c; }
    static CardData Combo(this CardData c, params string[] from) { c.comboFrom = from; return c; }
}
