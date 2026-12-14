using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject audioPanel;
    public GameObject controlsPanel;

    [Header("Audio Settings")]
    public Slider masterVolumeSlider;

    [Header("Controls Settings")]
    public Slider sensitivitySlider;
    public Toggle invertYToggle;

    [Header("Player References")]
    public ThirdPersonCamera cameraScript;

    void Start()
    {
        // Load Audio
        float savedVolume = PlayerPrefs.GetFloat("MasterVol", 0.8f);
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // Load Sensitivity
        float savedSensitivity = PlayerPrefs.GetFloat("Sensitivity", 2.5f);
        if (sensitivitySlider != null)
            sensitivitySlider.value = savedSensitivity;

        // Use a fresh key so the game starts NORMAL (not inverted) the first time
        bool savedInvertY = PlayerPrefs.GetInt("InvertY_v2", 0) == 1;
        if (invertYToggle != null)
            invertYToggle.isOn = savedInvertY;

        if (cameraScript != null)
        {
            cameraScript.sensitivity = savedSensitivity;
            cameraScript.invertY = savedInvertY;
        }

        // Hide Controls Panel on start
        if (controlsPanel != null)
            controlsPanel.SetActive(false);
    }

    void Update()
    {
        // Apply live every frame so sliders and toggle always work immediately
        if (masterVolumeSlider != null)
        {
            AudioListener.volume = masterVolumeSlider.value;
        }

        if (cameraScript != null)
        {
            if (sensitivitySlider != null)
                cameraScript.sensitivity = sensitivitySlider.value;

            if (invertYToggle != null)
                cameraScript.invertY = invertYToggle.isOn;
        }
    }

    // --- TAB SWITCHING ---
    public void OpenAudioTab()
    {
        if (audioPanel != null) audioPanel.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    public void OpenControlsTab()
    {
        if (audioPanel != null) audioPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    // --- SAVE / APPLY ---
    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVol", volume);
    }

    public void ApplyControls()
    {
        if (sensitivitySlider != null)
            PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);

        if (invertYToggle != null)
            PlayerPrefs.SetInt("InvertY_v2", invertYToggle.isOn ? 1 : 0);

        if (cameraScript != null)
        {
            if (sensitivitySlider != null)
                cameraScript.sensitivity = sensitivitySlider.value;
            if (invertYToggle != null)
                cameraScript.invertY = invertYToggle.isOn;
        }
    }
}