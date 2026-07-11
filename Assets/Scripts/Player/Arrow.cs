using UnityEngine;

public class Arrow : MonoBehaviour {

    public float speed = 20f;
    public int damage = 200;
    public Rigidbody2D rb;

    void Start() {
        rb.linearVelocity = transform.right * speed;
    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.gameObject.CompareTag("Enemies") || collision.gameObject.CompareTag("Boss")) {
            Enemy enemy = collision.GetComponent<Enemy>();
            if(enemy != null) {
                damage = Mathf.FloorToInt(Stats.instance.getAttackDamage() + (0.4f * Stats.instance.getAttackDamage()));
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Ground")) {
            Destroy(gameObject);
        }
    }
}
