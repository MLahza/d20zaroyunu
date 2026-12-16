using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Taktik sahasındaki bir mevki: oyuncu buraya bırakılır.
public class PositionSlotUI : MonoBehaviour, IDropHandler
{
    static readonly Color Empty = new Color(0f, 0f, 0f, 0.4f);

    public int index;
    public Image dot;
    public Text numberText, nameText;
    public PlayerDragSource drag;

    public event Action<int, PlayerData> OnPlayerDropped;

    public void Show(PlayerData player, Color teamColor)
    {
        dot.color = player != null ? teamColor : Empty;
        numberText.text = player != null ? player.number.ToString() : "+";
        nameText.text = player != null ? player.playerName : "";
        drag.Set(player, teamColor);
    }

    public void OnDrop(PointerEventData e)
    {
        if (PlayerDragSource.Dragged != null) OnPlayerDropped?.Invoke(index, PlayerDragSource.Dragged);
    }
}
