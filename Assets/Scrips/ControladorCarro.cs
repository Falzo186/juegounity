using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 2f;     // Velocidad base constante
    public float maxSpeed = 10f;     // Velocidad máxima al acelerar
    public float acceleration = 5f;  // Cuánto se incrementa la velocidad por segundo al presionar W
    public float deceleration = 3f;  // Cuánto se reduce la velocidad por segundo cuando no se presiona W
    public float turnSpeed = 70f;    // Qué tan rápido gira (grados por segundo)
    public float lateralSpeed = 5f;  // Cuánto se desliza al girar (sensación de movimiento lateral)

    [Header("Configuración de Freno y Física")]
    public float normalDrag = 0.5f;
    public float brakeDrag = 2f;

    [Header("Modelo visual del carro (opcional)")]
    public Transform carModel;
    public float tiltAmount = 10f; // Inclinación visual al girar

    private Rigidbody rb;
    private float horizontalInput;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Este script necesita un Rigidbody.");
        }

        // Mantiene el carro más estable (baja el centro de masa)
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
        rb.freezeRotation = false;

        currentSpeed = moveSpeed;
    }

    void Update()
    {
        // Lectura de A y D
        horizontalInput = Input.GetAxis("Horizontal");

        // --- Inclinación visual al girar ---
        if (carModel != null)
        {
            float tiltZ = -horizontalInput * tiltAmount;
            Quaternion targetTilt = Quaternion.Euler(0, 0, tiltZ);
            carModel.localRotation = Quaternion.Slerp(carModel.localRotation, targetTilt, Time.deltaTime * 5f);
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Aceleración con W
        if (Input.GetKey(KeyCode.W))
        {
            currentSpeed = Mathf.Min(currentSpeed + acceleration * Time.fixedDeltaTime, maxSpeed);
        }
        else
        {
            // Cuando no se presiona W, desacelera hasta la velocidad base moveSpeed
            currentSpeed = Mathf.Max(currentSpeed - deceleration * Time.fixedDeltaTime, moveSpeed);
        }

        // Siempre avanza hacia adelante (no se detiene)
        Vector3 forwardMove = transform.forward * currentSpeed * Time.fixedDeltaTime;

        // Agrega un ligero movimiento lateral al girar (sensación de derrape controlado)
        Vector3 sideMove = transform.right * horizontalInput * lateralSpeed * Time.fixedDeltaTime;

        // Mueve el carro combinando avance + leve desplazamiento lateral
        rb.MovePosition(rb.position + forwardMove + sideMove);

        // Gira el carro sobre el eje Y
        float turn = horizontalInput * turnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}
