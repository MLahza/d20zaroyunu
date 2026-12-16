using UnityEngine;
using UnityEngine.UI;

// Oyuncu listesinin bir satırı: numara, isim, ağırlık (ya da yerleştiği mevki) ve özellik çubukları.
public class PlayerRowUI : MonoBehaviour
{
    public Image dot;
    public Text numberText, nameText, infoText;
    public StatBars bars;
    public CanvasGroup group;
    public PlayerDragSource drag;   // sadece taktik ekranında

    public void Show(PlayerData player, Color teamColor)
    {
        dot.color = teamColor;
        numberText.text = player.number.ToString();
        nameText.text = player.playerName;
        bars.Show(player);
        infoText.text = player.StyleName;
        group.alpha = 1f;
        if (drag != null) drag.Set(player, teamColor);
    }

    // Sahaya yerleşen oyuncunun satırı soluklaşır ve mevkisini gösterir
    public void SetPosition(PlayerData player, int position)
    {
        bool placed = position >= 0;
        infoText.text = placed ? Formation.Names[position] : player.StyleName;
        group.alpha = placed ? 0.45f : 1f;
    }
}
