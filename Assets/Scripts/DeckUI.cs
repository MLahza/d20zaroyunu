using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// "i" butonu: kart kategorileri ekranı. Her kategoriden (Pas, Asist, Atak, Olumsuz, Duran Top) bir örnek kart
// tek sırada açılır. Bir karta tıklayınca kart ekranın ortasına büyüyerek gelir, yanında kartın özelliği,
// nerede kullanıldığı ve ne yaptığı yazar. Karta ya da arka plana tıklayınca sıraya döner; tekrar tıklayınca ekran kapanır.
public class DeckUI : MonoBehaviour
{
    public Button pileButton;          // "i" butonu
    public Button overlayButton;       // tam ekran arka plan
    public CanvasGroup overlayGroup;
    public CardView[] showcaseViews = new CardView[5];

    public static bool OverlayVisible;   // MatchTracker bunu okuyup ekran açıkken gizlenir

    // Kategori başına gösterilen örnek kart
    static readonly string[] Representatives = { "Kanat Açılımı", "Kanat Ortası", "Plase Şut", "Ofsayt", "Korner" };

    public CardData[] Cards { get; private set; }

    const float RowStep = 320f, RowScale = 1.35f;
    const float ZoomScale = 2.35f;
    static readonly Vector2 ZoomPos = new Vector2(-330f, -20f);
    const float ZoomTime = 0.35f;

    RectTransform overlayRt;
    Coroutine routine;
    bool isOpen;
    int zoomed = -1;
    Vector2 baseSize;
    CanvasGroup[] cardGroups;
    RectTransform infoPanel;
    CanvasGroup infoGroup;
    Text infoText, hintText;

    void Start()
    {
        OverlayVisible = false;
        var all = CardLibrary.CreateDeck();
        all.AddRange(CardLibrary.CreateSetPieces());
        var picked = new List<CardData>();
        foreach (var name in Representatives)
        {
            var c = all.Find(x => x.cardName == name);
            if (c != null) picked.Add(c);
        }
        Cards = picked.ToArray();

        overlayRt = (RectTransform)overlayGroup.transform;
        var overlayImg = overlayGroup.GetComponent<Image>();
        if (overlayImg != null) overlayImg.color = new Color(0.03f, 0.1f, 0.05f, 1f);   // opak: oyun ekranı arkadan görünmesin

        var title = overlayRt.Find("DeckTitle");
        if (title != null) title.GetComponent<Text>().text = "KART KATEGORİLERİ";

        cardGroups = new CanvasGroup[showcaseViews.Length];
        for (int i = 0; i < showcaseViews.Length; i++)
        {
            var view = showcaseViews[i];
            bool used = i < Cards.Length;
            view.gameObject.SetActive(used);
            if (!used) continue;
            view.Show(Cards[i]);
            var rt = (RectTransform)view.transform;
            if (baseSize == Vector2.zero) baseSize = rt.sizeDelta;
            var img = view.GetComponent<Image>();
            if (img != null) img.raycastTarget = true;
            var btn = view.GetComponent<Button>();
            if (btn == null) btn = view.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            int index = i;
            btn.onClick.AddListener(() => OnCardClicked(index));
            cardGroups[i] = view.GetComponent<CanvasGroup>();
            if (cardGroups[i] == null) cardGroups[i] = view.gameObject.AddComponent<CanvasGroup>();
        }

        BuildInfoPanel();

        pileButton.onClick.AddListener(Toggle);
        overlayButton.onClick.AddListener(OnBackgroundClicked);

        overlayGroup.alpha = 0f;
        overlayGroup.gameObject.SetActive(false);
    }

