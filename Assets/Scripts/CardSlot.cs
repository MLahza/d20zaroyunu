using System;

[Serializable]
public class CardSlot
{
    public int slotIndex;
    public int minDiceValue;
    public int maxDiceValue;
    public CardData currentCard;

    public CardSlot(int index, int min, int max)
    {
        slotIndex = index;
        minDiceValue = min;
        maxDiceValue = max;
    }

    public bool Contains(int roll) => roll >= minDiceValue && roll <= maxDiceValue;

    // Her kart her slota konabilir; duruma uyup uymadığı zarda belli olur.
    public bool TryPlaceCard(CardData card)
    {
        if (card == null) return false;
        currentCard = card;
        return true;
    }

    public void Clear() => currentCard = null;
}
