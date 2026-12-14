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
    public Text hint;     // boş slotta ortadaki soluk zar aralığı
    public Image badge;   // slotun üstündeki zar aralığı rozeti
    public float labelFraction = 0.13f;

    public CardDragDrop Occupant { get; private set; }
    public float InsetPixels => ((RectTransform)transform).rect.height * labelFraction;

    static readonly Color Idle = new Color(0.95f, 0.8f, 0.3f, 1f);        // dolu: altın çerçeve
    static readonly Color Empty = new Color(0.75f, 0.95f, 0.8f, 0.85f);   // boş: açık yeşil kesikli çerçeve
    static readonly Color HitSuccess = new Color(0.2f, 0.8f, 0.3f, 1f);
    static readonly Color HitFail = new Color(0.85f, 0.2f, 0.2f, 1f);

    Color? highlight;
    bool aiOccupied;
    Image frame;
    static Sprite fillSprite, dashSprite, solidSprite, badgeSprite;

    // Kart şeklinde yuvarlak köşeli zemin + çerçeve (dokular çalışma anında üretilir)
    void Awake()
    {
        var rt = (RectTransform)transform;
        if (background != null)
        {
            background.sprite = FillSprite();
            background.type = Image.Type.Sliced;
            background.color = new Color(0.03f, 0.09f, 0.06f, 0.75f);
        }
        var go = new GameObject("Frame", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(rt, false);
        go.transform.SetSiblingIndex(0);
        var frt = (RectTransform)go.transform;
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = frt.offsetMax = Vector2.zero;
        frame = go.GetComponent<Image>();
        frame.raycastTarget = false;
        frame.type = Image.Type.Sliced;
        if (badge != null)
        {
            badge.sprite = BadgeSprite();
            badge.type = Image.Type.Sliced;
            badge.raycastTarget = false;
        }
        Refresh();
    }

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
        bool filled = Occupant != null || aiOccupied;
        if (hint != null) hint.enabled = !filled;
        if (frame == null) return;
        bool solid = filled || highlight.HasValue;
        frame.sprite = solid ? SolidSprite() : DashSprite();
        frame.type = solid ? Image.Type.Sliced : Image.Type.Tiled;   // kesik çizgiler uzamasın, tekrarlansın
        frame.color = highlight ?? (filled ? Idle : Empty);
    }

    // --- Dokular: 9 dilimli, köşe yarıçapı R ---
    const int Tex = 96, R = 18;

    static Sprite FillSprite() => fillSprite != null ? fillSprite : fillSprite = MakeSprite((x, y, d) => d >= 0f ? 1f : 0f, R);
    static Sprite SolidSprite() => solidSprite != null ? solidSprite : solidSprite = MakeSprite((x, y, d) => d >= 0f && d < 4f ? 1f : 0f, R);
    static Sprite DashSprite() => dashSprite != null ? dashSprite : dashSprite = MakeSprite((x, y, d) =>
    {
        if (d < 0f || d >= 3f) return 0f;
        // kenar boyunca kesik çizgi; köşeler dolu kalır
        bool corner = (x < R || x >= Tex - R) && (y < R || y >= Tex - R);
        int along = (x < R || x >= Tex - R) ? y : x;
        return corner || (along / 8) % 2 == 0 ? 1f : 0f;
    }, R);
    static Sprite BadgeSprite() => badgeSprite != null ? badgeSprite : badgeSprite = MakeSprite((x, y, d) => d >= 0f ? (d < 2.5f ? 0.55f : 1f) : 0f, 12);

    // f(x, y, kenardan içeri uzaklık) → alfa; köşeler yumuşatılır
    static Sprite MakeSprite(System.Func<int, int, float, float> f, int r)
    {
        var tex = new Texture2D(Tex, Tex, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < Tex; y++)
            for (int x = 0; x < Tex; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, r, Tex - r), cy = Mathf.Clamp(y + 0.5f, r, Tex - r);
                float outside = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float edge = Mathf.Min(Mathf.Min(x, Tex - 1 - x), Mathf.Min(y, Tex - 1 - y));
                float d = outside > 0f ? r - outside : edge;
                float a = f(x, y, d) * Mathf.Clamp01(r - outside + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, Tex, Tex), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
    }
}
