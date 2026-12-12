using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCInteractable : MonoBehaviour, IInteractable
{
    [Header("NPC Settings")]
    public string npcName = "Guard";
    public string promptMessage = "Talk to Guard";

    [Header("Dialogue")]
    [TextArea(3, 5)] // Makes a nice big text box in the Inspector
    public string[] dialogueLines;

    // This is required by the IInteractable interface
    public string Prompt => promptMessage;

    // This runs when the player presses E while looking at the NPC
    public void Interact(GameObject interactor)
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(npcName, dialogueLines);
        }
    }
}