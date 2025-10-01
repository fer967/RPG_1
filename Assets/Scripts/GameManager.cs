using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias del juego")]
    public GameObject cofre;        // Aparece al eliminar 3 enemigos
    public GameObject panelGameOver; // Panel de Game Over en el Canvas

    [Header("UI")]
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoEnemigos;

    [Header("Estadísticas del juego")]
    private int vidasJugador = 3;
    private int enemigosEliminados = 0;

    private void Awake()
    {
        // Singleton básico
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        ActualizarTextoVidas();
        ActualizarTextoEnemigos();

        if (panelGameOver != null)
            panelGameOver.SetActive(false); // Aseguramos que arranque oculto
    }

    // 🔥 Llamado desde PlayerController cuando recibe daño
    public void ReducirVida()
    {
        vidasJugador--;
        ActualizarTextoVidas();

        Debug.Log($"💔 Vida perdida. Quedan {vidasJugador}");

        if (vidasJugador <= 0)
        {
            GameOver();
        }
    }

    // 🧟 Llamado desde EnemyAI cuando un enemigo muere
    public void EnemigoEliminado()
    {
        enemigosEliminados++;
        Debug.Log("✅ Enemigo eliminado. Total: " + enemigosEliminados);

        ActualizarTextoEnemigos();

        if (enemigosEliminados >= 3 && cofre != null)
        {
            cofre.SetActive(true);
            Debug.Log("🎁 ¡Cofre activado!");
        }
    }

    // 🧱 Actualiza la UI
    private void ActualizarTextoVidas()
    {
        if (textoVidas != null)
            textoVidas.text = $"Vidas: {vidasJugador}";
    }

    private void ActualizarTextoEnemigos()
    {
        if (textoEnemigos != null)
            textoEnemigos.text = $"Enemigos eliminados: {enemigosEliminados}";
    }

    // 💀 Fin del juego
    private void GameOver()
    {
        Debug.Log("💀 GAME OVER");

        Time.timeScale = 0f; // pausa el juego

        if (panelGameOver != null)
            panelGameOver.SetActive(true); // muestra el panel

        // opcional: ocultar HUD
        if (textoVidas != null) textoVidas.gameObject.SetActive(false);
        if (textoEnemigos != null) textoEnemigos.gameObject.SetActive(false);
    }

    // 🔄 Reiniciar (para botón "Reintentar")
    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}






