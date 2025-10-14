using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // 🧹 Limpiar posiciones guardadas para iniciar desde el inicio
        PlayerPrefs.DeleteKey("SpawnX");
        PlayerPrefs.DeleteKey("SpawnY");

        // Ahora sí, cargar la primera escena del juego
        SceneManager.LoadScene("Bosque1");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Juego cerrado");
    }

    public void OpenConfig()
    {
        Debug.Log("Abrir configuración");
    }
}







//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class MenuController : MonoBehaviour
//{
//    public void PlayGame()
//    {
//        SceneManager.LoadScene("Bosque1");
//    }

//    public void ExitGame()
//    {
//        Application.Quit();
//        Debug.Log("Juego cerrado");
//    }

//    public void OpenConfig()
//    {
//        // Podés abrir un panel de opciones más adelante
//        Debug.Log("Abrir configuración");
//    }
//}
