using UnityEngine;
using UnityEngine.UI;

// Sürüklenen oyuncunun imleci takip eden yuvarlağı.
public class DragGhost : MonoBehaviour
{
    public Image dot;
    public Text numberText;

    public void Show(PlayerData player, Color color)
    {
        dot.color = color;
        numberText.text = player.number.ToString();
        gameObject.SetActive(true);
    }

    public void MoveTo(Vector2 screenPos) => transform.position = screenPos;   // Canvas: Screen Space Overlay

    public void Hide() => gameObject.SetActive(false);
}
