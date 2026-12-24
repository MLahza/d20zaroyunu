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
        tactics.OnBack += BackToTeams;
        tactics.OnLineupReady += StartMatch;
        ShowTactics(false);
    }

    void BackToTeams() => ShowTactics(false);

    void ShowTactics(bool show)
    {
        teamSelect.gameObject.SetActive(!show);
        tactics.gameObject.SetActive(show);
    }

    void OpenTactics(TeamData team)
    {
        playerTeam = team;
        ShowTactics(true);
        tactics.Open(team, new PlayerData[Formation.Size], "MAÇA BAŞLA");
    }

    // Rakip, kalan takımlardan rastgele seçilir
    void StartMatch(PlayerData[] lineup)
    {
        var others = teamSelect.teams.Where(t => t != playerTeam).ToArray();
        var opponent = others[Random.Range(0, others.Length)];

        // Taktik ekranını devre arasında HalfTimeFlow kullanır
        tactics.OnBack -= BackToTeams;
        tactics.OnLineupReady -= StartMatch;
        tactics.gameObject.SetActive(false);

        manager.SetTeams(new MatchTeam(playerTeam, lineup), new MatchTeam(opponent, opponent.players.ToArray()));
        tracker.SetTeams(manager.PlayerTeam, manager.OpponentTeam);
        scoreBoard.SetTeams(playerTeam, opponent);
        manager.enabled = true;
        match.enabled = true;
        gameObject.SetActive(false);
    }
}
