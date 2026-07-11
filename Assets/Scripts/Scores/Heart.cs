using UnityEngine;

public class Heart : MonoBehaviour {
    [SerializeField] private int heartValue = 25;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if(collision.gameObject.CompareTag("Player")) {
            ScoreManager.Instance.ChangeScore(scoreValue);
            Stats.Instance.setHealth(heartValue);
            Instantiate(sonido);
        }

        if (collision.gameObject.CompareTag("Water")) {
            Destroy(gameObject);
        }
    }
}
