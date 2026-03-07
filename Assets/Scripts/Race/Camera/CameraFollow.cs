using UnityEngine;

/// <summary>
/// Smooth camera follow script for a car racing game.
/// Attach this script to the Camera GameObject.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The car transform to follow")]
    public Transform target;

    [Header("Position Settings")]
    [Tooltip("Offset behind and above the car")]
    public Vector3 offset = new Vector3(0f, 4f, -8f);

    [Tooltip("How smoothly the camera follows position (lower = smoother)")]
    [Range(1f, 20f)]
    public float positionSmoothSpeed = 6f;

    [Header("Rotation Settings")]
    [Tooltip("How smoothly the camera rotates to match car direction")]
    [Range(1f, 20f)]
    public float rotationSmoothSpeed = 5f;

    [Tooltip("Extra downward tilt angle in degrees")]
    [Range(0f, 30f)]
    public float pitchAngle = 8f;

    [Header("Speed-based FOV")]
    [Tooltip("Enable dynamic FOV based on car speed")]
    public bool useDynamicFOV = true;

    [Tooltip("FOV at rest")]
    public float baseFOV = 65f;

    [Tooltip("Max additional FOV at high speed")]
    public float maxExtraFOV = 15f;

    [Tooltip("Speed at which max extra FOV is reached")]
    public float maxSpeedForFOV = 100f;

    [Tooltip("How smoothly FOV transitions")]
    [Range(1f, 10f)]
    public float fovSmoothSpeed = 3f;

    // Private references
    private Camera cam;
    private Rigidbody carRigidbody;
    private Vector3 currentVelocity;
    private float currentRotationVelocity;
    private float currentFOVVelocity;

    // Smoothed yaw rotation
    private float smoothedYaw;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            Debug.LogWarning("[CameraFollow] No target assigned! Please assign the car Transform.");
            return;
        }

        // Try to get Rigidbody for speed-based FOV
        carRigidbody = target.GetComponent<Rigidbody>();

        // Initialize camera position instantly (no lerp on start)
        Vector3 desiredPosition = GetDesiredPosition();
        transform.position = desiredPosition;
        smoothedYaw = target.eulerAngles.y;

        if (cam != null)
            cam.fieldOfView = baseFOV;
    }

    void LateUpdate()
    {
        if (target == null) return;

        UpdatePosition();
        UpdateRotation();

        if (useDynamicFOV && cam != null)
            UpdateFOV();
    }

    /// <summary>
    /// Smoothly moves camera to the desired position behind/above the car.
    /// </summary>
    void UpdatePosition()
    {
        Vector3 desiredPosition = GetDesiredPosition();

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            1f / positionSmoothSpeed
        );
    }

    /// <summary>
    /// Smoothly rotates the camera to look at the car with a slight downward tilt.
    /// </summary>
    void UpdateRotation()
    {
        // Smooth the yaw so the camera doesn't snap when car turns quickly
        smoothedYaw = Mathf.SmoothDampAngle(
            smoothedYaw,
            target.eulerAngles.y,
            ref currentRotationVelocity,
            1f / rotationSmoothSpeed
        );

        // Build look rotation toward the car + pitch offset
        Quaternion targetRotation = Quaternion.Euler(pitchAngle, smoothedYaw, 0f);
        transform.rotation = targetRotation;
    }

    /// <summary>
    /// Adjusts FOV based on car speed for a sense of velocity.
    /// </summary>
    void UpdateFOV()
    {
        float speed = 0f;

        if (carRigidbody != null)
            speed = carRigidbody.linearVelocity.magnitude * 3.6f; // convert m/s to km/h

        float speedFraction = Mathf.Clamp01(speed / maxSpeedForFOV);
        float targetFOV = baseFOV + speedFraction * maxExtraFOV;

        cam.fieldOfView = Mathf.SmoothDamp(
            cam.fieldOfView,
            targetFOV,
            ref currentFOVVelocity,
            1f / fovSmoothSpeed
        );
    }

    /// <summary>
    /// Calculates the desired world-space camera position using the car's rotation.
    /// </summary>
    Vector3 GetDesiredPosition()
    {
        // Rotate the offset by the smoothed yaw so camera stays behind the car
        Quaternion yawRotation = Quaternion.Euler(0f, smoothedYaw, 0f);
        Vector3 rotatedOffset = yawRotation * offset;
        return target.position + rotatedOffset;
    }

    // Draw gizmo in editor so you can visualize the camera offset
    void OnDrawGizmosSelected()
    {
        if (target == null) return;

        Gizmos.color = Color.cyan;
        Vector3 desiredPos = target.position + target.rotation * offset;
        Gizmos.DrawSphere(desiredPos, 0.3f);
        Gizmos.DrawLine(target.position, desiredPos);
    }
}