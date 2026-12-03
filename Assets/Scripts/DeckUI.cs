using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Sahnenin kenarındaki kart destesi. Tıklayınca deste içindeki kart çeşitleri
// (Pas, Atak, Asist) animasyonlu şekilde ekranda açılır; tekrar tıklayınca kapanır.
public class DeckUI : MonoBehaviour
{
    public Button pileButton;          // kenardaki deste (en üst kart)
    public Button overlayButton;       // tam ekran karartma, tıklayınca kapatır
    public CanvasGroup overlayGroup;
    public CardView[] showcaseViews = new CardView[3];

    public static bool OverlayVisible;   // MatchTracker bunu okuyup deste açıkken gizlenir

    public CardData[] Cards { get; private set; }

    // Deste ekranında her kart türü kendi satırında (satır başına en fazla PerRow kart),
    // her satır hafif yelpaze: orta kart düz, kenarlar eğik. Satır arttıkça kartlar küçülür.
    const int PerRow = 9;
    const float ColStep = 185f, RowStep = 250f;

    int[] rowOf = new int[0], colOf = new int[0], rowCounts = new int[] { 0 };
    int RowCount => rowCounts.Length;
    float TargetScale => RowCount <= 2 ? 1f : RowCount == 3 ? 0.8f : RowCount == 4 ? 0.68f : 0.58f;

    void ComputeLayout()
    {
        int n = showcaseViews.Length;
        rowOf = new int[n];
        colOf = new int[n];
        var counts = new System.Collections.Generic.List<int>();
        int r = 0, c = 0;
        for (int i = 0; i < n; i++)
        {
            bool newType = i > 0 && i < Cards.Length && GroupOf(Cards[i]) != GroupOf(Cards[i - 1]);
            if (i > 0 && (newType || c >= PerRow)) { counts.Add(c); r++; c = 0; }
            rowOf[i] = r;
            colOf[i] = c++;
        }
        counts.Add(c);
        rowCounts = counts.ToArray();
    }

    static int GroupOf(CardData c) => c.isSetPiece ? 100 : (int)c.cardType;

    Vector3 TargetPosAt(int i)
    {
        int r = rowOf[i];
        float x = (colOf[i] - (rowCounts[r] - 1) * 0.5f) * ColStep * TargetScale;
        float y = ((RowCount - 1) * 0.5f - r) * RowStep * TargetScale - 20f;
        return new Vector3(x, y, 0f);
    }
    float TargetRotAt(int i) => -(colOf[i] - (rowCounts[rowOf[i]] - 1) * 0.5f) * 2.5f;

    RectTransform overlayRt;
    Coroutine routine;
    bool isOpen;

    void Start()
    {
        OverlayVisible = false;
        var all = CardLibrary.CreateDeck();
        all.AddRange(CardLibrary.CreateSetPieces());   // en altta duran top satırı
        Cards = all.ToArray();
        ComputeLayout();

        overlayRt = (RectTransform)overlayGroup.transform;
        // Arka plan opak olsun: oyun ekranındaki el/rakip kartları deste ekranının arkasından görünmesin.
        var overlayImg = overlayGroup.GetComponent<Image>();
        if (overlayImg != null) overlayImg.color = new Color(0.03f, 0.1f, 0.05f, 1f);
        for (int i = 0; i < showcaseViews.Length && i < Cards.Length; i++)
            showcaseViews[i].Show(Cards[i]);

        pileButton.onClick.AddListener(Toggle);
        overlayButton.onClick.AddListener(Close);

        overlayGroup.alpha = 0f;
        overlayGroup.gameObject.SetActive(false);
    }

    public void Toggle()
    {
        if (isOpen) Close(); else Open();
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        Run(OpenRoutine());
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        Run(CloseRoutine());
    }

    void Run(IEnumerator r)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(r);
    }

    Vector3 PileLocalPos() => overlayRt.InverseTransformPoint(pileButton.transform.position);

    IEnumerator OpenRoutine()
    {
        OverlayVisible = true;
        overlayGroup.gameObject.SetActive(true);
        // Ayrı sıralama katmanı: zar (50) ve mesajların (45) da üstünde
        var c = overlayGroup.GetComponent<Canvas>();
        if (c == null) { c = overlayGroup.gameObject.AddComponent<Canvas>(); overlayGroup.gameObject.AddComponent<GraphicRaycaster>(); }
        c.overrideSorting = true;
        c.sortingOrder = 60;
        overlayGroup.transform.SetAsLastSibling();
        overlayGroup.blocksRaycasts = true;

        Vector3 start = PileLocalPos();
        for (int i = 0; i < showcaseViews.Length; i++)
        {
            var rt = (RectTransform)showcaseViews[i].transform;
            rt.localPosition = start;
            rt.localScale = Vector3.one * 0.3f;
            rt.localRotation = Quaternion.identity;
        }

        const float fadeTime = 0.25f, cardTime = 0.5f, stagger = 0.12f;
        float total = cardTime + stagger * (showcaseViews.Length - 1);

        for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
        {
            overlayGroup.alpha = Mathf.Clamp01(t / fadeTime);
            for (int i = 0; i < showcaseViews.Length; i++)
            {
                float k = Mathf.Clamp01((t - i * stagger) / cardTime);
                float e = EaseOutBack(k);
                var rt = (RectTransform)showcaseViews[i].transform;
                rt.localPosition = Vector3.LerpUnclamped(start, TargetPosAt(i), e);
                rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.3f, TargetScale, e);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(0f, TargetRotAt(i), e));
            }
            yield return null;
        }

        overlayGroup.alpha = 1f;
        for (int i = 0; i < showcaseViews.Length; i++)
        {
            var rt = (RectTransform)showcaseViews[i].transform;
            rt.localPosition = TargetPosAt(i);
            rt.localScale = Vector3.one * TargetScale;
            rt.localRotation = Quaternion.Euler(0f, 0f, TargetRotAt(i));
        }
    }

    IEnumerator CloseRoutine()
    {
        overlayGroup.blocksRaycasts = false;
        Vector3 end = PileLocalPos();

        const float time = 0.3f;
        var from = new Vector3[showcaseViews.Length];
        var fromRot = new float[showcaseViews.Length];
        var fromScale = new float[showcaseViews.Length];
        for (int i = 0; i < showcaseViews.Length; i++)
        {
            var rt = (RectTransform)showcaseViews[i].transform;
            from[i] = rt.localPosition;
            fromRot[i] = rt.localEulerAngles.z > 180f ? rt.localEulerAngles.z - 360f : rt.localEulerAngles.z;
            fromScale[i] = rt.localScale.x;
        }
        float startAlpha = overlayGroup.alpha;

        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / time);
            overlayGroup.alpha = Mathf.Lerp(startAlpha, 0f, k);
            for (int i = 0; i < showcaseViews.Length; i++)
            {
                var rt = (RectTransform)showcaseViews[i].transform;
                rt.localPosition = Vector3.Lerp(from[i], end, k);
                rt.localScale = Vector3.one * Mathf.Lerp(fromScale[i], 0.3f, k);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(fromRot[i], 0f, k));
            }
            yield return null;
        }

        overlayGroup.alpha = 0f;
        overlayGroup.gameObject.SetActive(false);
        OverlayVisible = false;
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}
