using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Settings")]
    public int totalLevels = 10;
    public float levelCompleteDelay = 2f;

    [Header("UI")]
    public GameObject levelCompletePanel;
    public GameObject levelFailPanel;

    private int currentLevel = 1;
    private bool levelComplete = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        Debug.Log("Seviye " + currentLevel + " başladı!");
    }

    public void CompleteLevel()
    {
        if (levelComplete) return;
        levelComplete = true;

        PlayerPrefs.SetInt("CurrentLevel", currentLevel + 1);
        PlayerPrefs.Save();

        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        levelCompletePanel.SetActive(true);
        yield return new WaitForSeconds(levelCompleteDelay);

        if (currentLevel < totalLevels)
        {
            currentLevel++;
            SceneManager.LoadScene("Level_" + currentLevel);
        }
        else
        {
            Debug.Log("Tüm seviyeler tamamlandı!");
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void FailLevel()
    {
        levelFailPanel.SetActive(true);
        Debug.Log("Seviye başarısız!");
    }

    public void RetryLevel()
    {
        levelComplete = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }
}
