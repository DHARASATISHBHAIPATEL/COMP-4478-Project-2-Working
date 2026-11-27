using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class NPCBehaviour : MonoBehaviour{
    private PlayerMovement playerMovement;
    public GameObject dialoguePanel;
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public string npcName = "Tester";
    [Header("Dialogue")]
    public string[] firstDialogueLines;
    public string[] repeatDialogueLines;
    public float typingSpeed = 0.04f;
    private bool playerNearby = false;
    private bool isTalking = false;
    private bool hasTalkedBefore = false;
    private int currentLine = 0;
    private string[] currentDialogueLines;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    void Start(){
        if (dialoguePanel != null){
            dialoguePanel.SetActive(false);
        }
    }
    void Update(){
        if (Keyboard.current == null){
            return;
        }
        if (playerNearby && Keyboard.current.eKey.wasPressedThisFrame){
            if (!isTalking){
                StartDialogue();
            }
            else{
                NextLine();
            }
        }
    }
    private void StartDialogue(){
        if (playerMovement == null){
            return;
        }
        currentDialogueLines = hasTalkedBefore
            ? repeatDialogueLines
            : firstDialogueLines;

        if (currentDialogueLines == null || currentDialogueLines.Length == 0){
            Debug.LogWarning(npcName + " has no dialogue");
            return;
        }
        hasTalkedBefore = true;
        isTalking = true;
        playerMovement.canMove = false;
        currentLine = 0;
        dialoguePanel.SetActive(true);
        nameText.text = npcName;
        ShowLine();
    }
    private void NextLine(){
        if (isTyping){
            if (typingCoroutine != null){
                StopCoroutine(typingCoroutine);
            }
            dialogueText.text = currentDialogueLines[currentLine];
            isTyping = false;
            typingCoroutine = null;
            return;
        }
        currentLine++;
        if (currentLine >= currentDialogueLines.Length){
            EndDialogue();
        }
        else{
            ShowLine();
        }
    }
    private void ShowLine(){
        if (typingCoroutine != null){
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeLine());
    }
    private IEnumerator TypeLine(){
        isTyping = true;
        dialogueText.text = "";
        string line = currentDialogueLines[currentLine];
        foreach (char letter in line){
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
        typingCoroutine = null;
    }
    private void EndDialogue(){
        isTalking = false;
        isTyping = false;
        if (typingCoroutine != null){
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        if (playerMovement != null){
            playerMovement.canMove = true;
        }
        dialoguePanel.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D other){
        PlayerMovement movement =
            other.GetComponentInParent<PlayerMovement>();
        if (movement != null){
            playerMovement = movement;
            playerNearby = true;
            Debug.Log("Press E to talk to " + npcName);
        }
    }
    private void OnTriggerExit2D(Collider2D other){
        PlayerMovement movement =
            other.GetComponentInParent<PlayerMovement>();
        if (movement != null && movement == playerMovement){
            playerNearby = false;
            if (isTalking){
                EndDialogue();
            }
            playerMovement = null;
        }
    }
}
