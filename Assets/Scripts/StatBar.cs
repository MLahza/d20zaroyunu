using UnityEngine;
using UnityEngine.UI;

// Tek özellik çubuğu (0-100): dolgu ve sayı.
public class StatBar : MonoBehaviour
{
    public RectTransform fill;
    public Text valueText;

    public void Set(int value)
    {
        fill.anchorMax = new Vector2(Mathf.Clamp01(value / 100f), 1f);
        valueText.text = value.ToString();
    }
}
