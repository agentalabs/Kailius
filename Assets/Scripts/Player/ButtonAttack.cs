using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAttack : MonoBehaviour, IPointerDownHandler {
    [SerializeField] private PlayerCombat player;

    public void OnPointerDown(PointerEventData eventData) {
        player.AttackButton();
    }
}