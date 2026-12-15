using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab")]
    public GameObject enemyPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Patrol Points (For spawned enemies)")]
    public Transform[] patrolPoints;

    [Header("Wave Settings")]
    public int maxAliveEnemies = 4;
    public float spawnInterval = 4f;
    public bool spawnOnStart = true;

    private float spawnTimer;
    private int aliveCount;

    void Start()
    {
        if (spawnOnStart)
            SpawnEnemy();

        spawnTimer = spawnInterval;
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f && aliveCount < maxAliveEnemies)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    public void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        int index = Random.Range(0, spawnPoints.Length);
        Transform point = spawnPoints[index];

        // Instantiate enemy
        GameObject spawned = Instantiate(enemyPrefab, point.position, point.rotation);
        aliveCount++;

        // Pass scene references to the spawned enemy
        EnemyAI ai = spawned.GetComponent<EnemyAI>();
        if (ai != null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) ai.player = playerObj.transform;

            ai.patrolPoints = patrolPoints;
        }

        // Track when it dies
        Health h = spawned.GetComponentInChildren<Health>();
        if (h != null)
        {
            h.OnDied += () => aliveCount--;
        }
    }
}