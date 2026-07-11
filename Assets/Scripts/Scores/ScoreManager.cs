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

        this.score = SaveData.GetInt(SaveData.ScoreKey);
        this.scoreCoins = SaveData.GetInt(SaveData.ScoreCoinsKey);
        this.scoreGems = SaveData.GetInt(SaveData.ScoreGemsKey);
        this.scoreStars = SaveData.GetInt(SaveData.ScoreStarsKey);

       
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

        SaveData.SetInt(SaveData.ScoreKey, score);
    }

    public void ChangeScoreCoin(int coinValue) {
        scoreCoins += coinValue;
        textCoins.text = "150/" + scoreCoins.ToString();
        SaveData.SetInt(SaveData.ScoreCoinsKey, scoreCoins);
    }

    public void ChangeScoreGem(int gemValue) {
        scoreGems += gemValue;
        textGems.text = "60/" + scoreGems.ToString();
        SaveData.SetInt(SaveData.ScoreGemsKey, scoreGems);
    }

    public void ChangeScoreStar(int starsValue) {
        scoreStars += starsValue;
        textStars.text = "3/" + scoreStars.ToString();
        SaveData.SetInt(SaveData.ScoreStarsKey, scoreStars);
    }

    public int getScoreTotal() {
        return this.score;
    }

    public int getScoreStars() {
        return this.scoreStars;
    }
}
