using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonJump : MonoBehaviour, IPointerDownHandler {
    [SerializeField] private MoveByTouch player;

    public void OnPointerDown(PointerEventData eventData) {
        player.saltar();
    }
}