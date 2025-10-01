using UnityEngine;
using UnityEngine.InputSystem;

public class NPCDialogueTrigger : MonoBehaviour
{
    [Header("Líneas del diálogo")]
    public string[] dialogueLines;

    private bool isPlayerNear = false;

    [Header("Referencia al PlayerInput del jugador")]
    public PlayerInput playerInput;
    private InputAction interactAction;

    void Start()
    {
        if (playerInput != null)
        {
            interactAction = playerInput.actions["Interact"];
            interactAction.performed += OnInteract;
        }
        else
        {
            Debug.LogWarning("⚠️ No se asignó el PlayerInput en el NPC.");
        }
    }

    void OnDisable()
    {
        if (interactAction != null)
            interactAction.performed -= OnInteract;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerNear = false;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (isPlayerNear)
        {
            var dialogueManager = FindFirstObjectByType<DialogueManager>();
            if (dialogueManager != null)
            {
                //Debug.Log("🗨️ Iniciando diálogo con NPC...");
                dialogueManager.StartDialogue(dialogueLines);
            }
        }
    }
}

