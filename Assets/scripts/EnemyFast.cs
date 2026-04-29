using UnityEngine;

// Heredamos de Enemy en lugar de MonoBehaviour
public class EnemyFast : Enemy 
{
    [Header("Configuración Fast")]
    [SerializeField] private float runSpeed = 8f; // Velocidad mayor

    protected override void Start()
    {
        // Llamamos al Start del padre (Enemy) para que busque al jugador y al agent
        base.Start(); 
        
        // Modificamos la velocidad del NavMeshAgent
        if (agent != null)
        {
            agent.speed = runSpeed;
        }
    }
    
    // No necesitamos sobrescribir UpdateBehaviour porque queremos que persiga al jugador igual que el padre
}