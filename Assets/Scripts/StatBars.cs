using UnityEngine;

// Güç, savunma ve taktik çubukları (oyuncu ya da takım ortalaması).
public class StatBars : MonoBehaviour
{
    public StatBar power, defense, tactic;

    public void Show(PlayerData p) => Show(new Vector3Int(p.power, p.defense, p.tactic));

    public void Show(Vector3Int stats)
    {
        power.Set(stats.x);
        defense.Set(stats.y);
        tactic.Set(stats.z);
    }
}
