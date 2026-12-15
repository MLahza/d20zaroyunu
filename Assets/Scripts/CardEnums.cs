public enum CardType { Pass, Dribble, Shot, Tactic, Defense, Foul, Attack, Assist }

public enum Possession { Player, Opponent }

// Olumsuz kart zarla seçilirse ne olur
public enum NegativeEffect
{
    None,
    Turnover,       // top rakibe geçer, rakip topu kaptığı yerden başlar
    CounterAttack,  // top rakibe geçer, rakip kontrayla en az orta sahadan çıkar
    Reset,          // oyun durur, top sende kalır ama atak geriden yeniden kurulur
}

// Kartın oynanabilmesi için top yerde mi havada mı olmalı
public enum BallReq { Ground, Air, Any }

// Kartın oynanabilmesi için hangi kulvar
public enum LaneReq { Any, Wing, Center }

// Kart oynanınca top hangi bölgeye gider
public enum ZoneMove { Stay, Next, To }

// Kart oynanınca top hangi kulvara gider
public enum LaneMove { Keep, Center, Wing, Switch, Drift }

// Olumsuz kart ele ne zaman gelir
public enum NegativeTrigger
{
    Always,           // bölgesinde her zaman
    AfterForwardPass, // ileri pastan sonra (ofsayt)
    BallInAir,        // top havadayken sıklaşır
    Pressure,         // rakip yarıda art arda pas yapıldıkça
}
