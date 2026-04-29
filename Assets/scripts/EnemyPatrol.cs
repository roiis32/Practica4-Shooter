using UnityEngine;

// Heredamos de Enemy
public class EnemyPatrol : Enemy 
{
    [Header("Configuración Patrulla")]
    public Transform[] patrolPoints; // Puntos a los que irá
    public float detectionRange = 5f; // Distancia para empezar a perseguir
    
    private int currentPoint = 0;

    // Sobrescribimos el comportamiento del Update
    protected override void UpdateBehaviour() 
    {
        // Calculamos la distancia entre este enemigo y el jugador
        float distance = Vector3.Distance(transform.position, player.position); 

        if (distance < detectionRange) 
        { 
            // Si está cerca, perseguir al jugador (código del documento)
            agent.SetDestination(player.position); 
        }
        else 
        {
            // Si no está cerca, patrullar
            Patrol(); 
        }
    }

    void Patrol() 
    {
        // Si no hay puntos asignados, no hacemos nada
        if (patrolPoints.Length == 0) return; 

        // Ir al punto actual
        agent.SetDestination(patrolPoints[currentPoint].position); 

        // Si ya hemos llegado al punto (estamos a menos de 1 unidad de distancia)
        if (Vector3.Distance(transform.position, patrolPoints[currentPoint].position) < 1f) 
        {
            // Pasar al siguiente punto, y si es el último, volver al 0
            currentPoint = (currentPoint + 1) % patrolPoints.Length; 
        }
    }
}