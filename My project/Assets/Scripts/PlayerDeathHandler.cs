using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerDeathHandler : MonoBehaviour
{
    [Header("References")]
    public Health health;
    public Animator animator;

    [Header("Death Settings")]
    public string deathStateName = "Death";
    public float gameOverDelay = 2.0f;

    private bool hasDied = false;

    void Start()
    {
        if (health == null) health = GetComponent<Health>();

        // Find an Animator that actually has a controller
        if (animator == null || animator.runtimeAnimatorController == null)
        {
            foreach (var a in GetComponentsInChildren<Animator>(true))
            {
                if (a.runtimeAnimatorController != null)
                {
                    animator = a;
                    break;
                }
            }
        }

        if (health != null)
            health.OnDied += OnPlayerDied;
    }

    void OnDestroy()
    {
        if (health != null)
            health.OnDied -= OnPlayerDied;
    }

    void OnPlayerDied()
    {
        if (hasDied) return;
        hasDied = true;
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        // Disable player controls
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        PlayerWeapons pw = GetComponent<PlayerWeapons>();
        if (pw != null) pw.enabled = false;

        PlayerInteraction pi = GetComponent<PlayerInteraction>();
        if (pi != null) pi.enabled = false;

        PauseMenu pm = FindObjectOfType<PauseMenu>();
        if (pm != null) pm.enabled = false;

        // Stop scripts that lock hips/legs so death animation can play naturally
        foreach (var h in GetComponentsInChildren<KeepHipsInPlace>())
            h.enabled = false;
        foreach (var l in GetComponentsInChildren<LowerBodyAim>())
            l.enabled = false;

        // Play Death state directly
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            int hash = Animator.StringToHash(deathStateName);

            if (animator.HasState(0, hash))
            {
                animator.Play(hash, 0, 0f);
            }
            else
            {
                Debug.LogWarning($"Death state '{deathStateName}' was not found in Animator Controller '{animator.runtimeAnimatorController.name}'.");
            }
        }
        else
        {
            Debug.LogWarning("PlayerDeathHandler: No Animator with an AnimatorController found on Player or children.");
        }

        yield return new WaitForSecondsRealtime(gameOverDelay);

        if (GameOverManager.Instance != null)
            GameOverManager.Instance.TriggerGameOver();
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }
}