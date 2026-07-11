using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour {
    public static ScoreManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI Score;
    [SerializeField] private TextMeshProUGUI textScore;
    [SerializeField] private TextMeshProUGUI textCoins;
    [SerializeField] private TextMeshProUGUI textGems;
    [SerializeField] private TextMeshProUGUI textStars;

    private int score;
    private int scoreCoins;
    private int scoreGems;
    private int scoreStars;

    void Start() {
        if(Instance == null) {
            Instance = this;
        }

        this.score = (int)PlayerPrefs.GetInt("Score", 0);
        this.scoreCoins = (int)PlayerPrefs.GetInt("ScoreCoins", 0);
        this.scoreGems = (int)PlayerPrefs.GetInt("ScoreGems", 0);
        this.scoreStars = (int)PlayerPrefs.GetInt("ScoreStars", 0);

       
        Score.text = "" + score.ToString();
        textScore.text = "" + score.ToString();
        textCoins.text = "150/" + scoreCoins.ToString();
        textGems.text = "60/" + scoreGems.ToString();
        textStars.text = "3/" + scoreStars.ToString();
    }

    public void ChangeScore(int scoreValue) {
        score += scoreValue;
        textScore.text = "" + score.ToString();
        Score.text = "" + score.ToString();

        PlayerPrefs.SetInt("Score", score);
    }

    public void ChangeScoreCoin(int coinValue) {
        scoreCoins += coinValue;
        textCoins.text = "150/" + scoreCoins.ToString();
        PlayerPrefs.SetInt("ScoreCoins", scoreCoins);
    }

    public void ChangeScoreGem(int gemValue) {
        scoreGems += gemValue;
        textGems.text = "60/" + scoreGems.ToString();
        PlayerPrefs.SetInt("ScoreGems", scoreGems);
    }

    public void ChangeScoreStar(int starsValue) {
        scoreStars += starsValue;
        textStars.text = "3/" + scoreStars.ToString();
        PlayerPrefs.SetInt("ScoreStars", scoreStars);
    }

    public int getScoreTotal() {
        return this.score;
    }

    public int getScoreStars() {
        return this.scoreStars;
    }
}
