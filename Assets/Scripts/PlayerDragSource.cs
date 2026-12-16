using UnityEngine;
using UnityEngine.EventSystems;

// Üzerindeki oyuncu sürüklenebilir: liste satırı ve dolu mevki bunu kullanır.
public class PlayerDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public DragGhost ghost;

    public static PlayerData Dragged { get; private set; }

    PlayerData player;
    Color color;

    public void Set(PlayerData p, Color c)
    {
        player = p;
        color = c;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (player == null) return;
        Dragged = player;
        ghost.Show(player, color);
        ghost.MoveTo(e.position);
    }

    public void OnDrag(PointerEventData e) => ghost.MoveTo(e.position);

    public void OnEndDrag(PointerEventData e)
    {
        Dragged = null;
        ghost.Hide();
    }
}
