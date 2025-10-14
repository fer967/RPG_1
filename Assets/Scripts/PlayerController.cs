using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 3f;
    private Vector2 moveInput;
    private Vector2 lastMoveDir = Vector2.down; // guarda la última dirección para disparar

    [Header("Componentes")]
    private Rigidbody2D rb;
    private Animator animator;

    private PlayerControls controls;

    [Header("Ataque")]
    public GameObject fireballPrefab;
    public Transform firePoint; // punto desde donde sale el disparo
    public float fireCooldown = 0.5f;
    private bool canShoot = true;

    [Header("Vida del jugador")]
    public int vidas = 3;

    [Header("Contador enemigos eliminados")]
    public int enemigosEliminados = 0;
    public GameObject cofrePrefab; // se muestra al matar 3 enemigos

    private bool escudoActivo = false;
    private float duracionEscudo = 8f; // duración del escudo en segundos

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();
        animator = GetComponent<Animator>();
    }


    // portal

    void Start()
    {
        if (PlayerPrefs.HasKey("SpawnX") && PlayerPrefs.HasKey("SpawnY"))
        {
            float x = PlayerPrefs.GetFloat("SpawnX");
            float y = PlayerPrefs.GetFloat("SpawnY");
            transform.position = new Vector2(x, y);
        }
    }

   


    private void OnEnable()
    {
        controls.Enable();
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        controls.Player.Attack.performed += OnAttack;  // <-- se asocia la acción Attack
    }

    private void OnDisable()
    {
        controls.Player.Move.performed -= ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled -= ctx => moveInput = Vector2.zero;
        controls.Player.Attack.performed -= OnAttack;
        controls.Disable();
    }


    private void FixedUpdate()
    {
        if (moveInput != Vector2.zero)
            lastMoveDir = moveInput;

        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);

        animator.SetFloat("Horizontal", moveInput.x);
        animator.SetFloat("Vertical", moveInput.y);
        animator.SetFloat("Speed", moveInput.sqrMagnitude);
    }


    

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed && canShoot)
        {
            DispararFireball();
        }
    }

    private void DispararFireball()
    {
        if (fireballPrefab == null || firePoint == null)
        {
            Debug.LogWarning("⚠️ Fireball o FirePoint no asignados.");
            return;
        }

        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
        var fireballScript = fireball.GetComponent<Fireball>();
        if (fireballScript != null)
            fireballScript.SetDirection(lastMoveDir);

        canShoot = false;
        Invoke(nameof(HabilitarDisparo), fireCooldown);
        animator.SetTrigger("Attack"); // si querés animación al atacar
    }

    private void HabilitarDisparo()
    {
        canShoot = true;
    }

    // Llamado desde EnemyAI cuando el enemigo lo golpea
    public void RecibirDaño()
    {
        vidas--;
        Debug.Log($"💔 Jugador recibió daño. Vidas restantes: {vidas}");

        if (vidas <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("☠️ GAME OVER");
        Time.timeScale = 0f;
        // Acá podés mostrar un panel de GameOver en tu Canvas
    }

    // Llamado desde EnemyAI al ser eliminado
    public void EnemigoEliminado()
    {
        enemigosEliminados++;
        Debug.Log($"🧱 Enemigo eliminado. Total: {enemigosEliminados}");

        if (enemigosEliminados == 3 && cofrePrefab != null)
        {
            Debug.Log("🎁 Aparece cofre de habilidad!");
            Instantiate(cofrePrefab, transform.position + new Vector3(1, 0, 0), Quaternion.identity);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cofre"))
        {
            Debug.Log("🎁 El jugador tocó el cofre");

            ActivarEscudo();

            // Opcional: desactivar o destruir el cofre
            other.gameObject.SetActive(false);
        }
    }


    public void ActivarEscudo()
    {
        if (escudoActivo) return; // si ya está activo, no repetir

        escudoActivo = true;
        Debug.Log("🛡️ Escudo activado: daño temporalmente ignorado.");

        // Desactivar escudo tras un tiempo
        Invoke(nameof(DesactivarEscudo), duracionEscudo);
    }

    private void DesactivarEscudo()
    {
        escudoActivo = false;
        Debug.Log("❌ Escudo desactivado. Ahora el jugador puede recibir daño nuevamente.");
    }


    

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Interactuar presionado");
        }
    }
}





