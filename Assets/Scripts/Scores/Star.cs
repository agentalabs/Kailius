using UnityEngine;

public class Star : MonoBehaviour {
    [SerializeField] private int starValue = 1;
    [SerializeField] private int scoreValue = 50;
    [SerializeField] private GameObject sonido;

    public void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            ScoreManager.Instance.ChangeScore(scoreValue);
            ScoreManager.Instance.ChangeScoreStar(starValue);
            Instantiate(sonido);
        }
    }
}
