using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class AdvancedCarController : NetworkBehaviour
{
    [Header("Wheel Colliders (order: FL, FR, RL, RR)")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Models (for visuals)")]
    public Transform flMesh, frMesh, rlMesh, rrMesh;

    [Header("Drive / Brake")]
    public float maxSpeedKmh      = 160f;
    public float maxMotorTorque   = 2500f;
    public float brakeTorque      = 6000f;
    public float handbrakeTorque  = 8000f;

    [Header("Steering")]
    public float maxSteerAngleLowSpeed  = 32f;
    public float maxSteerAngleHighSpeed = 10f;
    public float steerSmoothTime        = 0.08f;

    [Tooltip("Wie schnell der Lenkeingang von 0 auf 1 hochrampt.")]
    public float steerInputRampSpeed = 3f;

    [Tooltip("Wie schnell der Lenkeingang auf 0 zurückgeht.")]
    public float steerInputDecaySpeed = 5f;

    [Header("Traction / Stability")]
    [Range(0f, 1f)] public float tractionControl = 0.9f;
    public float slipLimit  = 2.5f;
    public float downforce  = 120f;
    public float antiRoll   = 5000f;

    [Header("Feel / Responsiveness")]
    public float accelResponsiveness  = 6f;
    public float steerHelperStrength  = 0.6f;

    [Header("Car Color Material Indices")]
    [Tooltip("Material-Index für Farbe 1 (Hauptfarbe)")]
    public int colorMaterialIndex1 = 0;
    [Tooltip("Material-Index für Farbe 2 (Akzentfarbe)")]
    public int colorMaterialIndex2 = 2;
    [Tooltip("Mirror-Index für Farbe 1 (-1 = kein Mirror)")]
    public int colorMirrorIndex1 = -1;

    [Header("Color Debug")]
    [Tooltip("Loggt alle gefundenen Renderer und Materialien beim Färben")]
    public bool debugLogMaterials = true;

    [Tooltip("DEBUG: Färbt ALLE nicht-Wheel-Materialien mit Farbe 1 (Sanity Check)")]
    public bool forceColorAllMaterials = false;

    // ── Internals ─────────────────────────────────────────────────────────────
    private Rigidbody rb;
    private Keyboard keyboard;

    private float steerVelocity      = 0f;
    private float currentSteerAngle  = 0f;
    private float currentMotorTorque = 0f;
    private float smoothedSteerInput = 0f;

    private bool inputEnabled = false;

    private WheelFrictionCurve rearLeftOriginalFriction;
    private WheelFrictionCurve rearRightOriginalFriction;

    // ─────────────────────────────────────────────────────────────
    // UNIVERSAL CAR COLOR SYSTEM (Shader-unabhängig)
    // ─────────────────────────────────────────────────────────────

    Color savedColor1 = Color.white;
    Color savedColor2 = Color.white;
    bool colorsApplied = false;

    static readonly int[] colorPropertyIds = new int[]
    {
        Shader.PropertyToID("_BaseColor"),
        Shader.PropertyToID("_Color"),
        Shader.PropertyToID("_Tint"),
        Shader.PropertyToID("_TintColor"),
        Shader.PropertyToID("_AlbedoColor")
    };

    // ─────────────────────────────────────────────────────────────────────────

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += new Vector3(0, -0.45f, 0);

        rearLeftOriginalFriction  = rearLeft.sidewaysFriction;
        rearRightOriginalFriction = rearRight.sidewaysFriction;

        if (!IsOwner)
        {
            rb.isKinematic = true;
            return;
        }

        keyboard     = Keyboard.current;
        inputEnabled = true;
        StartCoroutine(ApplyColorsDelayed());
    }

    IEnumerator ApplyColorsDelayed()
    {
        yield return new WaitForSeconds(0.2f);

        if (colorsApplied)
        {
            ApplyColors();
            Debug.Log("[CarColor] Reapplied after spawn");
        }
    }

    // ─────────────────────────────────────────────────────────────
    // Color API
    // ─────────────────────────────────────────────────────────────

    public void SetCarColors(Color color1, Color color2)
    {
        savedColor1 = color1;
        savedColor2 = color2;
        colorsApplied = true;

        if (debugLogMaterials)
            Debug.Log($"[CarColor] SetCarColors auf '{gameObject.name}' → c1={color1} c2={color2}");

        ApplyColors();
    }

    void ApplyColors()
    {
        var renderers = GetComponentsInChildren<MeshRenderer>();

        if (debugLogMaterials)
            Debug.Log($"[CarColor] '{gameObject.name}' — {renderers.Length} Renderer gefunden");

        int rendererIdx = 0;
        foreach (var r in renderers)
        {
            if (r == null) continue;

            if (IsWheelRenderer(r))
            {
                if (debugLogMaterials)
                    Debug.Log($"   [WHEEL skip] {r.gameObject.name}");
                continue;
            }

            Material[] mats = r.materials;

            if (debugLogMaterials)
            {
                string matList = "";
                for (int i = 0; i < mats.Length; i++)
                    matList += $"\n     [{i}] {mats[i].name}  (Shader: {mats[i].shader.name})";
                Debug.Log($"   [BODY] Renderer #{rendererIdx} '{r.gameObject.name}' — {mats.Length} Materialien:{matList}");
            }

            if (forceColorAllMaterials)
            {
                for (int i = 0; i < mats.Length; i++)
                    ApplyColorToMaterial(mats, i, savedColor1);
            }
            else
            {
                ApplyColorToMaterial(mats, colorMaterialIndex1, savedColor1);
                ApplyColorToMaterial(mats, colorMaterialIndex2, savedColor2);

                if (colorMirrorIndex1 >= 0)
                    ApplyColorToMaterial(mats, colorMirrorIndex1, savedColor1);
            }

            r.materials = mats;
            rendererIdx++;
        }
    }

    void ApplyColorToMaterial(Material[] mats, int index, Color color)
    {
        if (index < 0 || index >= mats.Length)
        {
            if (debugLogMaterials)
                Debug.LogWarning($"   [INDEX OUT OF RANGE] index={index}, mats.Length={mats.Length}");
            return;
        }

        Material mat = mats[index];
        bool applied = false;

        foreach (int prop in colorPropertyIds)
        {
            if (mat.HasProperty(prop))
            {
                mat.SetColor(prop, color);
                applied = true;
            }
        }

        if (!applied)
        {
            if (debugLogMaterials)
                Debug.LogWarning($"   [NO COLOR PROP] '{mat.name}' Shader '{mat.shader.name}' hat keine bekannte Color-Property — Fallback auf mat.color");
            try { mat.color = color; } catch { }
        }
    }

    bool IsWheelRenderer(MeshRenderer r)
    {
        Transform t = r.transform;
        while (t != null)
        {
            if (t.name.ToLower().Contains("wheel")) return true;
            t = t.parent;
        }
        return false;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Driving
    // ─────────────────────────────────────────────────────────────────────────

    void FixedUpdate()
    {
        Vector3 euler = rb.rotation.eulerAngles;
        rb.rotation = Quaternion.Euler(euler.x, euler.y, 0f);

        if (!IsOwner) return;

        UpdateWheelMeshes();

        if (!inputEnabled) return;

        keyboard = Keyboard.current;
        if (keyboard == null) return;

        float rawSteer = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  rawSteer = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) rawSteer =  1f;

        float v = 0f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)   v =  1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) v = -1f;

        bool braking   = keyboard.spaceKey.isPressed;
        bool handbrake = keyboard.leftShiftKey.isPressed;

        smoothedSteerInput = ApplySteerInputRamp(smoothedSteerInput, rawSteer);

        ApplySteering(smoothedSteerInput);
        ApplyMotorAndTraction(v);
        ApplyBrakes(braking, handbrake);
        SteerHelper();
        ApplyDownforce();
        AntiRollBar(frontLeft,  frontRight);
        AntiRollBar(rearLeft,   rearRight);
    }

    float ApplySteerInputRamp(float current, float target)
    {
        if (Mathf.Abs(target) > 0.01f)
            return Mathf.MoveTowards(current, target, steerInputRampSpeed * Time.fixedDeltaTime);
        else
            return Mathf.MoveTowards(current, 0f, steerInputDecaySpeed * Time.fixedDeltaTime);
    }

    void ApplySteering(float steerInput)
    {
        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        float t        = Mathf.Clamp01(speedKmh / maxSpeedKmh);
        float maxSteer = Mathf.Lerp(maxSteerAngleLowSpeed, maxSteerAngleHighSpeed, t);
        float target   = maxSteer * steerInput;

        currentSteerAngle = Mathf.SmoothDampAngle(
            currentSteerAngle, target, ref steerVelocity, steerSmoothTime);

        frontLeft.steerAngle  = currentSteerAngle;
        frontRight.steerAngle = currentSteerAngle;
    }

    void ApplyMotorAndTraction(float verticalInput)
    {
        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        float speedMs  = rb.linearVelocity.magnitude;

        float desiredTorque = verticalInput * maxMotorTorque;

        if (speedKmh >= maxSpeedKmh && desiredTorque > 0f)
            desiredTorque = 0f;

        float reductionFactor = 1f;
        float rlSpeed = WheelLinearSpeed(rearLeft);
        float rrSpeed = WheelLinearSpeed(rearRight);

        if (rlSpeed > speedMs + slipLimit || rrSpeed > speedMs + slipLimit)
        {
            float over = Mathf.Max(
                rlSpeed - (speedMs + slipLimit),
                rrSpeed - (speedMs + slipLimit));
            reductionFactor = Mathf.Clamp01(1f - (over * 0.15f) * (1f - tractionControl));
        }

        float targetTorque = desiredTorque * reductionFactor;
        currentMotorTorque = Mathf.Lerp(
            currentMotorTorque, targetTorque, Time.fixedDeltaTime * accelResponsiveness);

        frontLeft.motorTorque  = currentMotorTorque * 0.5f;
        frontRight.motorTorque = currentMotorTorque * 0.5f;
        rearLeft.motorTorque   = currentMotorTorque * 0.5f;
        rearRight.motorTorque  = currentMotorTorque * 0.5f;
    }

    float WheelLinearSpeed(WheelCollider wheel)
    {
        return (wheel.rpm / 60f) * Mathf.PI * 2f * wheel.radius;
    }

    void ApplyBrakes(bool braking, bool handbrake)
    {
        float appliedBrake = braking ? brakeTorque : 0f;

        frontLeft.brakeTorque  = appliedBrake;
        frontRight.brakeTorque = appliedBrake;

        if (handbrake)
        {
            rearLeft.brakeTorque  = handbrakeTorque;
            rearRight.brakeTorque = handbrakeTorque;

            WheelFrictionCurve rl = rearLeftOriginalFriction;
            WheelFrictionCurve rr = rearRightOriginalFriction;
            rl.stiffness *= 0.4f;
            rr.stiffness *= 0.4f;
            rearLeft.sidewaysFriction  = rl;
            rearRight.sidewaysFriction = rr;
        }
        else
        {
            rearLeft.brakeTorque  = appliedBrake * 0.85f;
            rearRight.brakeTorque = appliedBrake * 0.85f;

            rearLeft.sidewaysFriction  = rearLeftOriginalFriction;
            rearRight.sidewaysFriction = rearRightOriginalFriction;
        }
    }

    void SteerHelper()
    {
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        float forwardVel = localVelocity.z;

        if (forwardVel > 1.0f)
        {
            float desiredYaw = currentSteerAngle * steerHelperStrength * Time.fixedDeltaTime;
            Quaternion rot   = Quaternion.Euler(0f, desiredYaw, 0f);
            rb.MoveRotation(rb.rotation * rot);
        }
    }

    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);
    }

    void AntiRollBar(WheelCollider left, WheelCollider right)
    {
        WheelHit hit;
        float travelL = 1f, travelR = 1f;

        bool groundedL = left.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-left.transform.InverseTransformPoint(hit.point).y
                       - left.suspensionDistance) / left.suspensionDistance;

        bool groundedR = right.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-right.transform.InverseTransformPoint(hit.point).y
                       - right.suspensionDistance) / right.suspensionDistance;

        float antiRollForce = (travelL - travelR) * antiRoll;
        if (groundedL) rb.AddForceAtPosition(left.transform.up  * -antiRollForce, left.transform.position);
        if (groundedR) rb.AddForceAtPosition(right.transform.up *  antiRollForce, right.transform.position);
    }

    void UpdateWheelMeshes()
    {
        UpdateWheel(frontLeft,  flMesh);
        UpdateWheel(frontRight, frMesh);
        UpdateWheel(rearLeft,   rlMesh);
        UpdateWheel(rearRight,  rrMesh);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}