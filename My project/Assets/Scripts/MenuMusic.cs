using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MenuMusic : MonoBehaviour

{
    public AudioClip musicClip;
    [Range(0f, 1f)] public float volume = 0.4f;

    private static MenuMusic instance;
    private AudioSource source;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.clip = musicClip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.Play();
    }

    public void StopMusic()
    {
        if (source != null) source.Stop();
    }
}