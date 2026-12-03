using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "D20Football/Card")]
public class CardData : ScriptableObject
{
    public string id;
    public string cardName;
    [TextArea] public string description;
    public CardType cardType;
    public AttackPhase allowedPhase;
    public bool isNegative;
    public NegativeEffect negativeEffect;
    public bool isSetPiece;   // duran top kartı: destede yok, sadece korner/serbest vuruş/penaltı/taçta ele gelir
    public int powerValue;

    // Kart hangi fazda olumlu sonuç verir: Pas 1-2, Asist 2-3, Atak 3. faz.
    // Deneme aşaması: false iken her kart her fazda olumlu (olumsuz sonuç yok).
    public static bool StrictPhaseRules = false;

    public bool FitsPhase(AttackPhase phase)
    {
        if (isNegative) return false;   // olumsuz kart hiçbir fazda başarı getirmez
        if (!StrictPhaseRules) return true;
        switch (cardType)
        {
            case CardType.Pass: return phase != AttackPhase.Phase3_Finish;
            case CardType.Assist: return phase != AttackPhase.Phase1_Prep;
            case CardType.Attack: return phase == AttackPhase.Phase3_Finish;
            default: return false;
        }
    }
}
