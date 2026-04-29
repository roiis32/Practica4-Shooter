using UnityEngine;
using TMPro; // Necesario para usar TextMeshPro

public class UIUpdater : MonoBehaviour
{
    [Header("Elementos de UI")]
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoEnemigos;

    [Header("Referencias")]
    // Referencia al Health del jugador
    public Health healthJugador; 

    void Update()
    {
        // 1. Actualizar la vida mostrada en pantalla
        if (healthJugador != null && textoVida != null)
        {
            textoVida.text = "Vida: " + healthJugador.life.ToString();
        }

        // 2. Mostrar el número de enemigos activos en la escena
        // Buscamos todos los objetos que tengan la etiqueta "Enemy"
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");
        
        if (textoEnemigos != null)
        {
            textoEnemigos.text = "Enemigos: " + enemigos.Length.ToString();
        }
    }
}