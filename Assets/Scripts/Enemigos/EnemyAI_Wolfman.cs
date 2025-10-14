using UnityEngine;

public class EnemyAI_Wolfman : MonoBehaviour
{
    public float speed = 2f;
    public float detectionRange = 5f;
    public float attackRange = 1f;
    public int damage = 1;
    public float attackCooldown = 1.5f;

    private Transform duende;
    private Animator animator;
    private float lastAttackTime;

    private enum State { Idle, Walk, Attack, Death }
    private State currentState = State.Idle;

    void Start()
    {
        duende = GameObject.FindGameObjectWithTag("Duende")?.transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (currentState == State.Death || duende == null) return;

        float distance = Vector2.Distance(transform.position, duende.position);

        if (distance < attackRange)
        {
            Attack();
        }
        else if (distance < detectionRange)
        {
            MoveTowardsDuende();
        }
        else
        {
            Idle();
        }
    }

    void Idle()
    {
        if (currentState != State.Idle)
        {
            currentState = State.Idle;
            animator.Play("Idle");
        }
    }

    void MoveTowardsDuende()
    {
        currentState = State.Walk;

        Vector2 direction = (duende.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, duende.position, speed * Time.deltaTime);

        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
        animator.Play("Walk");
    }

    void Attack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;

        currentState = State.Attack;
        animator.Play("Attack");
        lastAttackTime = Time.time;

        // Aplicar daño al Duende
        if (duende != null)
        {
            float distance = Vector2.Distance(transform.position, duende.position);
            if (distance <= attackRange)
            {
                duende.GetComponent<DuendeHealth>()?.TakeDamage(damage);
            }
        }
    }

    public void Die()
    {
        if (currentState == State.Death) return;
        currentState = State.Death;
        animator.Play("Death");
        Destroy(gameObject, 1.2f);
    }
}

