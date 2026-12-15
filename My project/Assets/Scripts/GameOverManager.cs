using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public GameObject hudElements;

    [Header("Scene")]
    public string mainMenuSceneName = "MainMenu";
    public string loadGameSceneName = "NewGame";

    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        PauseMenu pm = FindObjectOfType<PauseMenu>();
        if (pm != null) pm.enabled = false;

        if (hudElements != null) hudElements.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // --- BUTTON FUNCTIONS ---

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadGame()
    {
        Time.timeScale = 1f;

        string targetScene = string.IsNullOrEmpty(loadGameSceneName)
            ? SceneManager.GetActiveScene().name
            : loadGameSceneName;

        if (Application.CanStreamedLevelBeLoaded(targetScene))
            SceneManager.LoadScene(targetScene);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
        else
            Debug.LogWarning("Main Menu scene not found in Build Settings: " + mainMenuSceneName);
    }
}