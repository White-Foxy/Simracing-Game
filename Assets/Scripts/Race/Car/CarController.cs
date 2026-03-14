using UnityEngine;
using Mirror;

[RequireComponent(typeof(Rigidbody))]
public class CarController : NetworkBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider FL;
    public WheelCollider FR;
    public WheelCollider RL;
    public WheelCollider RR;

    [Header("Wheel Meshes")]
    public Transform FL_mesh;
    public Transform FR_mesh;
    public Transform RL_mesh;
    public Transform RR_mesh;

    [Header("Motor")]
    public float motorForce = 2000f;
    public float brakeForce = 3000f;

    [Header("Steering")]
    public float maxSteerAngle = 30f;

    Rigidbody rb;

    float throttle;
    float steer;
    float brake;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    void Update()
    {
        //if (!isLocalPlayer) return;

        throttle = Input.GetAxis("Vertical");
        steer = Input.GetAxis("Horizontal");
        brake = Input.GetKey(KeyCode.Space) ? 1f : 0f;
    }

    void FixedUpdate()
    {
        

        //Rotation einfrieren
        rb.rotation = Quaternion.Euler(0, rb.rotation.eulerAngles.y, 0);

        //if (!isLocalPlayer) return;

        // Motor (Hinterräder)
        RL.motorTorque = throttle * motorForce;
        RR.motorTorque = throttle * motorForce;

        // Bremsen
        float brakeTorque = brake * brakeForce;

        FL.brakeTorque = brakeTorque;
        FR.brakeTorque = brakeTorque;
        RL.brakeTorque = brakeTorque;
        RR.brakeTorque = brakeTorque;

        // Lenken (Vorderräder)
        float steerAngle = steer * maxSteerAngle;

        FL.steerAngle = steerAngle;
        FR.steerAngle = steerAngle;

        // Rad-Mesh Position aktualisieren
        UpdateWheel(FL, FL_mesh);
        UpdateWheel(FR, FR_mesh);
        UpdateWheel(RL, RL_mesh);
        UpdateWheel(RR, RR_mesh);
    
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        Vector3 pos;
        Quaternion rot;

        col.GetWorldPose(out pos, out rot);

        mesh.position = pos;
        mesh.rotation = rot;
    }
}