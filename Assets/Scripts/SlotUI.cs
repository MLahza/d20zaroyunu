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
        var card = eventData.pointerDrag.GetComponent<CardDragDrop>();
        if (card == null || card.Data == null) return;

        // Dolu slota bırakıldı: kartlar yer değiştirir. Sürüklenen kart başka slottan geldiyse
        // buradaki kart o slota kayar; elden geldiyse buradaki kart ele döner.
        if (Occupant != null && Occupant != card)
        {
            var other = Occupant;
            var origin = card.OriginSlot;
            Release(other);
            if (!PlaceCard(card)) { PlaceCard(other); return; }
            if (origin != null && origin != this && origin.Occupant == null && origin.PlaceCard(other)) return;
            other.ResetToHome();
            return;
        }
        PlaceCard(card);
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
