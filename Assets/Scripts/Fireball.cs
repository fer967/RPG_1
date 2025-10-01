using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 2f;
    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifetime); // se destruye sola luego de un tiempo
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si choca con un enemigo
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("🔥 Fireball impactó con enemigo");

            EnemyAI enemy = other.GetComponent<EnemyAI>();
            if (enemy != null)
                enemy.RecibirDaño();

            Destroy(gameObject);
        }
        // Si choca con cualquier otra cosa (pared, obstáculo, etc.)
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}




