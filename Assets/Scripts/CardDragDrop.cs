using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CardDragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public CardView view;

    public CardData Data { get; private set; }
    public SlotUI CurrentSlot { get; private set; }
    public bool DroppedOnSlot { get; private set; }
    public SlotUI OriginSlot { get; private set; }   // sürükleme başladığında kartın bulunduğu slot (elden geldiyse null)
    public static bool DragLocked;
    public static System.Func<CardData, bool> PlayableCheck;   // elde: kart topun durumuna uyuyor mu

    public static System.Func<CardData, bool> LockCheck;       // takımın morali karta yetmiyor mu
    public bool Locked => Data != null && LockCheck != null && LockCheck(Data);

    bool dragging;

    Quaternion homeRotation;
    RectTransform rt;
    CanvasGroup group;
    RectTransform dragLayer;
    Transform homeParent;
    Vector2 homeAnchorMin, homeAnchorMax, homeOffsetMin, homeOffsetMax;
    int homeSibling;
    Vector2 cardSize;

    void Awake()
    {
        rt = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        dragLayer = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        homeParent = rt.parent;
        homeAnchorMin = rt.anchorMin;
        homeAnchorMax = rt.anchorMax;
        homeOffsetMin = rt.offsetMin;
        homeOffsetMax = rt.offsetMax;
        homeSibling = rt.GetSiblingIndex();
        homeRotation = rt.localRotation;
    }

    public void ShowBack()
    {
        Data = null;
        view.ShowBack();
    }

    public void Bind(CardData data)
    {
        Data = data;
        if (data == null) view.ShowBack();
        else view.Show(data);
    }

    // Kart dağıtma efekti: desteden uçarak yerine gelir, sonra çevrilip yüzü açılır.
    public void Deal(CardData data, Transform source, float delay)
    {
        Data = null;
        view.ShowBack();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        StartCoroutine(DealRoutine(data, source, delay));
    }

    IEnumerator DealRoutine(CardData data, Transform source, float delay)
    {
        yield return null;   // canvas yerleşimi otursun diye bir kare bekle
        Vector3 homePos = rt.position;
        Vector3 fromWorld = source != null ? source.position : homePos;

        rt.position = fromWorld;
        rt.localScale = Vector3.one * 0.4f;
        rt.localRotation = Quaternion.identity;

        for (float t = 0f; t < delay; t += Time.unscaledDeltaTime) yield return null;

        group.alpha = 1f;
        const float fly = 0.35f;
        for (float t = 0f; t < fly; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / fly);
            rt.position = Vector3.Lerp(fromWorld, homePos, k);
            rt.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, k);
            rt.localRotation = Quaternion.Slerp(Quaternion.identity, homeRotation, k);
            yield return null;
        }
        rt.position = homePos;
        rt.localScale = Vector3.one;
        rt.localRotation = homeRotation;

        const float flip = 0.12f;
        for (float t = 0f; t < flip; t += Time.unscaledDeltaTime)
        {
            rt.localScale = new Vector3(1f - t / flip, 1f, 1f);
            yield return null;
        }
        if (data == null) view.ShowBack();
        else
        {
            view.Show(data);
            if (LockCheck != null && LockCheck(data)) view.SetLocked();
            else if (!data.isNegative && PlayableCheck != null) view.SetPlayable(PlayableCheck(data));
        }
        for (float t = 0f; t < flip; t += Time.unscaledDeltaTime)
        {
            rt.localScale = new Vector3(t / flip, 1f, 1f);
            yield return null;
        }
        rt.localScale = Vector3.one;

        group.blocksRaycasts = true;
        Data = data;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Data == null || DragLocked || Locked) { eventData.pointerDrag = null; return; }

        StopAllCoroutines();
        dragging = true;

        OriginSlot = CurrentSlot;
        if (CurrentSlot == null) cardSize = rt.rect.size;
        else CurrentSlot.Release(this);

        CurrentSlot = null;
        DroppedOnSlot = false;

        Vector3 worldPos = rt.position;
        rt.SetParent(dragLayer, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = cardSize;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        rt.position = worldPos;
        rt.SetAsLastSibling();
        view.SetTextScale(1f);

        group.blocksRaycasts = false;
        group.alpha = 0.85f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(dragLayer, eventData.position, eventData.pressEventCamera, out Vector3 wp))
            rt.position = wp;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;
        group.blocksRaycasts = true;
        group.alpha = 1f;
        if (!DroppedOnSlot) ResetToHome();
    }

    // Kilitli kart zar sırasında elden kaybolur; ResetToHome geri getirir
    public void Hide()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    public void SnapTo(SlotUI slot)
    {
        var slotRect = (RectTransform)slot.transform;
        if (rt.parent == homeParent) cardSize = rt.rect.size;   // "Rastgele Diz": kart elden doğrudan gelir
        Vector3 worldPos = rt.position;
        Quaternion worldRot = rt.rotation;
        Vector2 curSize = rt.rect.size;

        // Animasyon en üst katmanda yapılır, bitince slota yerleşir: yoldaki slotların altında kalmaz.
        rt.SetParent(dragLayer, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = curSize;
        rt.localScale = Vector3.one;
        rt.position = worldPos;
        rt.rotation = worldRot;
        rt.SetAsLastSibling();

        float inset = slot.InsetPixels;
        float availW = slotRect.rect.width - 12f;
        float availH = slotRect.rect.height - 2f * inset;
        // Slotu dolduracak kadar büyür (gerçek boyutla, yazılar net kalsın diye ölçek kullanılmaz)
        float s = Mathf.Min(availW / cardSize.x, availH / cardSize.y);

        CurrentSlot = slot;
        DroppedOnSlot = true;

        StopAllCoroutines();
        StartCoroutine(SnapRoutine(slotRect, s));
    }

    IEnumerator SnapRoutine(RectTransform slotRect, float targetScale)
    {
        Vector3 startWorld = rt.position;
        Vector2 startSize = rt.sizeDelta;
        Vector2 targetSize = cardSize * targetScale;
        float startK = startSize.x / Mathf.Max(1f, cardSize.x);
        Quaternion startRot = rt.localRotation;
        float dur = startRot == Quaternion.identity ? 0.18f : 0.3f;   // elden gelen kart biraz daha uzun süzülür

        for (float t = 0f; t < dur; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            rt.position = Vector3.Lerp(startWorld, slotRect.position, k);
            rt.sizeDelta = Vector2.Lerp(startSize, targetSize, k);
            view.SetTextScale(Mathf.Lerp(startK, targetScale, k));
            rt.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, k);
            yield return null;
        }

        rt.SetParent(slotRect, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = targetSize;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        view.SetTextScale(targetScale);
    }

    public void ResetToHome()
    {
        StopAllCoroutines();
        rt.SetParent(homeParent, false);
        rt.anchorMin = homeAnchorMin;
        rt.anchorMax = homeAnchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = homeOffsetMin;
        rt.offsetMax = homeOffsetMax;
        rt.localScale = Vector3.one;
        rt.localRotation = homeRotation;
        rt.SetSiblingIndex(homeSibling);
        view.SetTextScale(1f);

        CurrentSlot = null;
        DroppedOnSlot = false;
        group.blocksRaycasts = true;
        group.alpha = 1f;
    }
}
