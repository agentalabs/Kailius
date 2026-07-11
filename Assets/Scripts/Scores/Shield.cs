using UnityEngine;

public class Shield : MonoBehaviour {
    [SerializeField] private int shieldValue = 10;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            Stats.Instance.addDefense(shieldValue);
            Instantiate(sonido);
        }

        if (collision.gameObject.CompareTag("Water")) {
            Destroy(gameObject);
        }
    }
}
