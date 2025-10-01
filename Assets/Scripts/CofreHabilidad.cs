using UnityEngine;

public class CofreHabilidad : MonoBehaviour
{
    private bool activo = false;

    public void Aparecer()
    {
        gameObject.SetActive(true);
        activo = true;
        Debug.Log("🎁 El cofre ha aparecido!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!activo) return;

        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null)
                player.ActivarEscudo();

            gameObject.SetActive(false);
        }
    }
}
