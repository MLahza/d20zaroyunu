// Topun sahadaki durumu: hangi bölgede, hangi kulvarda, yerde mi havada mı, duran top var mı.
// Bölgeler hücum eden takıma göre: 0 Kale → 4 Forvet sahası (rakip ceza sahası).
public enum Zone { Defense, DefensiveMid, Midfield, Attack, FinalAttack }
public enum Lane { Left, Center, Right }
public enum BallHeight { Ground, Air }
public enum SetPiece { None, Corner, FreeKick, Penalty, ThrowIn }
public enum ShotOutcome { Goal, Save, Corner, Post, Wide }

public struct PlayState
{
    public Zone zone;
    public Lane lane;
    public BallHeight ball;
    public SetPiece setPiece;
    public string lastCard;   // bir önceki başarılı kart (kombo ve ofsayt için)
    public int passStreak;    // rakip yarıda art arda oynanan pas sayısı: savunmanın baskısı (pres)

    // Santra: maç başı ve golden sonra, orta sahadan
    public static PlayState Kickoff => new PlayState { zone = Zone.Midfield, lane = Lane.Center, ball = BallHeight.Ground };
    // Kaleci oyunu başlatır (kurtarış, aut, atak baştan): savunma bölgesinden
    public static PlayState GoalKick => new PlayState { zone = Zone.Defense, lane = Lane.Center, ball = BallHeight.Ground };

    public bool OnWing => lane != Lane.Center;
    public bool InOpponentHalf => zone >= Zone.Midfield;

    public string Describe() => $"{ZoneName(zone)}, {LaneName(lane)}, top {(ball == BallHeight.Air ? "havada" : "yerde")}"
        + (setPiece == SetPiece.None ? "" : ", " + SetPieceName(setPiece));

    public static string ZoneName(Zone z)
    {
        switch (z)
        {
            case Zone.Defense: return "Kale";
            case Zone.DefensiveMid: return "Defans";
            case Zone.Midfield: return "Orta saha";
            case Zone.Attack: return "Hücum sahası";
            default: return "Forvet sahası";
        }
    }

    public static string LaneName(Lane l) => l == Lane.Left ? "sol kanat" : l == Lane.Right ? "sağ kanat" : "merkez";

    public static string SetPieceName(SetPiece sp)
    {
        switch (sp)
        {
            case SetPiece.Corner: return "korner";
            case SetPiece.FreeKick: return "serbest vuruş";
            case SetPiece.Penalty: return "penaltı";
            case SetPiece.ThrowIn: return "taç";
            default: return "";
        }
    }
}
