using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFootsteps : MonoBehaviour
{
    [Header("References")]
    public AudioSource footstepSource;
    public NavMeshAgent agent;
    public Health health;

    [Header("Audio Clips")]
    public AudioClip[] walkClips;
    public AudioClip[] runClips;

    [Header("Timing (Seconds)")]
    public float walkInterval = 0.55f;
    public float runInterval = 0.38f;

    [Header("Speed Thresholds")]
    public float runSpeedThreshold = 3.2f;
    public float minSpeedToPlay = 0.4f;

    [Header("Volume & Pitch")]
    [Range(0f, 1f)]
    public float volume = 0.5f;
    public float minPitch = 0.92f;
    public float maxPitch = 1.08f;

    private float stepTimer;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (health == null) health = GetComponent<Health>();

        if (footstepSource != null)
        {
            footstepSource.loop = false;
            footstepSource.playOnAwake = false;
        }
    }

    void Update()
    {
        if (agent == null || footstepSource == null) return;

        // Stop footsteps if enemy is dead
        if (health != null && health.IsDead)
        {
            StopFootsteps();
            return;
        }

        // Stop footsteps if agent is stopped or barely moving
        float speed = agent.velocity.magnitude;
        if (!agent.isOnNavMesh || agent.isStopped || speed < minSpeedToPlay)
        {
            StopFootsteps();
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            bool running = speed > runSpeedThreshold;
            AudioClip[] pool = running && runClips != null && runClips.Length > 0
                ? runClips
                : walkClips;

            stepTimer = running ? runInterval : walkInterval;

            if (!footstepSource.isPlaying)
                PlayRandomClip(pool, volume);
        }
    }

    void StopFootsteps()
    {
        stepTimer = 0f;
        if (footstepSource.isPlaying)
            footstepSource.Stop();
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