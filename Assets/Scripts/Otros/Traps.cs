using UnityEngine;

public class Traps : MonoBehaviour {

    [SerializeField] private int damage = 100;

    private void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.name == "Player") {
            collision.gameObject.GetComponentInParent<Stats>().takeTrueDamage(damage);

            if(collision.gameObject.GetComponentInParent<Stats>().Health > 0) {
                collision.gameObject.GetComponentInParent<PlayerController>().reSpawn();
            }
        }
    }
}
