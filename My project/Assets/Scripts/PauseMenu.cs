using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Menu Settings")]
    public GameObject mainPausePanel; // The main screen with the 5 buttons
    public string mainMenuSceneName = "MainMenu"; 

    [Header("Sub Panels")]
    public GameObject settingsPanel;
    public GameObject loadGamePanel;

    [Header("Other UI Elements to Hide")]
    public GameObject hudElements; // Crosshair/Ammo UI

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        mainPausePanel.SetActive(true);
        
        // Make sure sub-menus are closed when you first pause
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        
        if (hudElements != null) hudElements.SetActive(false);

        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
        isPaused = true;
    }

    public void ResumeGame()
    {
        mainPausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);

        if (hudElements != null) hudElements.SetActive(true);

        Time.timeScale = 1f; 
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
        isPaused = false;
    }

    // --- BUTTON FUNCTIONS ---

    public void OpenSettings()
    {
        mainPausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenLoadGame()
    {
        mainPausePanel.SetActive(false);
        loadGamePanel.SetActive(true);
    }

    public void CloseSubMenu()
    {
        // This is for the "Back" buttons
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        mainPausePanel.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}