using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraWin : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI scoreTotal;
    [SerializeField] private GameObject cameraWin;
    [SerializeField] private GameObject stats;

    [SerializeField] private Image Star1;
    [SerializeField] private Image Star2;
    [SerializeField] private Image Star3;
    [SerializeField] private Sprite Star;

    [SerializeField] private GameObject boss;

    [SerializeField] private int stars;
    // Start is called before the first frame update
    void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        if (boss.GetComponent<Enemy>().Health <= 0) {
            cameraWin.SetActive(true);
            stats.SetActive(false);

            scoreTotal.text = "" + ScoreManager.Instance.getScoreTotal();
            stars = ScoreManager.Instance.getScoreStars();

            switch (stars) {
                case 1:
                    Star1.sprite = Star;
                    break;
                case 2:
                    Star1.sprite = Star;
                    Star2.sprite = Star;
                    break;
                case 3:
                    Star1.sprite = Star;
                    Star2.sprite = Star;
                    Star3.sprite = Star;
                    break;
            }

            Time.timeScale = 0;
        }

    }
}
