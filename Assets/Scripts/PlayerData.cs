using System;
using UnityEngine;

public enum PlayerStyle { Power, Defense, Tactic }

// Tek oyuncu: forma numarası, isim ve üç özellik (0-100).
[Serializable]
public class PlayerData
{
    public string playerName;
    public int number;
    [Range(0, 100)] public int power;
    [Range(0, 100)] public int defense;
    [Range(0, 100)] public int tactic;

    // Oyuncunun ağırlığı: en yüksek özelliği
    public PlayerStyle Style =>
        power >= defense && power >= tactic ? PlayerStyle.Power
        : defense >= tactic ? PlayerStyle.Defense : PlayerStyle.Tactic;

    public string StyleName =>
        Style == PlayerStyle.Power ? "GÜÇ" : Style == PlayerStyle.Defense ? "SAVUNMA" : "TAKTİK";
}
