using UnityEngine;

public class MageBall : MonoBehaviour {

    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 10;
    [SerializeField] private Rigidbody2D rb;

    private GameObject player;
    private GameObject boss;

    void Start() {
        player = GameObject.FindGameObjectWithTag("Player");
        boss = GameObject.FindGameObjectWithTag("Boss");

        // Direccion a la que sera lanzada la bola
        Vector2 direction = player.transform.position - boss.transform.position;

        rb.linearVelocity = direction * speed;
        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.gameObject.CompareTag("Player")) {
            collision.gameObject.GetComponentInParent<Stats>().takeDamage(damage);
            Destroy(gameObject);
        }
    }
}
