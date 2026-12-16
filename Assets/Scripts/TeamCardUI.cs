using UnityEngine;
using UnityEngine.UI;

// Takım seçme ekranındaki takım kartı: arma, isim ve takım ortalamaları.
public class TeamCardUI : MonoBehaviour
{
    public Button button;
    public Image crest, frame;
    public Text nameText;
    public StatBars bars;

    public void Show(TeamData team)
    {
        crest.sprite = team.crest;
        nameText.text = team.teamName;
        bars.Show(Formation.Average(team.players));
    }

    public void SetSelected(bool selected) => frame.enabled = selected;
}
