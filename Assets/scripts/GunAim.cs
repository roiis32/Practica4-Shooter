using UnityEngine;

public class GunAim : MonoBehaviour
{
    [Header("Posiciones")]
    [Tooltip("Posición del arma sin apuntar (relativa a la cámara)")]
    [SerializeField] private Vector3 hipPosition;
    [Tooltip("Posición del arma al apuntar (centrada)")]
    [SerializeField] private Vector3 aimPosition;
    [SerializeField] private float aimSpeed = 10f;

    // Estado booleano para saber si estamos apuntando [cite: 45]
    public bool isAiming { get; private set; }

    void Update()
    {
        // Detectar si el jugador mantiene pulsado el botón derecho del ratón [cite: 38, 43]
        isAiming = Input.GetMouseButton(1);

        // Si el botón NO está pulsado, reposo; si está pulsado, apuntado [cite: 39]
        Vector3 targetPosition = isAiming ? aimPosition : hipPosition;

        // Mover el arma de forma suave (Lerp) [cite: 44]
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * aimSpeed);
    }
}