    void BuildInfoPanel()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var go = new GameObject("CardInfo", typeof(RectTransform), typeof(Image));
        infoPanel = (RectTransform)go.transform;
        infoPanel.SetParent(overlayRt, false);
        infoPanel.anchorMin = infoPanel.anchorMax = infoPanel.pivot = new Vector2(0.5f, 0.5f);
        infoPanel.sizeDelta = new Vector2(720f, 760f);
        infoPanel.anchoredPosition = new Vector2(330f, -20f);
        var img = go.GetComponent<Image>();
        img.color = new Color(0.05f, 0.07f, 0.11f, 0.95f);
        img.raycastTarget = false;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.85f, 0.7f, 0.2f, 0.9f);
        outline.effectDistance = new Vector2(3f, -3f);
        infoGroup = go.AddComponent<CanvasGroup>();
        infoGroup.alpha = 0f;
        infoGroup.blocksRaycasts = false;

        var tgo = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var trt = (RectTransform)tgo.transform;
        trt.SetParent(infoPanel, false);
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(36f, 30f);
        trt.offsetMax = new Vector2(-36f, -30f);
        infoText = tgo.GetComponent<Text>();
        infoText.font = font;
        infoText.fontSize = 26;
        infoText.lineSpacing = 1.1f;
        infoText.alignment = TextAnchor.UpperLeft;
        infoText.supportRichText = true;
        infoText.color = new Color(0.92f, 0.94f, 0.97f, 1f);
        infoText.raycastTarget = false;
        infoText.resizeTextForBestFit = true;
        infoText.resizeTextMinSize = 16;
        infoText.resizeTextMaxSize = 26;

        // Sıranın altında ipucu
        var hgo = new GameObject("Hint", typeof(RectTransform), typeof(Text));
        var hrt = (RectTransform)hgo.transform;
        hrt.SetParent(overlayRt, false);
        hrt.anchorMin = new Vector2(0f, 0.12f);
        hrt.anchorMax = new Vector2(1f, 0.2f);
        hrt.offsetMin = hrt.offsetMax = Vector2.zero;
        hintText = hgo.GetComponent<Text>();
        hintText.font = font;
        hintText.fontSize = 28;
        hintText.alignment = TextAnchor.MiddleCenter;
        hintText.color = new Color(1f, 0.85f, 0.45f, 1f);
        hintText.raycastTarget = false;
        hintText.text = "Ayrıntı için bir karta tıkla";
    }

    // ----- Yerleşim -----

    Vector2 RowPos(int i) => new Vector2((i - (Cards.Length - 1) * 0.5f) * RowStep, 0f);
    float RowRot(int i) => -(i - (Cards.Length - 1) * 0.5f) * 2.5f;

    // Kart gerçek boyutla büyür/küçülür (yazılar net kalsın diye ölçek yerine boyut ve yazı boyutu)
    void Place(int i, Vector2 pos, float scale, float rot)
    {
        var rt = (RectTransform)showcaseViews[i].transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = baseSize * scale;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.Euler(0f, 0f, rot);
        showcaseViews[i].SetTextScale(scale);
    }

    // ----- Açma / kapama -----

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

    void OnBackgroundClicked()
    {
        if (zoomed >= 0) Run(UnzoomRoutine());
        else Close();
    }

    void OnCardClicked(int i)
    {
        if (!isOpen) return;
        if (zoomed == i) Run(UnzoomRoutine());
        else if (zoomed < 0) Run(ZoomRoutine(i));
    }

    Vector2 PileLocalPos() => overlayRt.InverseTransformPoint(pileButton.transform.position);

    IEnumerator OpenRoutine()
    {
        OverlayVisible = true;
        zoomed = -1;
        overlayGroup.gameObject.SetActive(true);
        // Ayrı sıralama katmanı: zar (50) ve mesajların (45) da üstünde
        var c = overlayGroup.GetComponent<Canvas>();
        if (c == null) { c = overlayGroup.gameObject.AddComponent<Canvas>(); overlayGroup.gameObject.AddComponent<GraphicRaycaster>(); }
        c.overrideSorting = true;
        c.sortingOrder = 60;
        overlayGroup.transform.SetAsLastSibling();
        overlayGroup.blocksRaycasts = true;
        infoGroup.alpha = 0f;
        hintText.color = new Color(hintText.color.r, hintText.color.g, hintText.color.b, 1f);

        Vector2 start = PileLocalPos();
        for (int i = 0; i < Cards.Length; i++) { Place(i, start, 0.3f, 0f); cardGroups[i].alpha = 1f; }

        const float fadeTime = 0.25f, cardTime = 0.5f, stagger = 0.1f;
        float total = cardTime + stagger * (Cards.Length - 1);
        for (float t = 0f; t < total; t += Time.unscaledDeltaTime)
        {
            overlayGroup.alpha = Mathf.Clamp01(t / fadeTime);
            for (int i = 0; i < Cards.Length; i++)
            {
                float e = EaseOutBack(Mathf.Clamp01((t - i * stagger) / cardTime));
                Place(i, Vector2.LerpUnclamped(start, RowPos(i), e), Mathf.LerpUnclamped(0.3f, RowScale, e), Mathf.LerpUnclamped(0f, RowRot(i), e));
            }
            yield return null;
        }
        overlayGroup.alpha = 1f;
        for (int i = 0; i < Cards.Length; i++) Place(i, RowPos(i), RowScale, RowRot(i));
    }

    IEnumerator ZoomRoutine(int sel)
    {
        zoomed = sel;
        infoText.text = CardInfo.UsageInfo(Cards[sel]);
        showcaseViews[sel].transform.SetAsLastSibling();
        Vector2 from = RowPos(sel);
        float fromRot = RowRot(sel);
        for (float t = 0f; t < ZoomTime; t += Time.unscaledDeltaTime)
        {
            float k = t / ZoomTime;
            float e = EaseOutBack(k);
            Place(sel, Vector2.LerpUnclamped(from, ZoomPos, Mathf.SmoothStep(0f, 1f, k)), Mathf.LerpUnclamped(RowScale, ZoomScale, e), Mathf.Lerp(fromRot, 0f, k));
            for (int i = 0; i < Cards.Length; i++) if (i != sel) cardGroups[i].alpha = 1f - k;
            infoGroup.alpha = Mathf.Clamp01(k * 1.5f - 0.3f);
            infoPanel.anchoredPosition = new Vector2(Mathf.Lerp(420f, 330f, Mathf.SmoothStep(0f, 1f, k)), -20f);
            SetHintAlpha(1f - k);
            yield return null;
        }
        Place(sel, ZoomPos, ZoomScale, 0f);
        for (int i = 0; i < Cards.Length; i++) if (i != sel) { cardGroups[i].alpha = 0f; cardGroups[i].blocksRaycasts = false; }
        infoGroup.alpha = 1f;
        infoPanel.anchoredPosition = new Vector2(330f, -20f);
        SetHintAlpha(0f);
    }

    IEnumerator UnzoomRoutine()
    {
        int sel = zoomed;
        if (sel < 0) yield break;
        for (float t = 0f; t < ZoomTime; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / ZoomTime);
            Place(sel, Vector2.Lerp(ZoomPos, RowPos(sel), k), Mathf.Lerp(ZoomScale, RowScale, k), Mathf.Lerp(0f, RowRot(sel), k));
            for (int i = 0; i < Cards.Length; i++) if (i != sel) cardGroups[i].alpha = k;
            infoGroup.alpha = 1f - k;
            SetHintAlpha(k);
            yield return null;
        }
        Place(sel, RowPos(sel), RowScale, RowRot(sel));
        for (int i = 0; i < Cards.Length; i++) { cardGroups[i].alpha = 1f; cardGroups[i].blocksRaycasts = true; }
        infoGroup.alpha = 0f;
        SetHintAlpha(1f);
        zoomed = -1;
    }

    void SetHintAlpha(float a)
    {
        var col = hintText.color;
        col.a = a;
        hintText.color = col;
    }

    IEnumerator CloseRoutine()
    {
        overlayGroup.blocksRaycasts = false;
        Vector2 end = PileLocalPos();
        const float time = 0.3f;
        int n = Cards.Length;
        var from = new Vector2[n];
        var fromRot = new float[n];
        var fromScale = new float[n];
        for (int i = 0; i < n; i++)
        {
            var rt = (RectTransform)showcaseViews[i].transform;
            from[i] = rt.anchoredPosition;
            fromRot[i] = rt.localEulerAngles.z > 180f ? rt.localEulerAngles.z - 360f : rt.localEulerAngles.z;
            fromScale[i] = rt.sizeDelta.x / baseSize.x;
        }
        float startAlpha = overlayGroup.alpha;
        float startInfo = infoGroup.alpha;

        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / time);
            overlayGroup.alpha = Mathf.Lerp(startAlpha, 0f, k);
            infoGroup.alpha = Mathf.Lerp(startInfo, 0f, k);
            for (int i = 0; i < n; i++) Place(i, Vector2.Lerp(from[i], end, k), Mathf.Lerp(fromScale[i], 0.3f, k), Mathf.Lerp(fromRot[i], 0f, k));
            yield return null;
        }

        overlayGroup.alpha = 0f;
        overlayGroup.gameObject.SetActive(false);
        for (int i = 0; i < n; i++) { cardGroups[i].alpha = 1f; cardGroups[i].blocksRaycasts = true; }
        zoomed = -1;
        OverlayVisible = false;
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}
