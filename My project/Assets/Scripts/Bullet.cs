using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 50f;
    public float damage = 25f;
    public float lifeTime = 3f; // Destroy bullet after 3 seconds to save memory

    private float range;
    private Vector3 startPosition;

    public void Setup(float bulletDamage, float bulletRange)
    {
        damage = bulletDamage;
        range = bulletRange;
        startPosition = transform.position;
        
        // Destroy the bullet after a few seconds so it doesn't fly forever
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Move the bullet forward every frame
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // If the bullet travels further than the gun's range, destroy it
        if (Vector3.Distance(startPosition, transform.position) > range)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignore hitting the player who shot it
        if (other.CompareTag("Player")) return;

        // Try to deal damage to whatever we hit
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(damage);
        }

        // Destroy the bullet when it hits something
        Destroy(gameObject);
    }
}