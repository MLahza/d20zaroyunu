using System;
using UnityEngine;
using UnityEngine.UI;

// Soyunma odası ekranı: sadece gösterir ve tıklamaları bildirir. Kurallar HalfTimeFlow'da.
public class LockerRoomUI : MonoBehaviour
{
    public Text scoreText, rightsText, messageText;
    public TalkCardUI[] talks;      // TalkType sırasıyla
    public LockerDice dice;
    public Button tacticsButton, continueButton;

    public event Action<TalkType> OnTalk;
    public event Action OnTactics, OnContinue;

    void Awake()
    {
        foreach (var t in talks) t.OnClick += type => OnTalk?.Invoke(type);
        tacticsButton.onClick.AddListener(() => OnTactics?.Invoke());
        continueButton.onClick.AddListener(() => OnContinue?.Invoke());
    }

    public void SetMessage(string text) => messageText.text = text;

    public void Show(MatchTeam team, string score, int scoreDiff, int rights, bool talkDone, bool busy)
    {
        bool canAct = rights > 0 && !busy;
        scoreText.text = score;
        rightsText.text = $"KALAN HAK: {rights}";
        foreach (var t in talks) t.Show(TeamTalk.DiceBonus(t.type, team, scoreDiff), canAct && !talkDone);
        tacticsButton.interactable = canAct;
        continueButton.interactable = !busy;
    }
}
