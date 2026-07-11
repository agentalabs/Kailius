using UnityEngine;

public class Gem : MonoBehaviour {
    [SerializeField] private int gemValue = 1;
    [SerializeField] private int scoreValue = 15;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            ScoreManager.Instance.ChangeScore(scoreValue);
            ScoreManager.Instance.ChangeScoreGem(gemValue);
            Instantiate(sonido);
        }

        if (collision.gameObject.CompareTag("Water")) {
            Destroy(gameObject);
        }
    }
}
