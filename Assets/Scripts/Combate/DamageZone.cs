using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damage = 1;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemy = other.GetComponent<EnemyAI_Wolfman>();
            if (enemy != null)
            {
                enemy.Die();
                Debug.Log("⚔️ Enemigo derrotado");
            }
        }
    }
}

