using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverText;
    public GameObject restartButton;
    public float speedMultiplier = 1f;
    public float difficultyRate = 0.5f; // how fast it ramps
    public float maxMultiplier = 3f;    // stop at 3x


    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        score = 0;
        scoreText.text = "Score: 0";
        gameOverText.SetActive(false);
        restartButton.SetActive(false);
    }

    void Update()
    {
    speedMultiplier += difficultyRate * Time.deltaTime;
    speedMultiplier = Mathf.Clamp(speedMultiplier, 1f, maxMultiplier);
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        gameOverText.SetActive(true);
        restartButton.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
