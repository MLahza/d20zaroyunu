using System;
using UnityEngine;
using UnityEngine.UI;

// Takım seçme ekranı: solda takımlar, yanda incelenen takımın oyuncuları.
public class TeamSelectUI : MonoBehaviour
{
    public TeamData[] teams;
    public TeamCardUI[] cards;      // teams ile aynı sırada
    public Text rosterTitle;
    public PlayerRowUI[] rows;
    public Button confirmButton;

    public event Action<TeamData> OnTeamChosen;

    int selected;

    void Awake()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            cards[i].Show(teams[i]);
            cards[i].button.onClick.AddListener(() => Select(index));
        }
        confirmButton.onClick.AddListener(() => OnTeamChosen?.Invoke(teams[selected]));
        Select(0);
    }

    void Select(int index)
    {
        selected = index;
        for (int i = 0; i < cards.Length; i++) cards[i].SetSelected(i == index);

        var team = teams[index];
        rosterTitle.text = team.teamName;
        for (int i = 0; i < rows.Length; i++) rows[i].Show(team.players[i], team.color);
    }
}
