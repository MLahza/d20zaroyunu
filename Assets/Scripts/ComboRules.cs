// Kart zinciri: kart, önceki başarılı karttan sonra oynanınca kombo olur.
// Kombo: +1 güç, şutta gol ihtimali artar, pasta rakip baskısı sıfırlanır.
public static class ComboRules
{
    public const int PowerBonus = 1;
    public const float XgBonus = 0.10f;

    public static bool IsCombo(CardData card, PlayState s)
        => card != null && !string.IsNullOrEmpty(s.lastCard) && System.Array.IndexOf(card.comboFrom, s.lastCard) >= 0;

    public static int Power(CardData card, PlayState s) => card.powerValue + (IsCombo(card, s) ? PowerBonus : 0);
}
