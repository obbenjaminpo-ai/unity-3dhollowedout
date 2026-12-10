using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Transform rayOrigin;                 // usually camera
    public float range = 3f;
    public LayerMask interactLayers = ~0;
    public KeyCode interactKey = KeyCode.E;
    public UIManager ui;

    private IInteractable current;

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (current != null) { current = null; if (ui) ui.SetInteractPrompt(""); }
            return;
        }

        current = null;
        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range, interactLayers,
                            QueryTriggerInteraction.Collide))
        {
            current = hit.collider.GetComponentInParent<IInteractable>();
        }

        if (ui != null)
            ui.SetInteractPrompt(current != null ? $"[E] {current.Prompt}" : "");

        if (current != null && Input.GetKeyDown(interactKey))
            current.Interact(gameObject);
    }
}