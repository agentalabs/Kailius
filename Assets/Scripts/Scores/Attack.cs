using UnityEngine;

public class Attack : MonoBehaviour {
    [SerializeField] private int attackValue = 10;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            Stats.Instance.addAttackDamage(attackValue);
            Instantiate(sonido);
        }

        if (collision.gameObject.CompareTag("Water")) {
            Destroy(gameObject);
        }
    }
}
