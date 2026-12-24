using System;
using UnityEngine;
using UnityEngine.UI;

// Bir devre arası konuşması: faydası, bedeli ve zar bonusu.
public class TalkCardUI : MonoBehaviour
{
    public TalkType type;
    public Button button;
    public Text bonusText;

    public event Action<TalkType> OnClick;

    void Awake() => button.onClick.AddListener(() => OnClick?.Invoke(type));

    public void Show(int diceBonus, bool available)
    {
        bonusText.text = $"ZAR +{diceBonus}";
        button.interactable = available;
    }
}
