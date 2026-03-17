using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Erkennt Driften anhand des Reifenschlupfs und zeichnet Reifenspuren.
/// Anhängen: am gleichen Prefab wie AdvancedCarController.
/// Benötigt: Trail Renderer auf jedem Hinterrad-Mesh (oder separaten Spurpunkten).
/// </summary>
public class DriftTrails : NetworkBehaviour
{
    [Header("Rad-Referenzen")]
    [Tooltip("WheelCollider hinten links")]
    public WheelCollider rearLeft;
    [Tooltip("WheelCollider hinten rechts")]
    public WheelCollider rearRight;

    [Header("Trail Renderer")]
    [Tooltip("TrailRenderer am hinten-links Punkt")]
    public TrailRenderer trailLeft;
    [Tooltip("TrailRenderer am hinten-rechts Punkt")]
    public TrailRenderer trailRight;

    [Header("Drift-Erkennung")]
    [Tooltip("Ab welchem Seitenslip-Winkel (Grad) gilt es als Drift")]
    [Range(5f, 30f)]
    public float driftAngleThreshold = 10f;

    [Tooltip("Ab welchem Seitenreibungs-Slip der TrailRenderer aktiv wird")]
    [Range(0.1f, 1.5f)]
    public float sidewaysSlipThreshold = 0.4f;

    [Tooltip("Minimale Geschwindigkeit damit Spuren entstehen (km/h)")]
    public float minSpeedKmh = 10f;

    [Header("Trail Aussehen")]
    public Color trailColor = new Color(0.1f, 0.1f, 0.1f, 0.85f);
    public float trailWidth = 0.18f;
    [Tooltip("Wie lange die Spur sichtbar bleibt (Sekunden)")]
    public float trailTime = 8f;

    // Öffentlich lesbar für andere Scripts (z.B. Sound, Partikel)
    public bool IsDrifting { get; private set; }
    public float DriftIntensity { get; private set; } // 0..1

    private Rigidbody rb;

    public override void OnNetworkSpawn()
    {
        rb = GetComponentInParent<Rigidbody>();
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        SetupTrail(trailLeft);
        SetupTrail(trailRight);

        // Nicht-Owner: Trails trotzdem sichtbar lassen (andere sehen die Spuren)
        // aber Input-Logik läuft nur beim Owner → kein enabled=false hier
        if (!IsOwner)
            enabled = false; // Nicht-Owner brauchen keine eigene Berechnung,
                             // NetworkTransform sync reicht für die Trail-Position
    }

    void SetupTrail(TrailRenderer trail)
    {
        if (trail == null) return;
        trail.time = trailTime;
        trail.startWidth = trailWidth;
        trail.endWidth = trailWidth * 0.5f;
        trail.startColor = trailColor;
        trail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);
        trail.emitting = false;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void Update()
    {
        if (!IsOwner || rb == null) return;

        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        bool fastEnough = speedKmh > minSpeedKmh;

        // --- Slip-Winkel prüfen ---
        bool angleSlip = CheckSlipAngle();

        // --- Seitenreibungs-Slip der WheelCollider prüfen ---
        float slipL = GetSidewaysSlip(rearLeft);
        float slipR = GetSidewaysSlip(rearRight);
        bool wheelSlip = Mathf.Abs(slipL) > sidewaysSlipThreshold ||
                         Mathf.Abs(slipR) > sidewaysSlipThreshold;

        IsDrifting = fastEnough && (angleSlip || wheelSlip);

        // Intensität: kombiniert aus Slip-Stärke und Winkel
        float maxSlip = Mathf.Max(Mathf.Abs(slipL), Mathf.Abs(slipR));
        DriftIntensity = fastEnough
            ? Mathf.Clamp01(maxSlip / (sidewaysSlipThreshold * 3f))
            : 0f;

        // Trail ein/ausschalten
        SetTrailEmitting(trailLeft,  IsDrifting && IsWheelGrounded(rearLeft));
        SetTrailEmitting(trailRight, IsDrifting && IsWheelGrounded(rearRight));
    }

    /// <summary>
    /// Prüft ob der Winkel zwischen Fahrtrichtung und Autoausrichtung > Schwellwert.
    /// </summary>
    bool CheckSlipAngle()
    {
        if (rb.linearVelocity.magnitude < 0.5f) return false;

        Vector3 localVelocity = rb.transform.InverseTransformDirection(rb.linearVelocity);
        float slipAngle = Mathf.Abs(Mathf.Atan2(localVelocity.x, localVelocity.z) * Mathf.Rad2Deg);
        return slipAngle > driftAngleThreshold;
    }

    float GetSidewaysSlip(WheelCollider wheel)
    {
        if (wheel == null) return 0f;
        WheelHit hit;
        return wheel.GetGroundHit(out hit) ? hit.sidewaysSlip : 0f;
    }

    bool IsWheelGrounded(WheelCollider wheel)
    {
        if (wheel == null) return false;
        WheelHit hit;
        return wheel.GetGroundHit(out hit);
    }

    void SetTrailEmitting(TrailRenderer trail, bool emit)
    {
        if (trail == null) return;
        trail.emitting = emit;
    }
}