// Takım morali (mana gibi): topun olduğu bölgeye bağlıdır, iki takımın toplamı hep 10'dur.
// Hücum eden takıma göre: Kale 1, Defans 3, Orta saha 5, Hücum sahası 7, Forvet sahası 9.
public static class MoraleRules
{
    public const int Midfield = 5;   // orta sahada iki takım eşit
    public const int PerZone = 2;    // her saha bloğu
    public const int Max = 9;

    public static int Attacker(Zone z) => Midfield + PerZone * ((int)z - (int)Zone.Midfield);
    public static int Defender(Zone z) => 2 * Midfield - Attacker(z);

    // Kartın moral bedeli karşılanmıyorsa kart kilitlidir, slota konamaz
    public static bool CanAfford(CardData card, PlayState s) => card.moraleCost <= Attacker(s.zone);
}
