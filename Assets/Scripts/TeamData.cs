using System.Collections.Generic;
using UnityEngine;

// Takım: isim, renk, arma ve 7 oyuncu. Dosyalar: Assets/Data/Teams (Inspector'dan düzenlenir).
[CreateAssetMenu(fileName = "Team", menuName = "D20 Football/Team")]
public class TeamData : ScriptableObject
{
    public string teamName;
    public Color color = Color.white;
    public Sprite crest;
    public List<PlayerData> players = new List<PlayerData>();
}
