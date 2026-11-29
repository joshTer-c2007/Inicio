using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    [Tooltip("Arrastra aquí el Transform de tu personaje")]
    public Transform target;

    [Header("Configuración de cámara")]
    [Tooltip("Desplazamiento relativo respecto al personaje (Z debe ser negativo en 2D)")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Tooltip("Qué tan rápido alcanza la cámara al personaje")]
    [Min(0.01f)]
    public float smoothSpeed = 8f;

    [Header("Límites del nivel (opcional)")]
    public bool useBounds = false;
    public Vector2 minBounds;
    public Vector2 maxBounds;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.z = offset.z;

        float t = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, t);

        if (useBounds)
        {
            smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minBounds.x, maxBounds.x);
            smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minBounds.y, maxBounds.y);
        }

        Vector3 currentShake = CameraShake.Instance != null ? CameraShake.Instance.shakeOffset : Vector3.zero;
        transform.position = smoothedPosition + currentShake;
    }
}