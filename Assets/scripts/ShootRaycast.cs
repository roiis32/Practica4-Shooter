using UnityEngine;

public class ShootRaycast : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private float fireRate = 0.5f; // Controlar cadencia/intervalos de disparo [cite: 55]
    [SerializeField] private float maxRange = 100f; // Rango máximo [cite: 59]
    [SerializeField] private Transform firePoint;   // Origen (posición del arma o cámara) [cite: 57]
    
    private float nextFireTime = 0f;
    private GunAim gunAim;

    void Start()
    {
        // Obtenemos el script GunAim para comprobar si estamos apuntando
        gunAim = GetComponent<GunAim>(); 
    }

    void Update()
    {
        // Detectar el input de disparo (clic izquierdo) [cite: 54]
        if (Input.GetMouseButtonDown(0))
        {
            // Limitar la cadencia de disparo con un contador [cite: 52]
            if (Time.time >= nextFireTime)
            {
                // Solo podrá disparar si está en modo aim [cite: 41]
                if (gunAim != null && gunAim.isAiming) 
                {
                    nextFireTime = Time.time + fireRate;
                    FireRaycast();
                }
            }
        }
    }

   void FireRaycast()
    {
        RaycastHit hit; 
        
        if (Physics.Raycast(firePoint.position, firePoint.forward, out hit, maxRange))
        {
            // Intentamos obtener el script Health del objeto al que hemos disparado
            Health targetHealth = hit.transform.GetComponent<Health>();
            
            // Si el objeto tiene el script Health, le hacemos daño
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(35); // Resta 35 de vida por tiro (ajústalo a tu gusto)
            }
        }
    }
}