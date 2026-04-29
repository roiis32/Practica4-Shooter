using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cargar escenas

public class GameManager : MonoBehaviour
{
    private bool juegoTerminado = false;

    void Update()
    {
        // Si el juego ya terminó, no hacemos nada más
        if (juegoTerminado) return;

        // Buscamos todos los objetos que tengan la etiqueta "Enemy"
        GameObject[] enemigosVivos = GameObject.FindGameObjectsWithTag("Enemy");
        
        // Si la lista está vacía (0 enemigos), activamos la victoria
        if (enemigosVivos.Length == 0)
        {
            GanarJuego();
        }
    }

    void GanarJuego()
    {
        juegoTerminado = true;
        Debug.Log("¡Has eliminado a todos los enemigos! Cargando victoria...");
        
        // Carga la escena de victoria. ¡Asegúrate de que el nombre coincide exactamente!
        SceneManager.LoadScene("Victory");
    }
}