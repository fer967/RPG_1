using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject dialogPanel;
    public TMP_Text dialogText;

    private string[] lines;
    private int currentLine = 0;
    private bool isActive = false;

    private PlayerControls controls;

    [Header("Configuración")]
    public float tiempoAutoCierre = 2f; 

    void Awake()
    {
        controls = new PlayerControls();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Interact.performed -= OnInteract;
        controls.Player.Disable();
    }

    public void StartDialogue(string[] dialogueLines)
    {
        lines = dialogueLines;
        currentLine = 0;
        dialogPanel.SetActive(true);
        dialogText.text = lines[currentLine];
        isActive = true;

        StartCoroutine(EnableInputNextFrame());
        //Debug.Log($"Diálogo iniciado. Total líneas: {lines.Length}");
    }

    private IEnumerator EnableInputNextFrame()
    {
        yield return null;
        controls.Player.Interact.performed += OnInteract;
    }



    private void OnInteract(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        currentLine++;
        //Debug.Log($"Avanzando a línea {currentLine} / total {lines.Length}");

        if (currentLine < lines.Length)
        {
            Debug.Log($"Mostrando: {lines[currentLine]}");
            dialogText.text = lines[currentLine];
            StartCoroutine(CerrarDespuesDeTiempo());                 // modificacion por que se quedaba en segundo dialogo
        }
        else
        {
            Debug.Log("Llegó al final del diálogo");
            //StartCoroutine(CerrarDespuesDeTiempo());
        }
    }



    private IEnumerator CerrarDespuesDeTiempo()
    {
        Debug.Log("Llegó al final del diálogo, cerrando pronto...");
        yield return new WaitForSeconds(tiempoAutoCierre);
        EndDialogue();
    }

    void EndDialogue()
    {
        isActive = false;
        dialogPanel.SetActive(false);
        controls.Player.Interact.performed -= OnInteract;
        Debug.Log("Diálogo terminado.");
    }
}










