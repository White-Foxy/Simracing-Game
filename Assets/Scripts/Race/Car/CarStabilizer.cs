using UnityEngine;

/// <summary>
/// Verhindert seitliches Kippen (Roll) des Autos, erlaubt aber Pitch (Nicken) und Yaw (Lenken).
/// Dieses Script separat auf das Car-Root-GameObject legen.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CarRollStabilizer : MonoBehaviour
{
    [Header("Stabilisierung")]
    [Tooltip("Wie stark die Gegenkraft ist. 50–200 typisch für Autos.")]
    public float rollStabilizationForce = 100f;

    [Tooltip("Dämpfung der Rollbewegung (verhindert Oszillieren).")]
    public float rollDamping = 10f;

    [Tooltip("Ab diesem Winkel (Grad) greift die volle Stabilisierung.")]
    public float maxAllowedRollAngle = 5f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // Aktuellen Roll-Winkel berechnen (Rotation um die Vorwärts-Achse des Autos)
        float rollAngle = Vector3.SignedAngle(Vector3.up, transform.up, transform.forward);

        // Kleinen Toleranzbereich zulassen (fühlt sich natürlicher an)
        float correctionAngle = rollAngle;
        if (Mathf.Abs(rollAngle) <= maxAllowedRollAngle)
            correctionAngle = 0f;

        // Gegendrehmoment auf der Roll-Achse anwenden
        float correctionTorque = -correctionAngle * rollStabilizationForce;

        // Dämpfung: aktuelle Rollgeschwindigkeit gegenarbeiten
        float rollVelocity = Vector3.Dot(rb.angularVelocity, transform.forward);
        correctionTorque -= rollVelocity * rollDamping;

        rb.AddTorque(transform.forward * correctionTorque);
    }
}