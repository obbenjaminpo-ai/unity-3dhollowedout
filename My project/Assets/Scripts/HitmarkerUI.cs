using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitmarkerUI : MonoBehaviour
{
    public static HitmarkerUI Instance;

    [Header("UI")]
    public GameObject hitmarkerObject;
    public float showDuration = 0.12f;

    private float timer;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (hitmarkerObject != null)
            hitmarkerObject.SetActive(false);
    }

    void Update()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f && hitmarkerObject != null)
                hitmarkerObject.SetActive(false);
        }
    }

    public void ShowHit()
    {
        if (hitmarkerObject == null) return;
        hitmarkerObject.SetActive(true);
        timer = showDuration;
    }
}