using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour, IDropHandler
{
    public int slotIndex;
    public MatchTurnManager manager;
    public Image background;
    public Text label;
    public Text aiText;
    public float labelFraction = 0.13f;

    public CardDragDrop Occupant { get; private set; }
    public float InsetPixels => ((RectTransform)transform).rect.height * labelFraction;

    static readonly Color Idle = new Color(0.15f, 0.25f, 0.45f, 0.95f);
    static readonly Color Empty = new Color(0.2f, 0.2f, 0.2f, 0.9f);
    static readonly Color HitSuccess = new Color(0.2f, 0.8f, 0.3f, 1f);
    static readonly Color HitFail = new Color(0.85f, 0.2f, 0.2f, 1f);

    Color? highlight;
    bool aiOccupied;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        PlaceCard(eventData.pointerDrag.GetComponent<CardDragDrop>());
    }

    // Sürükle-bırak ve "Rastgele Diz" ikisi de buradan yerleştirir.
    public bool PlaceCard(CardDragDrop card)
    {
        if (card == null || card.Data == null || Occupant != null) return false;
        if (!manager.PlaceCard(card.Data, slotIndex)) return false;

        Occupant = card;
        card.SnapTo(this);
        Refresh();
        return true;
    }

    public void Release(CardDragDrop card)
    {
        if (Occupant != card) return;
        manager.RemoveCardFromSlot(slotIndex);
        Occupant = null;
        Refresh();
    }

    public void ClearOccupant()
    {
        Occupant = null;
        aiOccupied = false;
        if (aiText != null) aiText.text = "";
        Refresh();
    }

    public void SetAICard(CardData card)
    {
        aiOccupied = true;
        if (aiText != null) aiText.text = "";   // rakibin kartı artık slota uçarak yerleşiyor, yazıya gerek yok
        Refresh();
    }

    public void SetHighlight(bool success)
    {
        highlight = success ? HitSuccess : HitFail;
        Refresh();
    }

    public void ClearHighlight()
    {
        highlight = null;
        Refresh();
    }

    void Refresh()
    {
        background.color = highlight ?? (Occupant != null || aiOccupied ? Idle : Empty);
    }
}
