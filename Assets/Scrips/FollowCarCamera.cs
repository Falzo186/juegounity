using UnityEngine;

public class FollowCarCamera : MonoBehaviour
{
    [Header("Configuración de Seguimiento")]
    [Tooltip("El objeto del carro que la cámara seguirá (normalmente el objeto con CarController).")]
    public Transform target;

    [Tooltip("Distancia detrás del carro.")]
    public float distance = 6f;

    [Tooltip("Altura de la cámara respecto al carro.")]
    public float height = 3f;

    [Tooltip("Velocidad con la que la cámara sigue al carro.")]
    public float followSpeed = 5f;

    [Tooltip("Qué tan rápido rota la cámara para mirar al carro.")]
    public float rotationSpeed = 7f;

    [Tooltip("Si está activo, la cámara suaviza su rotación.")]
    public bool smoothRotation = true;

    private Vector3 targetPosition;

    void LateUpdate()
    {
        if (target == null) return;

        // --- 1. Calculamos la posición deseada ---
        // Posición detrás del carro, usando su dirección hacia atrás
        Vector3 offset = -target.forward * distance + Vector3.up * height;
        targetPosition = target.position + offset;

        // --- 2. Movemos la cámara suavemente a esa posición ---
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

        // --- 3. Rotación: que la cámara mire hacia el carro ---
        Quaternion lookRotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);

        if (smoothRotation)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
        else
        {
            transform.rotation = lookRotation;
        }
    }
}
