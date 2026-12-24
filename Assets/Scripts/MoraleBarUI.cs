using UnityEngine;
using UnityEngine.UI;

// Bir takımın moral göstergesi: sayı ve dolan noktalar (skor tabelasının yanında).
public class MoraleBarUI : MonoBehaviour
{
    public MatchTurnManager manager;
    public Possession side;
    public Text label;
    public Image[] pips;

    static readonly Color Full = new Color(0.30f, 0.75f, 1f, 1f);
    static readonly Color Empty = new Color(0f, 0f, 0f, 0.55f);

    int shown = -1;

    void Update()
    {
        int morale = manager.MoraleOf(side);
        if (morale == shown) return;
        shown = morale;
        label.text = $"MORAL {morale}";
        for (int i = 0; i < pips.Length; i++) pips[i].color = i < morale ? Full : Empty;
    }
}
