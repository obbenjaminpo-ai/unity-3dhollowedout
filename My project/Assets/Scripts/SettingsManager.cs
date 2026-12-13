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
        masterVolumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // Load Controls
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 2.5f);
        invertYToggle.isOn = PlayerPrefs.GetInt("InvertY", 0) == 1;
        
        ApplyControls();

        // Hide Controls Panel on start
        controlsPanel.SetActive(false);
    }

    // --- TAB SWITCHING ---
    public void OpenAudioTab()
    {
        audioPanel.SetActive(true);
        controlsPanel.SetActive(false);
    }

    public void OpenControlsTab()
    {
        audioPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    // --- APPLY SETTINGS ---
    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVol", volume);
    }

    public void ApplyControls()
    {
        PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
        PlayerPrefs.SetInt("InvertY", invertYToggle.isOn ? 1 : 0);

        if (cameraScript != null)
        {
            cameraScript.sensitivity = sensitivitySlider.value;
            cameraScript.invertY = invertYToggle.isOn;
        }
    }
}