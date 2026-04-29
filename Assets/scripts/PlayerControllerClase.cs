using System;
using UnityEngine;
using UnityEngine.SceneManagement; 

[RequireComponent (typeof(Rigidbody))]
public class PlayerControllerClase : MonoBehaviour
{
    [SerializeField] private Rigidbody m_rigidbody;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float RotationSpeed = 1.5f;

    [SerializeField] private Transform cameraTransform;

    // Guardamos la rotación de la cámara para que el Clamp funcione perfecto
    private float rotacionCamaraX = 0f;

    void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    public void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        
        // 1. Girar el cuerpo del jugador hacia los lados (Eje Y)
        transform.Rotate(mouseX * RotationSpeed * transform.up);

        // 2. Girar la cámara hacia arriba/abajo (Eje X) y limitarla (Clamp)
        rotacionCamaraX -= mouseY * RotationSpeed; // Restamos para que no esté invertido
        rotacionCamaraX = Mathf.Clamp(rotacionCamaraX, -90f, 90f); // ¡Ahora sí se guarda el límite!
        
        cameraTransform.localRotation = Quaternion.Euler(rotacionCamaraX, 0, 0);
    }

    void FixedUpdate() 
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // LA SOLUCIÓN: Usar transform.right y transform.forward para moverse hacia donde miras
        Vector3 moveDir = (transform.right * h + transform.forward * v).normalized; // .normalized evita que corras el doble en diagonal

        Vector3 velocity = moveDir * moveSpeed;
        
        // Mantenemos la gravedad
        velocity.y = m_rigidbody.linearVelocity.y; 

        m_rigidbody.linearVelocity = velocity;
    }

    public void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}