public enum AttackPhase { Phase1_Prep, Phase2_BuildUp, Phase3_Finish }

public enum CardType { Pass, Dribble, Shot, Tactic, Defense, Foul, Attack, Assist }

public enum Possession { Player, Opponent }

// Olumsuz kart zarla seçilirse ne olur
public enum NegativeEffect
{
    None,
    Turnover,       // top rakibe geçer, rakip 1. fazdan başlar
    CounterAttack,  // top rakibe geçer, rakip kontra atakla 2. fazdan başlar
    Reset,          // oyun durur, top sende kalır ama atak 1. fazdan yeniden kurulur
}
