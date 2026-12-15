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
    public int maxAliveEnemies = 4; // Kept so Inspector doesn't lose value
    public float spawnInterval = 4f; // Unused now (kept for compatibility)
    public bool spawnOnStart = true;

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnAllEnemiesOnce();
        }
    }

    void SpawnAllEnemiesOnce()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        int count = Mathf.Min(spawnPoints.Length, maxAliveEnemies);

        for (int i = 0; i < count; i++)
        {
            Transform point = spawnPoints[i];
            if (point == null) continue;

            // Instantiate each enemy once at the beginning of the game
            GameObject spawned = Instantiate(enemyPrefab, point.position, point.rotation);

            EnemyAI ai = spawned.GetComponent<EnemyAI>();
            if (ai != null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null) ai.player = playerObj.transform;

                ai.patrolPoints = patrolPoints;
            }
        }
    }
}