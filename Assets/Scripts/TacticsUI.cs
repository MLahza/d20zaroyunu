using System;
using UnityEngine;
using UnityEngine.UI;

// Taktik ekranı: oyuncular listeden sahadaki mevkilere sürüklenir. Yedi mevki dolunca maç başlatılabilir.
public class TacticsUI : MonoBehaviour
{
    public Text title;
    public PositionSlotUI[] slots;
    public PlayerRowUI[] rows;
    public StatBars teamBars;
    public Button startButton, backButton;

    public event Action<PlayerData[]> OnLineupReady;
    public event Action OnBack;

    TeamData team;
    PlayerData[] lineup = new PlayerData[Formation.Size];

    void Awake()
    {
        foreach (var s in slots) s.OnPlayerDropped += Place;
        startButton.onClick.AddListener(() => OnLineupReady?.Invoke(lineup));
        backButton.onClick.AddListener(() => OnBack?.Invoke());
    }

    public void Open(TeamData newTeam)
    {
        team = newTeam;
        lineup = new PlayerData[Formation.Size];
        title.text = $"TAKTİK · {team.teamName}";
        for (int i = 0; i < rows.Length; i++) rows[i].Show(team.players[i], team.color);
        Refresh();
    }

    // Mevki doluysa: sahadan gelen oyuncuyla yer değiştirir, listeden gelen oyuncu eskisini listeye gönderir
    void Place(int position, PlayerData player)
    {
        int from = Array.IndexOf(lineup, player);
        if (from >= 0) lineup[from] = lineup[position];
        lineup[position] = player;
        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < slots.Length; i++) slots[i].Show(lineup[i], team.color);
        for (int i = 0; i < rows.Length; i++)
            rows[i].SetPosition(team.players[i], Array.IndexOf(lineup, team.players[i]));
        teamBars.Show(Formation.Average(lineup));
        startButton.interactable = Array.IndexOf(lineup, null) < 0;
    }
}
