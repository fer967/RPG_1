using UnityEngine;
using UnityEngine.SceneManagement;

public class DuendeHealth : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;
    private Animator animator;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        animator.SetTrigger("Hurt");
        Debug.Log($"💔 Duende recibió daño. HP restante: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        animator.SetTrigger("Death");
        Debug.Log("☠️ Duende ha muerto");
        Invoke(nameof(RestartScene), 2f);
    }

    void RestartScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
}
