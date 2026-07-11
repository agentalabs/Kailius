using UnityEngine;

public class Coin : MonoBehaviour {
    [SerializeField] private int coinValue = 1;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if(collision.gameObject.CompareTag("Player")) {
            ScoreManager.Instance.ChangeScore(scoreValue);
            ScoreManager.Instance.ChangeScoreCoin(coinValue);
            Instantiate(sonido);
        }

        if(collision.gameObject.CompareTag("Water")) {
            Destroy(gameObject);
        }
    }
}

