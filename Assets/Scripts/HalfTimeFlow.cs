using System.Collections;
using System.Linq;
using UnityEngine;

// Devre arası: sınırlı hakla takım konuşması ve taktik değişikliği.
public class HalfTimeFlow : MonoBehaviour
{
    const int StartRights = 2;

    public LockerRoomUI lockerRoom;
    public TacticsUI tactics;
    public MatchTurnManager manager;
    public MatchTracker tracker;

    MatchTeam Team => manager.PlayerTeam;
    int ScoreDiff => manager.ScorePlayer - manager.ScoreOpponent;

    int rights;
    bool talkDone, busy, finished;

    void Awake()
    {
        lockerRoom.OnTalk += type => { if (rights > 0 && !talkDone && !busy) StartCoroutine(Talk(type)); };
        lockerRoom.OnTactics += OpenTactics;
        lockerRoom.OnContinue += () => finished = true;
    }

    // DraftUIController devre arasında bekler; oyuncu ikinci yarıyı başlatınca biter
    public IEnumerator Run()
    {
        rights = StartRights;
        talkDone = busy = finished = false;
        gameObject.SetActive(true);
        tactics.OnLineupReady += ApplyLineup;
        tactics.OnBack += CloseTactics;

        lockerRoom.SetMessage($"Konuşmanı seç, zar belirlesin.\n<size=20>1-4 ters teper  ·  5-9 zayıf  ·  10-17 tutar  ·  18-20 iki kat</size>");
        CloseTactics();
        while (!finished) yield return null;

        tactics.OnLineupReady -= ApplyLineup;
        tactics.OnBack -= CloseTactics;
        lockerRoom.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    IEnumerator Talk(TalkType type)
    {
        busy = talkDone = true;
        rights--;
        Refresh();

        int roll = Random.Range(1, 21);
        int bonus = TeamTalk.DiceBonus(type, Team, ScoreDiff);
        int total = Mathf.Min(20, roll + bonus);
        lockerRoom.SetMessage(TeamTalk.Name(type) + "...");
        yield return lockerRoom.dice.Roll(roll);

        var outcome = TeamTalk.Outcome(total);
        Team.Talk = TeamTalk.Effect(type, outcome);

        lockerRoom.SetMessage($"Zar {roll} + {bonus} bonus = {total}\n{TeamTalk.OutcomeText(outcome)}");
        busy = false;
        Refresh();
    }

    void OpenTactics()
    {
        if (rights <= 0 || busy) return;
        lockerRoom.gameObject.SetActive(false);
        tactics.gameObject.SetActive(true);
        tactics.Open(Team.Data, Team.Lineup, "ONAYLA");
    }

    // Hak sadece diziliş gerçekten değiştiyse harcanır
    void ApplyLineup(PlayerData[] lineup)
    {
        if (!lineup.SequenceEqual(Team.Lineup))
        {
            rights--;
            Team.Lineup = lineup;
            tracker.SetTeams(manager.PlayerTeam, manager.OpponentTeam);
            lockerRoom.SetMessage("Diziliş değişti.");
        }
        CloseTactics();
    }

    void CloseTactics()
    {
        tactics.gameObject.SetActive(false);
        lockerRoom.gameObject.SetActive(true);
        Refresh();
    }

    void Refresh()
    {
        string score = $"{Team.Data.teamName}  {manager.ScorePlayer} - {manager.ScoreOpponent}  {manager.OpponentTeam.Data.teamName}";
        lockerRoom.Show(Team, score, ScoreDiff, rights, talkDone, busy);
    }
}
