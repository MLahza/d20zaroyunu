using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Slot sırasının hareketi: onaydan sonra küçülüp sahibinin el konumuna düz sıra olarak iner,
// zar durunca ortaya geri gelir; gelen slot hafif yükselir, diğerleri kararır.
[RequireComponent(typeof(CanvasGroup))]
public class SlotRowAnimator : MonoBehaviour
{
    public SlotUI[] slots;
    public Image backdrop;
    public Text title;

    // El konumu: kartlar eldeki boyutuna iner (ortadaki slota göre ölçek), yükseklik ekrana göre 0-1
    const float PlayerScale = 0.52f, PlayerY = 0.115f;
    const float OpponentScale = 0.38f, OpponentY = 0.905f;
    const float MoveTime = 0.25f;
    const float RevealTime = 0.2f;
    const float LiftFraction = 0.07f;   // gelen slotun yükselmesi (slot boyuna göre)
    const float ShadeAlpha = 0.65f;     // gelmeyen slotların kararması

    RectTransform rt;
    CanvasGroup group;
    float backdropAlpha;

    void Awake()
    {
        rt = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        backdropAlpha = backdrop.color.a;
    }

    public IEnumerator ToHand(Possession side)
    {
        bool player = side == Possession.Player;
        float scale = player ? PlayerScale : OpponentScale;
        float screenH = ((RectTransform)rt.parent).rect.height;
        float overlayY = (rt.anchorMin.y + rt.anchorMax.y) * 0.5f;
        float y = ((player ? PlayerY : OpponentY) - overlayY) * screenH - slots[0].transform.localPosition.y * scale;
        group.blocksRaycasts = false;
        yield return Move(y, scale, 0f);
    }

    public IEnumerator ToCenter()
    {
        yield return Move(0f, 1f, 1f);
        group.blocksRaycasts = true;
    }

    // visibility: arka plan ve başlık (1 = görünür). Kartlar ve zar aralıkları hep görünür kalır.
    IEnumerator Move(float toY, float toScale, float toVisibility)
    {
        float fromY = rt.anchoredPosition.y, fromScale = rt.localScale.x, fromVisibility = title.color.a;
        for (float t = 0f; t < MoveTime; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / MoveTime);
            Apply(Mathf.Lerp(fromY, toY, k), Mathf.Lerp(fromScale, toScale, k), Mathf.Lerp(fromVisibility, toVisibility, k));
            yield return null;
        }
        Apply(toY, toScale, toVisibility);
    }

    void Apply(float y, float scale, float visibility)
    {
        rt.anchoredPosition = new Vector2(0f, y);
        rt.localScale = Vector3.one * scale;
        SetAlpha(backdrop, backdropAlpha * visibility);
        SetAlpha(title, visibility);
    }

    static void SetAlpha(Graphic g, float a)
    {
        var c = g.color;
        c.a = a;
        g.color = c;
    }

    // Zarın geldiği slot hafifçe yükselir, diğerleri kararır
    public IEnumerator Reveal(int slotIndex)
    {
        for (float t = 0f; t < RevealTime; t += Time.unscaledDeltaTime)
        {
            SetReveal(slotIndex, Mathf.SmoothStep(0f, 1f, t / RevealTime));
            yield return null;
        }
        SetReveal(slotIndex, 1f);
    }

    public void ClearReveal() => SetReveal(-1, 0f);

    void SetReveal(int slotIndex, float k)
    {
        foreach (var s in slots)
        {
            bool hit = s.slotIndex == slotIndex;
            var slotRt = (RectTransform)s.transform;
            slotRt.anchoredPosition = new Vector2(0f, hit ? slotRt.rect.height * LiftFraction * k : 0f);
            s.SetShade(hit ? 0f : ShadeAlpha * k);
        }
    }

    public IEnumerator FadeOut()
    {
        group.blocksRaycasts = false;
        for (float t = 0f; t < MoveTime; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / MoveTime;
            yield return null;
        }
        group.alpha = 0f;
    }
}
