using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Smooth camera follow script for a car racing game (Multiplayer).
/// Attach this script to the root Prefab GameObject.
/// Hierarchy: CarPrefab (this script) > Camera, Car
/// </summary>
public class CameraFollow : NetworkBehaviour
{
    [Header("Target")]
    [Tooltip("Das Auto-Child hier reinziehen")]
    public Transform target;

    [Header("Kamera")]
    [Tooltip("Die Kamera aus dem Prefab hier reinziehen")]
    public Camera playerCamera;

    [Header("Position Settings")]
    [Tooltip("Offset hinter und über dem Auto")]
    public Vector3 offset = new Vector3(0f, 4f, -8f);

    [Tooltip("Wie smooth die Kamera folgt (kleiner = smoother)")]
    [Range(1f, 20f)]
    public float positionSmoothSpeed = 6f;

    [Header("Rotation Settings")]
    [Tooltip("Wie smooth die Kamera rotiert")]
    [Range(1f, 20f)]
    public float rotationSmoothSpeed = 5f;

    [Tooltip("Neigungswinkel nach unten in Grad")]
    [Range(0f, 30f)]
    public float pitchAngle = 8f;

    [Header("Speed-based FOV")]
    [Tooltip("Dynamisches FOV basierend auf Geschwindigkeit")]
    public bool useDynamicFOV = true;

    [Tooltip("FOV im Stillstand")]
    public float baseFOV = 65f;

    [Tooltip("Maximales Extra-FOV bei Höchstgeschwindigkeit")]
    public float maxExtraFOV = 15f;

    [Tooltip("Geschwindigkeit bei der max FOV erreicht wird (km/h)")]
    public float maxSpeedForFOV = 100f;

    [Tooltip("Wie smooth das FOV wechselt")]
    [Range(1f, 10f)]
    public float fovSmoothSpeed = 3f;

    // Private
    private Rigidbody carRigidbody;
    private Vector3 currentVelocity;
    private float currentRotationVelocity;
    private float currentFOVVelocity;
    private float smoothedYaw;

    public override void OnNetworkSpawn()
    {
        // Fallback falls Target nicht gesetzt
        if (target == null)
            target = this.transform;

        carRigidbody = target.GetComponent<Rigidbody>();
        smoothedYaw = target.eulerAngles.y;

        if (!IsOwner)
        {
            // Fremder Spieler → Kamera deaktivieren, Script stoppen
            if (playerCamera != null)
                playerCamera.gameObject.SetActive(false);

            enabled = false;
            return;
        }

        // Eigener Spieler → Kamera aktivieren und initialisieren
        if (playerCamera != null)
        {
            playerCamera.gameObject.SetActive(true);
            playerCamera.fieldOfView = baseFOV;
            playerCamera.transform.position = GetDesiredPosition();
            playerCamera.transform.rotation = Quaternion.Euler(pitchAngle, smoothedYaw, 0f);
        }
        else
        {
            Debug.LogWarning("[CameraFollow] Keine Kamera zugewiesen! Bitte im Inspector setzen.");
        }
    }

    void LateUpdate()
    {
        if (!IsOwner || target == null || playerCamera == null) return;

        UpdatePosition();
        UpdateRotation();

        if (useDynamicFOV)
            UpdateFOV();
    }

    /// <summary>
    /// Bewegt die Kamera smooth zur gewünschten Position hinter dem Auto.
    /// </summary>
    void UpdatePosition()
    {
        Vector3 desired = GetDesiredPosition();

        playerCamera.transform.position = Vector3.SmoothDamp(
            playerCamera.transform.position,
            desired,
            ref currentVelocity,
            1f / positionSmoothSpeed
        );
    }

    /// <summary>
    /// Rotiert die Kamera smooth in Fahrtrichtung mit leichter Neigung nach unten.
    /// </summary>
    void UpdateRotation()
    {
        smoothedYaw = Mathf.SmoothDampAngle(
            smoothedYaw,
            target.eulerAngles.y,
            ref currentRotationVelocity,
            1f / rotationSmoothSpeed
        );

        playerCamera.transform.rotation = Quaternion.Euler(pitchAngle, smoothedYaw, 0f);
    }

    /// <summary>
    /// Passt das FOV basierend auf der Fahrgeschwindigkeit an.
    /// </summary>
    void UpdateFOV()
    {
        float speed = 0f;

        if (carRigidbody != null)
            speed = carRigidbody.linearVelocity.magnitude * 3.6f; // m/s → km/h

        float targetFOV = baseFOV + Mathf.Clamp01(speed / maxSpeedForFOV) * maxExtraFOV;

        playerCamera.fieldOfView = Mathf.SmoothDamp(
            playerCamera.fieldOfView,
            targetFOV,
            ref currentFOVVelocity,
            1f / fovSmoothSpeed
        );
    }

    /// <summary>
    /// Berechnet die gewünschte Kameraposition hinter dem Auto.
    /// </summary>
    Vector3 GetDesiredPosition()
    {
        Quaternion yawRotation = Quaternion.Euler(0f, smoothedYaw, 0f);
        return target.position + yawRotation * offset;
    }

    void OnDrawGizmosSelected()
    {
        if (target == null) return;

        Gizmos.color = Color.cyan;
        Vector3 desiredPos = target.position + target.rotation * offset;
        Gizmos.DrawSphere(desiredPos, 0.3f);
        Gizmos.DrawLine(target.position, desiredPos);
    }
}