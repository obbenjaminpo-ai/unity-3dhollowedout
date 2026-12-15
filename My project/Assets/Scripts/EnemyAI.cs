using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public float eyeHeight = 2.5f;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitAtPointTime = 1.5f;

    [Header("Combat")]
    public float detectionRange = 28f;
    public float shootRange = 18f;
    public float fireRate = 0.9f;
    public float damage = 8f;
    public LayerMask lineOfSightMask = ~0;

    [Header("Instantiate Effects")]
    public GameObject muzzleFlashPrefab;
    public GameObject impactPrefab;
    public Transform firePoint;

    [Header("Shot Line")]
    public LineRenderer shotLine;
    public float lineDuration = 0.06f;

    private NavMeshAgent agent;
    private Health health;
    private int patrolIndex;
    private float waitTimer;
    private float nextShotTime;
    private float lineTimer;
    private bool isDead;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        // Match your 2x scaled character
        agent.radius = 0.6f;
        agent.height = 3.2f;
        agent.speed = 2.2f;
        agent.stoppingDistance = 3f;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        health.OnDied += HandleDeath;

        if (shotLine != null)
        {
            shotLine.enabled = false;
            shotLine.positionCount = 2;
        }

        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (isDead || player == null || !agent.isOnNavMesh) return;

        if (lineTimer > 0f)
        {
            lineTimer -= Time.deltaTime;
            if (lineTimer <= 0f && shotLine != null)
                shotLine.enabled = false;
        }

        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 playerChest = player.position + Vector3.up * 1.6f;
        Vector3 dirToPlayer = playerChest - eyePos;
        float dist = dirToPlayer.magnitude;

        bool canSeePlayer = false;
        if (dist <= detectionRange)
        {
            if (Physics.Raycast(eyePos, dirToPlayer.normalized, out RaycastHit hit, dist, lineOfSightMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.root == player.root)
                    canSeePlayer = true;
            }
            else
            {
                canSeePlayer = true;
            }
        }

        if (canSeePlayer)
        {
            FaceTarget(player.position);

            if (dist <= shootRange)
            {
                agent.isStopped = true;

                if (Time.time >= nextShotTime)
                {
                    nextShotTime = Time.time + fireRate;
                    ShootPlayer(eyePos, playerChest);
                }
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        agent.isStopped = false;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.3f)
        {
            waitTimer = waitAtPointTime;
            GoToNextPatrolPoint();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    void FaceTarget(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);
        }
    }

    void ShootPlayer(Vector3 from, Vector3 to)
    {
        // Instantiate Muzzle Flash at fire point
        if (muzzleFlashPrefab != null)
        {
            Transform spawnPoint = firePoint != null ? firePoint : transform;
            Instantiate(muzzleFlashPrefab, spawnPoint.position, spawnPoint.rotation);
        }

        // Instantiate Impact effect at player position
        if (impactPrefab != null)
        {
            Instantiate(impactPrefab, to, Quaternion.LookRotation((to - from).normalized));
        }

        // Draw red tracer line
        if (shotLine != null)
        {
            shotLine.enabled = true;
            shotLine.SetPosition(0, from);
            shotLine.SetPosition(1, to);
            lineTimer = lineDuration;
        }

        // Damage Player
        Health playerHealth = player.GetComponentInParent<Health>();
        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
    }

    void HandleDeath()
    {
        isDead = true;

        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider c in cols) c.enabled = false;

        Destroy(gameObject, 3f);
    }
}