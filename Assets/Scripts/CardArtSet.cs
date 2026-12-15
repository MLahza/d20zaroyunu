using System.Collections.Generic;
using UnityEngine;

// Kart görselleri kütüphanesi: kart adına göre sprite; listede olmayan kart kategorisinin görselini alır.
// Görsel değiştirmek için Assets/Art/Placeholders/Cards altındaki PNG değiştirilir ya da buraya başka sprite atanır.
[CreateAssetMenu(fileName = "CardArtSet", menuName = "D20 Football/Card Art Set")]
public class CardArtSet : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public string cardName;
        public Sprite sprite;
    }

    [Header("Kategori görselleri (kartın kendi görseli yoksa)")]
    public Sprite pass;
    public Sprite assist;
    public Sprite attack;
    public Sprite negative;
    public Sprite setPiece;

    [Header("Kart başına görsel")]
    public List<Entry> cards = new List<Entry>();

    public Sprite Get(CardData c)
    {
        if (c.art != null) return c.art;
        var e = cards.Find(x => x.cardName == c.cardName);
        if (e != null && e.sprite != null) return e.sprite;
        if (c.isSetPiece) return setPiece;
        if (c.isNegative) return negative;
        return c.cardType == CardType.Attack ? attack : c.cardType == CardType.Assist ? assist : pass;
    }
}
