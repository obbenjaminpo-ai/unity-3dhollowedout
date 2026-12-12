using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI Elements")]
    public GameObject dialoguePanel;
    public Text nameText;
    public Text dialogueText;
    public Text hintText; // NEW: For the "Press E" hint

    private string[] currentLines;
    private int currentLineIndex;
    private bool isTyping;
    private bool isTalking;
    private float inputCooldown = 0f; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (inputCooldown > 0f) inputCooldown -= Time.deltaTime;

        if (isTalking)
        {
            // NEW: Press Y to instantly finish the conversation at any time
            if (Input.GetKeyDown(KeyCode.Y))
            {
                EndDialogue();
                return;
            }

            // Press E to advance (only if not currently typing)
            if (inputCooldown <= 0f && Input.GetKeyDown(KeyCode.E) && !isTyping)
            {
                NextLine();
            }
        }
    }

    public void StartDialogue(string npcName, string[] lines)
    {
        if (isTalking) return;

        isTalking = true;
        dialoguePanel.SetActive(true);
        nameText.text = npcName;
        currentLines = lines;
        currentLineIndex = 0;
        inputCooldown = 0.2f; 

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UpdateHintText(); // NEW: Set the hint text
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";
        
        foreach (char letter in currentLines[currentLineIndex].ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f); 
        }
        
        isTyping = false;
    }

    void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < currentLines.Length)
        {
            UpdateHintText(); // Update hint for the next line
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    // NEW: Changes the hint based on if it's the last line or not
    void UpdateHintText()
    {
        if (hintText != null)
        {
            if (currentLineIndex == currentLines.Length - 1)
            {
                hintText.text = "[E] to Talk again, [Y] to Finish";
            }
            else
            {
                hintText.text = "[E] to Continue, [Y] to Finish";
            }
        }
    }

    void EndDialogue()
    {
        isTalking = false;
        dialoguePanel.SetActive(false);
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}