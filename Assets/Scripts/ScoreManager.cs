using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("References")]
    public Transform player;
    public TextMeshProUGUI scoreText;

    const string HighscoreKey = "Highscore";
    int highscore;
    public int Highscore => highscore;

    public int CurrentScore => currentScore;
    int currentScore = 0;

    float maxHeight = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        highscore = PlayerPrefs.GetInt(HighscoreKey, 0);
    }

    void Start()
    {
        UpdateScoreText();
    }

    void Update()
{
    if (!player) return;

    float y = player.position.y;

    if (y > maxHeight)
    {
        maxHeight = y;

        currentScore = Mathf.FloorToInt(maxHeight);

        UpdateScoreText();
    }
}


    void UpdateScoreText()
    {
        if (scoreText != null)
        {
        scoreText.text = "Score: " + currentScore.ToString();
        }
    }


    public void TrySetHighscore()
    {
        if (currentScore > highscore)
        {
            highscore = currentScore;
            PlayerPrefs.SetInt(HighscoreKey, highscore);
        }
    }
}
