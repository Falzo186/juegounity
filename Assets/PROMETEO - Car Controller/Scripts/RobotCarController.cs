using System.Collections;
using UnityEngine;

/// <summary>
/// Controlador simple para un "robot" coche que avanza en línea recta
/// a una velocidad constante y con una probabilidad de cambiar hacia la
/// izquierda (desplazamiento lateral) en intervalos regulares.
///
/// Uso: Adjuntar a un GameObject con un Rigidbody. Ajustar parámetros
/// desde el Inspector.
/// </summary>
public class RobotCarController : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Velocidad en unidades Unity por segundo (por defecto 40)")]
    public float speed = 40f;

    [Header("Cambio de carril (izquierda)")]
    [Range(0f, 1f)]
    [Tooltip("Probabilidad (0-1) de iniciar un cambio de carril en cada chequeo")]
    public float changeProbability = 0.15f;

    [Tooltip("Cada cuánto (s) se chequea si se inicia un cambio de carril")]
    public float checkInterval = 2f;

    [Tooltip("Distancia lateral a moverse cuando se cambia de lado (en unidades) ")]
    public float laneChangeDistance = 2f;

    [Tooltip("Duración (s) del desplazamiento lateral")]
    public float laneChangeDuration = 1f;

    Rigidbody rb;
    bool isChangingLane = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            // Añadimos un Rigidbody si no existe para facilitar pruebas rápidas.
            rb = gameObject.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation; // evitar rotaciones indeseadas
        }
    }

    void OnEnable()
    {
        // Iniciamos el chequeo periódico para cambios de carril
        StartCoroutine(LaneChangeChecker());
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    void FixedUpdate()
    {
        // Movimiento hacia adelante constante usando Rigidbody
        Vector3 forwardVel = transform.forward * speed;
        // Mantener la velocidad solo en la dirección forward; conservar componente Y (caída/gravedad)
        Vector3 newVel = new Vector3(forwardVel.x, rb.linearVelocity.y, forwardVel.z);
        rb.linearVelocity = newVel;
    }

    IEnumerator LaneChangeChecker()
    {
        while (true)
        {
            yield return new WaitForSeconds(checkInterval);

            if (!isChangingLane)
            {
                float r = Random.value;
                if (r < changeProbability)
                {
                    StartCoroutine(DoLaneChangeLeft());
                }
            }
        }
    }

    IEnumerator DoLaneChangeLeft()
    {
        isChangingLane = true;

        Vector3 startPos = rb.position;
        // "Left" local = -transform.right
        Vector3 targetPos = startPos + (-transform.right.normalized * laneChangeDistance);

        float elapsed = 0f;
        while (elapsed < laneChangeDuration)
        {
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / laneChangeDuration);
            // Interpolación suavizada
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, smoothT);
            rb.MovePosition(pos);
            yield return new WaitForFixedUpdate();
        }

        // Asegurar posición final
        rb.MovePosition(targetPos);

        // Pequeña espera para evitar cambios continuos inmediatos
        yield return new WaitForSeconds(0.3f);

        isChangingLane = false;
    }

    void OnDrawGizmosSelected()
    {
        // Visualizar el objetivo de cambio de carril a la izquierda
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Vector3 from = transform.position;
            Vector3 to = from + (-transform.right.normalized * laneChangeDistance);
            Gizmos.DrawLine(from, to);
            Gizmos.DrawSphere(to, 0.1f);
        }
    }
}
