using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("References")]
    public AudioSource footstepSource;
    public PlayerController playerController;
    public CharacterController characterController;

    [Header("Audio Clips")]
    public AudioClip[] walkClips;
    public AudioClip[] runClips;
    public AudioClip[] crouchClips;
    public AudioClip[] landClips;

    [Header("Timing (Seconds)")]
    public float walkInterval = 0.52f;
    public float runInterval = 0.34f;
    public float crouchInterval = 0.70f;

    [Header("Volume & Pitch")]
    [Range(0f, 1f)]
    public float volume = 0.5f;
    public float minPitch = 0.92f;
    public float maxPitch = 1.08f;

    private float stepTimer;
    private bool wasGrounded = true;

    void Start()
    {
        if (playerController == null) playerController = GetComponent<PlayerController>();
        if (characterController == null) characterController = GetComponent<CharacterController>();

        if (footstepSource != null)
        {
            footstepSource.loop = false;
            footstepSource.playOnAwake = false;
        }
    }

    void Update()
    {
        if (playerController == null || characterController == null || footstepSource == null)
            return;

        bool grounded = characterController.isGrounded;
        float speed = playerController.CurrentSpeed;

        // Landing sound
        if (!wasGrounded && grounded)
        {
            PlayRandomClip(landClips, volume * 1.1f);
        }
        wasGrounded = grounded;

        // STOP immediately when standing still, airborne, or sliding
        if (!grounded || speed < 0.5f || playerController.IsSliding)
        {
            stepTimer = 0f;
            if (footstepSource.isPlaying)
                footstepSource.Stop();
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            float interval;
            AudioClip[] pool;

            if (playerController.IsCrouching)
            {
                interval = crouchInterval;
                pool = (crouchClips != null && crouchClips.Length > 0) ? crouchClips : walkClips;
            }
            else if (speed > 3f)
            {
                interval = runInterval;
                pool = (runClips != null && runClips.Length > 0) ? runClips : walkClips;
            }
            else
            {
                interval = walkInterval;
                pool = walkClips;
            }

            stepTimer = interval;

            if (!footstepSource.isPlaying)
            {
                float vol = playerController.IsCrouching ? volume * 0.4f : volume;
                PlayRandomClip(pool, vol);
            }
        }
    }

    void PlayRandomClip(AudioClip[] clips, float vol)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        footstepSource.Stop();
        footstepSource.clip = clip;
        footstepSource.pitch = Random.Range(minPitch, maxPitch);
        footstepSource.volume = vol;
        footstepSource.Play();
    }
}