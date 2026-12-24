using UnityEngine;

// Şutun sonucu: kartın gol ihtimali (komboda artar); gol değilse kurtarış, korner, direk ya da aut.
public static class ShotRules
{
    // bonus: devre arası konuşması (MatchTeam.ShotBonus)
    static float Xg(CardData card, PlayState s, float bonus) => card.xg + bonus + (ComboRules.IsCombo(card, s) ? ComboRules.XgBonus : 0f);

    public static ShotOutcome Resolve(CardData card, PlayState s, float bonus)
    {
        if (Random.value < Xg(card, s, bonus)) return ShotOutcome.Goal;
        float m = Random.value;
        if (s.setPiece == SetPiece.Penalty)   // penaltıda korner olmaz
            return m < 0.6f ? ShotOutcome.Save : m < 0.75f ? ShotOutcome.Post : ShotOutcome.Wide;
        return m < 0.45f ? ShotOutcome.Save : m < 0.70f ? ShotOutcome.Corner : m < 0.80f ? ShotOutcome.Post : ShotOutcome.Wide;
    }
}
