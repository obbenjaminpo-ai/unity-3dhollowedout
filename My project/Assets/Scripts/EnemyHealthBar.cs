using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthBar : MonoBehaviour
{
    public Health health;
    public Image fillImage;

    private Transform camTransform;

    void Start()
    {
        if (health == null)
            health = GetComponentInParent<Health>();

        if (fillImage == null)
            fillImage = transform.Find("Fill")?.GetComponent<Image>();

        camTransform = Camera.main != null ? Camera.main.transform : null;
    }

    void LateUpdate()
    {
        // 1. Face the camera
        if (camTransform != null)
            transform.rotation = camTransform.rotation;

        // 2. Re-find health if missing (e.g. spawned prefab timing)
        if (health == null)
            health = GetComponentInParent<Health>();

        // 3. Update bar directly from Health
        if (health != null && fillImage != null && health.maxHealth > 0f)
        {
            fillImage.fillAmount = Mathf.Clamp01(health.currentHealth / health.maxHealth);
        }
    }
}