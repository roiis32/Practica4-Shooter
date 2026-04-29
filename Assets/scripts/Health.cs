using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Sistema de Vida")]
    public int life = 100; 

    public void TakeDamage(int amount) 
    {
        life -= amount; 
        Debug.Log(gameObject.name + " ha recibido daño. Vida: " + life);

        if (life <= 0)
        {
            if (gameObject.CompareTag("Enemy"))
            {
                GetComponent<Enemy>().Die();
            }
            else if (gameObject.CompareTag("Player"))
            {
                // Ahora busca correctamente tu script PlayerControllerClase
                GetComponent<PlayerControllerClase>().Die();
            }
        }
    }
}