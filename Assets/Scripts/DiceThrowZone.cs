using UnityEngine;
using UnityEngine.EventSystems;

// Tam ekran görünmez alan: zar atma sırasında dokunuşları zara iletir.
// Zar yalnızca üzerine basılınca tutulur; boş bir yere basmak zarı oraya çekmez.
// Zar tutulduktan sonra parmak zarın dışına çıksa da sürükleme ve bırakma zara iletilir.
public class DiceThrowZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public ThrowableDice2D dice;

    public void OnPointerDown(PointerEventData e)
    {
        if (dice == null) return;
        var rt = (RectTransform)dice.transform;
        if (RectTransformUtility.RectangleContainsScreenPoint(rt, e.position, e.pressEventCamera)) dice.OnPointerDown(e);
    }

    public void OnDrag(PointerEventData e) { if (dice != null) dice.OnDrag(e); }
    public void OnPointerUp(PointerEventData e) { if (dice != null) dice.OnPointerUp(e); }
}
