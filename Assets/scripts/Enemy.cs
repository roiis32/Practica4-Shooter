using UnityEngine;
using UnityEngine.AI; // Necesario para usar el NavMeshAgent

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    protected NavMeshAgent agent;
    protected Transform player;

   // En Enemy.cs, cambia el Start a esto:
    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // En cada frame, se llama al comportamiento del enemigo [cite: 99]
        if (player != null)
        {
            UpdateBehaviour();
        }
    }

    // Método virtual para que los scripts que hereden de este puedan sobrescribirlo 
    protected virtual void UpdateBehaviour() 
    {
        // Actualizar el destino del agente hacia el jugador [cite: 76, 98]
        agent.SetDestination(player.position); 
    }
    public void Die()
    {
        Destroy(gameObject);
    }    
}
