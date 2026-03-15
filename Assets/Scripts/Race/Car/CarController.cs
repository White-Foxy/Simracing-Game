using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AdvancedCarController : MonoBehaviour
{
    [Header("Wheel Colliders (order: FL, FR, RL, RR)")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Models (for visuals)")]
    public Transform flMesh, frMesh, rlMesh, rrMesh;

    [Header("Drive / Brake")]
    public float maxSpeedKmh = 160f;            // km/h
    public float maxMotorTorque = 2500f;        // base torque
    public float brakeTorque = 6000f;
    public float handbrakeTorque = 8000f;

    [Header("Steering")]
    public float maxSteerAngleLowSpeed = 32f;   // at low speed
    public float maxSteerAngleHighSpeed = 10f;  // at high speed
    public float steerSmoothTime = 0.08f;       // lower = snappier

    [Header("Traction / Stability")]
    [Range(0f, 1f)] public float tractionControl = 0.9f; // 1 = no slip reduction, lower = stronger traction control
    public float slipLimit = 2.5f;              // m/s difference between wheel and vehicle before TC kicks in
    public float downforce = 120f;
    public float antiRoll = 5000f;

    [Header("Feel / Responsiveness")]
    public float accelResponsiveness = 6f;      // how quickly torque approaches target
    public float steerHelperStrength = 0.6f;    // small yaw correction to stabilize direction (0-1)

    // internals
    private Rigidbody rb;
    private float steerVelocity;                // for SmoothDampAngle
    private float currentSteerAngle = 0f;
    private float currentMotorTorque = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // etwas tieferen Schwerpunkt hilft Stabilität
        rb.centerOfMass += new Vector3(0, -0.45f, 0);
    }

    void FixedUpdate()
    {
        // Input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool braking = Input.GetKey(KeyCode.Space);
        bool handbrake = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        ApplySteering(h);
        ApplyMotorAndTraction(v);
        ApplyBrakes(braking, handbrake);
        SteerHelper();
        ApplyDownforce();
        AntiRollBar(frontLeft, frontRight);
        AntiRollBar(rearLeft, rearRight);
        UpdateWheelMeshes();
    }

    // -------- Steering (speed dependent + smoothing) --------
    void ApplySteering(float horizontalInput)
    {
        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        float t = Mathf.Clamp01(speedKmh / maxSpeedKmh);
        // Interpoliere maximalen Lenkwinkel abhängig von Geschwindigkeit
        float maxSteer = Mathf.Lerp(maxSteerAngleLowSpeed, maxSteerAngleHighSpeed, t);
        float targetSteer = maxSteer * horizontalInput;

        // Glätten der Lenkbewegung
        currentSteerAngle = Mathf.SmoothDampAngle(currentSteerAngle, targetSteer, ref steerVelocity, steerSmoothTime);
        frontLeft.steerAngle = currentSteerAngle;
        frontRight.steerAngle = currentSteerAngle;
    }

    // -------- Motor + Traction Control (smooth) --------
    void ApplyMotorAndTraction(float verticalInput)
    {
        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        float speedMs = rb.linearVelocity.magnitude;

        // gewünschtes Drehmoment (vor Traction-Control)
        float desiredTorque = verticalInput * maxMotorTorque;

        // wenn über maxSpeed -> keinen Motor mehr geben (sanft abbremsen via Drag / keine zusätzliche torque)
        if (speedKmh >= maxSpeedKmh && desiredTorque > 0f)
            desiredTorque = 0f;

        // einfache Traktionskontrolle: vergleiche reifen-Geschwindigkeit gegen Fahrzeuggeschwindigkeit
        // nutze rear wheels als angetriebene Räder
        float reductionFactor = 1f;
        float rlWheelSpeed = WheelLinearSpeed(rearLeft);
        float rrWheelSpeed = WheelLinearSpeed(rearRight);

        // wenn Rad viel schneller als Fahrzeug -> reduzieren
        if (rlWheelSpeed > speedMs + slipLimit || rrWheelSpeed > speedMs + slipLimit)
        {
            // reduziere Torque proportional zur Überschreitung und TractionControl-Parameter
            float over = Mathf.Max(rlWheelSpeed - (speedMs + slipLimit), rrWheelSpeed - (speedMs + slipLimit));
            reductionFactor = Mathf.Clamp01(1f - (over * 0.15f) * (1f - tractionControl));
        }

        // zähm das Drehmoment sanft (Responsiveness)
        float targetTorque = desiredTorque * reductionFactor;
        currentMotorTorque = Mathf.Lerp(currentMotorTorque, targetTorque, Time.fixedDeltaTime * accelResponsiveness);

        // auf die angetriebenen Räder anwenden (Hier Rear-Wheel Drive)
        frontLeft.motorTorque = currentMotorTorque * 0.5f;
        frontRight.motorTorque = currentMotorTorque * 0.5f;

        rearLeft.motorTorque = currentMotorTorque * 0.5f;
        rearRight.motorTorque = currentMotorTorque * 0.5f;
    }

    // Hilfsfunktion: lineare Geschwindigkeit eines Rades in m/s
    float WheelLinearSpeed(WheelCollider wheel)
    {
        // wheel.rpm -> rotations per minute
        // linearSpeed (m/s) = rpm/60 * 2π * radius
        return (wheel.rpm / 60f) * Mathf.PI * 2f * wheel.radius;
    }

    // -------- Brakes & Handbrake (inkl. Driftverhalten) --------
    void ApplyBrakes(bool braking, bool handbrake)
    {
        float appliedBrake = braking ? brakeTorque : 0f;

        // Normale Bremsen an allen Rädern
        frontLeft.brakeTorque = appliedBrake;
        frontRight.brakeTorque = appliedBrake;

        // Handbremse nur auf Hinterräder + verringere seitliche Haftung um Drift zu ermöglichen
        if (handbrake)
        {
            rearLeft.brakeTorque = handbrakeTorque;
            rearRight.brakeTorque = handbrakeTorque;

            // temporär verringere Seitentraktion der Hinterräder
            WheelFrictionCurve rlSide = rearLeft.sidewaysFriction;
            WheelFrictionCurve rrSide = rearRight.sidewaysFriction;
            rlSide.stiffness = Mathf.Lerp(rlSide.stiffness, rlSide.stiffness * 0.45f, 0.6f);
            rrSide.stiffness = Mathf.Lerp(rrSide.stiffness, rrSide.stiffness * 0.45f, 0.6f);
            rearLeft.sidewaysFriction = rlSide;
            rearRight.sidewaysFriction = rrSide;
        }
        else
        {
            // normale Bremsverteilung für Hinterräder
            rearLeft.brakeTorque = appliedBrake * 0.85f;
            rearRight.brakeTorque = appliedBrake * 0.85f;
            // (Keine dauerhafte Änderung an friction hier — Handbremse setzt temporary)
        }
    }

    // -------- SteerHelper: kleine Stabilisierung der Fahrtrichtung --------
    void SteerHelper()
    {
        // verhindert scharfes Ausbrechen: gleicht Rigidbody-Yaw ein wenig an Rad-Richtung an
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        float forwardVel = localVelocity.z;

        if (forwardVel > 1.0f)
        {
            // berechne gewünschte Drehung basierend auf Lenkwinkel
            float desiredYaw = currentSteerAngle * steerHelperStrength * Time.fixedDeltaTime;
            Quaternion rot = Quaternion.Euler(0f, desiredYaw, 0f);
            rb.MoveRotation(rb.rotation * rot);
        }
    }

    // -------- Downforce und AntiRoll --------
    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);
    }

    void AntiRollBar(WheelCollider left, WheelCollider right)
    {
        WheelHit hit;
        float travelL = 1f, travelR = 1f;
        bool groundedL = left.GetGroundHit(out hit);
        if (groundedL) travelL = (-left.transform.InverseTransformPoint(hit.point).y - left.suspensionDistance) / left.suspensionDistance;
        bool groundedR = right.GetGroundHit(out hit);
        if (groundedR) travelR = (-right.transform.InverseTransformPoint(hit.point).y - right.suspensionDistance) / right.suspensionDistance;

        float antiRollForce = (travelL - travelR) * antiRoll;
        if (groundedL) rb.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
        if (groundedR) rb.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
    }

    // -------- Wheel visuals --------
    void UpdateWheelMeshes()
    {
        UpdateWheel(frontLeft, flMesh);
        UpdateWheel(frontRight, frMesh);
        UpdateWheel(rearLeft, rlMesh);
        UpdateWheel(rearRight, rrMesh);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}