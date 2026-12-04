using System.Collections.Generic;
using UnityEngine;

// Oyundaki kart destesi: Pas (7), Asist (5), Atak (7) ve Olumsuz (8).
// Olumsuz kartlar da slota konmak zorunda; zar onların slotuna gelirse cezası uygulanır.
public static class CardLibrary
{
    public static List<CardData> CreateDeck() => new List<CardData>
    {
        // PAS (faz 1-2)
        Make("Geri Pas", "Topu geride güvenle tutar.", CardType.Pass, 3),
        Make("Kısa Pas", "Yakındaki oyuncuya güvenli pas.", CardType.Pass, 4),
        Make("Göğüs Kontrolü", "Havadan gelen topu göğsüyle yere indirir.", CardType.Pass, 4),
        Make("Uzun Pas", "Orta sahadan forvete uzun top.", CardType.Pass, 5),
        Make("Çapraz Pas", "Oyunu diğer kanada çevirir.", CardType.Pass, 5),
        Make("Ara Pası", "Savunma arkasına ara pası.", CardType.Pass, 6),
        Make("Duvar Pası", "Ver-kaç ile savunmayı geçer.", CardType.Pass, 6),

        // ASİST (faz 2-3)
        Make("Kanat Ortası", "Ceza sahasına orta açar.", CardType.Assist, 6),
        Make("Kafa Pası", "Havadaki topu arkadaşına indirir.", CardType.Assist, 6),
        Make("Topuk Pası", "Sürpriz topuk pasıyla golü hazırlar.", CardType.Assist, 7),
        Make("Yerden Orta", "Ceza sahasına yerden çevirir.", CardType.Assist, 7),
        Make("Gol Pası", "Kaleciyle karşı karşıya bırakan pas.", CardType.Assist, 8),

        // ATAK (faz 3)
        Make("Uzaktan Şut", "Ceza sahası dışından sert şut.", CardType.Attack, 7),
        Make("Plase Şut", "Köşeye yerden şut.", CardType.Attack, 8),
        Make("Kafa Vuruşu", "Ortaya kafayla son noktayı koyar.", CardType.Attack, 8),
        Make("Tek Vuruş", "Topu yere değmeden kaleye gönderir.", CardType.Attack, 8),
        Make("Vole", "Havadan sert vuruş.", CardType.Attack, 9),
        Make("Aşırtma", "Kalecinin üstünden lob vuruş.", CardType.Attack, 9),
        Make("Röveşata", "Akrobatik bitiriş.", CardType.Attack, 10),

        // OLUMSUZ (zar bu kartın slotuna gelirse)
        Negative("Ofsayt", "Bayrak kalktı, atak durdu.", NegativeEffect.Turnover),
        Negative("Faul", "Hücumda faul, top rakibe geçer.", NegativeEffect.Turnover),
        Negative("Sarı Kart", "Sert müdahale, hakem kartını çıkardı.", NegativeEffect.Turnover),
        Negative("Kötü Kontrol", "Top ayaktan kaçtı, rakip kontraya çıkar.", NegativeEffect.CounterAttack),
        Negative("Kırmızı Kart", "Oyundan atıldın, rakip sayı üstünlüğüyle hücumda.", NegativeEffect.CounterAttack),
        Negative("Sakatlık", "Oyun durdu, atak baştan kurulur.", NegativeEffect.Reset),
        // Baskı kartları: sadece rakip yarı sahada pas döndükçe ele gelir
        Negative("Araya Girme", "Rakip pas arasına girip topu kesti.", NegativeEffect.Turnover),
        Negative("Top Kapma", "Rakip baskıyla topu kaptı, kontraya çıkıyor.", NegativeEffect.CounterAttack),
    };

    // Duran top kartları: normal destede yok; korner, serbest vuruş, penaltı ve taç olunca ele gelir.
    public static List<CardData> CreateSetPieces() => new List<CardData>
    {
        MakeSetPiece("Korner", "Ceza sahasına korner ortası.", CardType.Assist, 6),
        MakeSetPiece("Kısa Korner", "Kısa kullanıp kanattan yeniden kurar.", CardType.Pass, 4),
        MakeSetPiece("Serbest Vuruş", "Barajın üstünden doğrudan kaleye.", CardType.Attack, 8),
        MakeSetPiece("Serbest Vuruş Ortası", "Serbest vuruştan ceza sahasına orta.", CardType.Assist, 6),
        MakeSetPiece("Kısa Serbest Vuruş", "Kısa kullanıp yakındaki oyuncuya pas.", CardType.Pass, 3),
        MakeSetPiece("Serbest Vuruş Pası", "Barajı geçmeden kanattaki oyuncuya pas.", CardType.Pass, 4),
        MakeSetPiece("Penaltı", "Penaltı noktasından kaleciyle karşı karşıya.", CardType.Attack, 10),
        MakeSetPiece("Taç Atışı", "Taçtan yakındaki oyuncuya.", CardType.Pass, 3),
        MakeSetPiece("Uzun Taç", "Taçtan ceza sahasına uzun atış.", CardType.Assist, 5),
    };

    static CardData MakeSetPiece(string name, string desc, CardType type, int power)
    {
        var c = Make(name, desc, type, power);
        c.isSetPiece = true;
        return c;
    }

    static CardData Negative(string name, string desc, NegativeEffect effect)
    {
        var c = Make(name, desc, CardType.Foul, 0);
        c.isNegative = true;
        c.negativeEffect = effect;
        return c;
    }

    static CardData Make(string name, string desc, CardType type, int power)
    {
        var c = ScriptableObject.CreateInstance<CardData>();
        c.id = $"Deck_{name}";
        c.cardName = name;
        c.description = desc;
        c.cardType = type;
        c.allowedPhase = AttackPhase.Phase1_Prep;
        c.powerValue = power;
        return c;
    }
}
