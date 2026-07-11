using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonBow : MonoBehaviour, IPointerDownHandler {
    [SerializeField] private Bow player;

    public void OnPointerDown(PointerEventData eventData) {
        player.AttackButton();
    }
}