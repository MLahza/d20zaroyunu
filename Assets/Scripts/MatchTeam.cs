// Maçtaki takım: diziliş ve devre arası konuşmasının etkisi. (TeamData dosyası maçta değişmez.)
public class MatchTeam
{
    public readonly TeamData Data;
    public PlayerData[] Lineup;            // Formation sırasıyla, ilki kaleci
    public TalkEffect Talk = TalkEffect.None;

    public MatchTeam(TeamData data, PlayerData[] lineup)
    {
        Data = data;
        Lineup = lineup;
    }

    public float ShotBonus(MatchTeam opponent) => Talk.xgBonus + opponent.Talk.concededXg;
}
