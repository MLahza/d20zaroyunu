using UnityEngine;
using UnityEngine.EventSystems;

// Tam ekran görünmez alan: zar atma sırasında ekranın her yerinden sürükleyip bırakmak zarı fırlatır.
// Dokunuşları zara iletir; zar parmağı takip eder, bırakınca hızla fırlar.
public class DiceThrowZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public ThrowableDice2D dice;

    public void OnPointerDown(PointerEventData e) { if (dice != null) dice.OnPointerDown(e); }
    public void OnDrag(PointerEventData e) { if (dice != null) dice.OnDrag(e); }
    public void OnPointerUp(PointerEventData e) { if (dice != null) dice.OnPointerUp(e); }
}
