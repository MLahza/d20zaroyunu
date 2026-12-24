using UnityEngine;

// Kartın topun durumuna uyup uymadığı ve oynanınca topun yeni durumu.
public static class ZoneRules
{
    public static bool Fits(CardData card, PlayState s)
    {
        if (card == null || card.isNegative) return false;
        if (!MoraleRules.CanAfford(card, s)) return false;
        if (card.setPiece != s.setPiece) return false;   // duran topta sadece o duran topun kartları
        if (card.zones.Length > 0 && System.Array.IndexOf(card.zones, s.zone) < 0) return false;
        if (card.ball == BallReq.Ground && s.ball != BallHeight.Ground) return false;
        if (card.ball == BallReq.Air && s.ball != BallHeight.Air) return false;
        if (card.lane == LaneReq.Wing && !s.OnWing) return false;
        if (card.lane == LaneReq.Center && s.OnWing) return false;
        return true;
    }

    public static PlayState Apply(CardData card, PlayState s)
    {
        var next = s;
        next.zone = card.zoneMove == ZoneMove.Next ? Next(s.zone) : card.zoneMove == ZoneMove.To ? card.zoneTarget : s.zone;
        next.lane = MoveLane(card.laneMove, s.lane);
        next.ball = card.ballOut;
        next.setPiece = SetPiece.None;
        next.lastCard = card.cardName;
        // Pres: rakip yarıda her pas baskıyı artırır; kombo baskıyı kırar, geri dönen top da
        bool keepsPressure = s.InOpponentHalf && next.InOpponentHalf && !ComboRules.IsCombo(card, s);
        next.passStreak = keepsPressure ? s.passStreak + 1 : 0;
        return next;
    }

    // Top el değiştirince yeni hücum eden takımın gözünden aynı nokta: bölge ve kulvar ters döner.
    public static PlayState Mirror(PlayState s)
    {
        var z = (Zone)((int)Zone.FinalAttack - (int)s.zone);
        return new PlayState { zone = z, lane = Opposite(s.lane), ball = BallHeight.Ground };
    }

    static Zone Next(Zone z) => (Zone)Mathf.Min((int)z + 1, (int)Zone.FinalAttack);

    static Lane Opposite(Lane l) => l == Lane.Left ? Lane.Right : l == Lane.Right ? Lane.Left : Lane.Center;
    static Lane RandomWing() => Random.value < 0.5f ? Lane.Left : Lane.Right;

    static Lane MoveLane(LaneMove m, Lane l)
    {
        switch (m)
        {
            case LaneMove.Center: return Lane.Center;
            case LaneMove.Wing: return l == Lane.Center ? RandomWing() : l;
            case LaneMove.Switch: return l == Lane.Center ? RandomWing() : Opposite(l);
            case LaneMove.Drift:
                float r = Random.value;
                if (l == Lane.Center) return r < 0.25f ? Lane.Left : r < 0.5f ? Lane.Right : Lane.Center;
                return r < 0.3f ? Lane.Center : l;
            default: return l;
        }
    }
}
