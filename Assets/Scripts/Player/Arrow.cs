using UnityEngine;

public class Arrow : MonoBehaviour {

    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 200;
    [SerializeField] private Rigidbody2D rb;

    void Start() {
        rb.linearVelocity = transform.right * speed;
    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.gameObject.CompareTag("Enemies") || collision.gameObject.CompareTag("Boss")) {
            Enemy enemy = collision.GetComponent<Enemy>();
            if(enemy != null) {
                damage = Mathf.FloorToInt(Stats.Instance.getAttackDamage() + (0.4f * Stats.Instance.getAttackDamage()));
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Ground")) {
            Destroy(gameObject);
        }
    }
}
