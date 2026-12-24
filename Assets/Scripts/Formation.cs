using System.Collections.Generic;
using UnityEngine;

// 7 kişilik diziliş (1-3-2-1): mevki adları ve sahadaki yerleri. İlk mevki kaleci.
public static class Formation
{
    public const int Size = 7;

    public static readonly string[] Names =
        { "KALECİ", "SOL BEK", "STOPER", "SAĞ BEK", "SOL ORTA", "SAĞ ORTA", "FORVET" };

    // Sağa hücum eden takımın yerleri (0-1, sahaya göre)
    static readonly Vector2[] Spots =
    {
        new Vector2(0.08f, 0.50f),
        new Vector2(0.24f, 0.82f), new Vector2(0.19f, 0.50f), new Vector2(0.24f, 0.18f),
        new Vector2(0.36f, 0.68f), new Vector2(0.36f, 0.32f),
        new Vector2(0.48f, 0.50f),
    };

    public static Vector2 Home(int i) => Spots[i];
    public static Vector2 Away(int i) => Vector2.one - Spots[i];

    // Topun olduğu yerde oynayan mevki (kartı oynayan / şutu çeken oyuncu)
    public static int PlayerAt(PlayState s)
    {
        if (s.setPiece == SetPiece.Corner || s.setPiece == SetPiece.Penalty) return 6;
        if (s.zone <= Zone.DefensiveMid) return s.lane == Lane.Left ? 1 : s.lane == Lane.Right ? 3 : 2;
        if (s.lane == Lane.Left) return 4;
        if (s.lane == Lane.Right) return 5;
        return s.zone == Zone.Midfield ? Random.Range(4, 6) : 6;
    }

    // Taktik ekranı: diziliş tüm sahaya yayılır
    public static Vector2 Board(int i) =>
        new Vector2(Mathf.Lerp(0.09f, 0.86f, Mathf.InverseLerp(Spots[0].x, Spots[6].x, Spots[i].x)), Spots[i].y);

    // Yerleştirilen oyuncuların takım ortalaması (güç, savunma, taktik). Boş mevki 0 sayılır.
    public static Vector3Int Average(IEnumerable<PlayerData> lineup)
    {
        Vector3 sum = Vector3.zero;
        foreach (var p in lineup)
            if (p != null) sum += new Vector3(p.power, p.defense, p.tactic);
        return Vector3Int.RoundToInt(sum / Size);
    }
}
