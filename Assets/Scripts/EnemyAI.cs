using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public float rangoDeteccion = 4f;
    private Transform player;
    private Animator animator;
    public int damage = 1; // Por si querés ajustar el daño según tipo de enemigo

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia < rangoDeteccion)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.position += (Vector3)dir * speed * Time.deltaTime;
            animator.SetBool("Atacando", true);
        }
        else
        {
            animator.SetBool("Atacando", false);
        }
    }


    public void RecibirDaño()
    {
        Debug.Log($"{name} eliminado");

        // Avisamos al GameManager que un enemigo fue eliminado
        if (GameManager.Instance != null)
            GameManager.Instance.EnemigoEliminado();

        // Destruimos el enemigo
        Destroy(gameObject);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log($"{name} colisionó con el jugador 🩸");

            // Llama al GameManager para reducir una vida
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReducirVida();
            }

            // Opcional: podés destruir al enemigo tras chocar
            // Destroy(gameObject);
        }
    }



    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.collider.CompareTag("Player"))
    //    {
    //        Debug.Log($"{name} colisionó con el jugador");
    //        // más adelante podemos hacer daño al jugador
    //    }
    //}

}

