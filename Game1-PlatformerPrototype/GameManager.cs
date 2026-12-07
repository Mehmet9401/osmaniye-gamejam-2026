using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public Text scoreText;
    public Text livesText;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Game Settings")]
    public int totalLives = 3;
    public int scoreToWin = 100;

    private int currentScore = 0;
    private int currentLives;
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentLives = totalLives;
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        UpdateUI();
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;
        currentScore += points;
        UpdateUI();

        if (currentScore >= scoreToWin)
            WinGame();
    }

    public void LoseLife()
    {
        if (isGameOver) return;
        currentLives--;
        UpdateUI();

        if (currentLives <= 0)
            GameOver();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        scoreText.text = "Skor: " + currentScore;
        livesText.text = "Can: " + currentLives;
    }

    void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        Debug.Log("Oyun Bitti!");
    }

    void WinGame()
    {
        isGameOver = true;
        winPanel.SetActive(true);
        Debug.Log("Kazandın!");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
