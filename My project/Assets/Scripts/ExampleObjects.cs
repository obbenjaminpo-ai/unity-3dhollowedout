using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Attach to a crate / door / pickup
public class ExampleInteractable : MonoBehaviour, IInteractable
{
    public string prompt = "Open Crate";
    public string Prompt => prompt;

    public void Interact(GameObject interactor)
    {
        Debug.Log($"{interactor.name} interacted with {name}");
        // Do something: open, pick up, trigger event...
    }
}

// Attach to a target dummy
public class ExampleTarget : MonoBehaviour, IDamageable
{
    public float health = 100f;

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log($"{name} took {amount} dmg -> {health}");
        if (health <= 0f) Destroy(gameObject);
    }
}