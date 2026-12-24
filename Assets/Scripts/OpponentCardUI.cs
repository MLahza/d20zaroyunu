using System.Collections;
using UnityEngine;

// Rakibin elindeki kart. Rakip sırasında kart, oyuncunun kartı gibi elden slota uçarak yerleşir.
public class OpponentCardUI : MonoBehaviour
{
    public CardView view;

    RectTransform rt;
    Transform homeParent;
    Vector2 homeAnchorMin, homeAnchorMax, homeOffsetMin, homeOffsetMax;
    Quaternion homeRotation;
    int homeSibling;
    bool homeSaved;
    Transform topLayer;   // uçuş sırasında en üst katman (kök canvas)

    void Awake() => SaveHome();

    void SaveHome()
    {
        if (homeSaved) return;
        rt = (RectTransform)transform;
        homeParent = rt.parent;
        homeAnchorMin = rt.anchorMin;
        homeAnchorMax = rt.anchorMax;
        homeOffsetMin = rt.offsetMin;
        homeOffsetMax = rt.offsetMax;
        homeRotation = rt.localRotation;
        homeSibling = rt.GetSiblingIndex();
        var canvas = GetComponentInParent<Canvas>();
        topLayer = canvas != null ? canvas.rootCanvas.transform : rt.parent;
        homeSaved = true;
    }

    public void ShowBack() => view.ShowBack();

    public void ShowFace(CardData card)
    {
        if (card == null) view.ShowBack();
        else view.Show(card);
    }

    // Moral yetmeyen kart zar sırasında elden kaybolur; ResetToHome geri getirir
    public void Hide() => gameObject.SetActive(false);

    // Elindeki yerine (yelpaze) geri döner
    public void ResetToHome()
    {
        SaveHome();
        gameObject.SetActive(true);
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
    }

    // Elden slota uçar ve slotun içine sığacak şekilde küçülür
    public void FlyTo(SlotUI slot, float duration)
    {
        SaveHome();
        StopAllCoroutines();
        StartCoroutine(FlyRoutine(slot, duration));
    }

    IEnumerator FlyRoutine(SlotUI slot, float duration)
    {
        var slotRect = (RectTransform)slot.transform;
        Vector2 cardSize = rt.rect.size;
        Vector3 worldPos = rt.position;
        Quaternion worldRot = rt.rotation;

        // Uçuş en üst katmanda; slota varınca yerleşir (yoldaki slotların altında kalmaz)
        rt.SetParent(topLayer, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = cardSize;
        rt.localScale = Vector3.one;
        rt.position = worldPos;
        rt.rotation = worldRot;
        rt.SetAsLastSibling();

        float inset = slot.InsetPixels;
        float availW = slotRect.rect.width - 12f;
        float availH = slotRect.rect.height - 2f * inset;
        // Slotu dolduracak kadar gerçek boyutla büyür, yazılar da orantılı büyür (net ve okunaklı)
        float targetScale = Mathf.Min(availW / cardSize.x, availH / cardSize.y);
        Vector2 targetSize = cardSize * targetScale;

        Vector3 startWorld = rt.position;
        Quaternion startRot = rt.localRotation;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            rt.position = Vector3.Lerp(startWorld, slotRect.position, k);
            rt.sizeDelta = Vector2.Lerp(cardSize, targetSize, k);
            view.SetTextScale(Mathf.Lerp(1f, targetScale, k));
            rt.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, k);
            yield return null;
        }
        rt.SetParent(slotRect, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = targetSize;
        rt.localScale = Vector3.one;
        view.SetTextScale(targetScale);
        rt.localRotation = Quaternion.identity;
    }
}
