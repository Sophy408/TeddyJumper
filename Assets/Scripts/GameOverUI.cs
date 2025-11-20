using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highscoreText;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void Show()
    {
        if (panel != null)
            panel.SetActive(true);

        Time.timeScale = 0f;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.TrySetHighscore();

            int score = ScoreManager.Instance.CurrentScore;
            int highscore = ScoreManager.Instance.Highscore;

            if (finalScoreText != null)
                finalScoreText.text = "Score: " + score;

            if (highscoreText != null)
                highscoreText.text = "Highscore: " + highscore;
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}
