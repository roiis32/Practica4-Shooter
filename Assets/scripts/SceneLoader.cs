using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena [cite: 263]

public class SceneLoader : MonoBehaviour
{
    // Método para cargar una escena por su nombre
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName); 
    }
}