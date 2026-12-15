using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    public Health playerHealth;
    public Image fillImage;
    public Text healthText; // Optional (Legacy UI Text)

    void Start()
    {
        if (playerHealth == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerHealth = p.GetComponent<Health>();
        }

        if (fillImage == null)
            fillImage = GetComponentInChildren<Image>();

        UpdateUI();
    }

    void LateUpdate()
    {
        // Auto-find if still missing
        if (playerHealth == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerHealth = p.GetComponent<Health>();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerHealth == null) return;

        if (fillImage != null && playerHealth.maxHealth > 0f)
        {
            fillImage.fillAmount = Mathf.Clamp01(playerHealth.currentHealth / playerHealth.maxHealth);
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.CeilToInt(playerHealth.currentHealth)} / {Mathf.CeilToInt(playerHealth.maxHealth)}";
        }
    }
}