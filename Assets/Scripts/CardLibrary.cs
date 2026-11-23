using System.Collections.Generic;
using UnityEngine;

// Oyundaki kart destesi. Üç tür: Pas, Asist, Atak (her türden 3 kart).
public static class CardLibrary
{
    public static List<CardData> CreateDeck() => new List<CardData>
    {
        // PAS (faz 1-2)
        Make("Kısa Pas", "Yakındaki oyuncuya güvenli pas.", CardType.Pass, 4),
        Make("Uzun Pas", "Orta sahadan forvete uzun top.", CardType.Pass, 5),
        Make("Ara Pası", "Savunma arkasına ara pası.", CardType.Pass, 6),

        // ASİST (faz 2-3)
        Make("Kanat Ortası", "Ceza sahasına orta açar.", CardType.Assist, 6),
        Make("Topuk Pası", "Sürpriz topuk pasıyla golü hazırlar.", CardType.Assist, 7),
        Make("Gol Pası", "Kaleciyle karşı karşıya bırakan pas.", CardType.Assist, 8),

        // ATAK (faz 3)
        Make("Plase Şut", "Köşeye yerden şut.", CardType.Attack, 8),
        Make("Vole", "Havadan sert vuruş.", CardType.Attack, 9),
        Make("Röveşata", "Akrobatik bitiriş.", CardType.Attack, 10),
    };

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
