using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInteractable : MonoBehaviour, IInteractable
{
    public string promptMessage = "Open Door";
    public Transform doorHinge;
    public float openAngle = 90f;
    public float speed = 3f;

    public string Prompt => promptMessage;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    void Start()
    {
        if (doorHinge != null)
            closedRotation = doorHinge.localRotation;
        
        targetRotation = closedRotation;
    }

    void Update()
    {
        if (doorHinge != null)
        {
            // Smoothly rotate the door
            doorHinge.localRotation = Quaternion.Slerp(doorHinge.localRotation, targetRotation, Time.deltaTime * speed);
        }
    }

    public void Interact(GameObject interactor)
    {
        isOpen = !isOpen;
        
        if (isOpen)
        {
            promptMessage = "Close Door";
            targetRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
        }
        else
        {
            promptMessage = "Open Door";
            targetRotation = closedRotation;
        }
    }
}