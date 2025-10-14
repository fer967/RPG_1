using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DuendeController : MonoBehaviour
{
    private PlayerControls controls;
    private Vector2 moveInput;
    private Animator animator;
    private Rigidbody2D rb;
    public float speed = 3f;

    private Vector2 lastMoveDir;

    void Awake()
    {
        controls = new PlayerControls();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }


    // portal de menu a Bosque1
    void Start()
    {
        // Solo aplicar posición si no venís del menú
        if (SceneManager.GetActiveScene().name != "SampleScene" &&
            PlayerPrefs.HasKey("SpawnX") && PlayerPrefs.HasKey("SpawnY"))
        {
            float x = PlayerPrefs.GetFloat("SpawnX");
            float y = PlayerPrefs.GetFloat("SpawnY");
            transform.position = new Vector2(x, y);
        }
    }



    void OnEnable()
    {
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        controls.Player.Attack.performed += ctx => Atacar();
        controls.Player.Interact.performed += ctx => Interactuar();
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }


    void FixedUpdate()
    {
        // Movimiento físico
        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);

        // Si se está moviendo, guardar la última dirección
        if (moveInput != Vector2.zero)
            lastMoveDir = moveInput;

        // Actualizar parámetros del Animator
        animator.SetFloat("MoveX", moveInput.x);
        animator.SetFloat("MoveY", moveInput.y);
        animator.SetBool("IsMoving", moveInput != Vector2.zero);

        // Guardar la última dirección para idle
        animator.SetFloat("LastMoveX", lastMoveDir.x);
        animator.SetFloat("LastMoveY", lastMoveDir.y);
    }


    
    void Atacar()
    {
        animator.SetTrigger("Attack");
        Debug.Log("💥 Duende ataca!");
    }

    void Interactuar()
    {
        Debug.Log("🗣️ Duende interactúa");
    }
}


