using System.Linq;
using UnityEngine;

// Maç öncesi akış: takım seç → taktik → maç. Maç script'leri sahnede kapalı durur, burada açılır.
public class PreMatchFlow : MonoBehaviour
{
    public TeamSelectUI teamSelect;
    public TacticsUI tactics;
    public MatchTurnManager manager;
    public DraftUIController match;
    public MatchTracker tracker;
    public ScoreBoardUI scoreBoard;

    TeamData playerTeam;

    void Start()
    {
        teamSelect.OnTeamChosen += OpenTactics;
        tactics.OnBack += () => ShowTactics(false);
        tactics.OnLineupReady += StartMatch;
        ShowTactics(false);
    }

    void ShowTactics(bool show)
    {
        teamSelect.gameObject.SetActive(!show);
        tactics.gameObject.SetActive(show);
    }

    void OpenTactics(TeamData team)
    {
        playerTeam = team;
        ShowTactics(true);
        tactics.Open(team);
    }

    // Rakip, kalan takımlardan rastgele seçilir
    void StartMatch(PlayerData[] lineup)
    {
        var others = teamSelect.teams.Where(t => t != playerTeam).ToArray();
        var opponent = others[Random.Range(0, others.Length)];

        tracker.SetTeams(playerTeam.color, lineup, opponent.color, opponent.players.ToArray());
        scoreBoard.SetTeams(playerTeam, opponent);
        manager.enabled = true;
        match.enabled = true;
        gameObject.SetActive(false);
    }
}
