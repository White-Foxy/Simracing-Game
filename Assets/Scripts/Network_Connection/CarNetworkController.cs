using UnityEngine;
using Mirror;

public class CarNetworkController : NetworkBehaviour
{
    [Header("Car Settings")]
    public float motorForce = 1500f;
    public float steeringForce = 50f;

    private Rigidbody rb;

    // Für sanfte Korrektur
    private Vector3 serverPosition;
    private Quaternion serverRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Physik NUR auf dem Host
        if (!isServer)
        {
            rb.isKinematic = true;
        }
    }

    // 7. INPUT (nur lokaler Spieler)
    void Update()
    {
        if (!isLocalPlayer) return;

        float throttle = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");

        CmdSendInput(throttle, steering);
    }

    // 8. INPUT AN HOST SENDEN (Command)
    [Command]
    void CmdSendInput(float throttle, float steering)
    {
        ApplyMovement(throttle, steering);
    }

    // 9. BEWEGUNG AUF DEM HOST
    void ApplyMovement(float throttle, float steering)
    {
        if (!isServer) return;

        Vector3 force = transform.forward * throttle * motorForce * Time.fixedDeltaTime;
        rb.AddForce(force);

        float turn = steering * steeringForce * Time.fixedDeltaTime;
        Quaternion rotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * rotation);

        // Server-Zustand merken
        serverPosition = transform.position;
        serverRotation = transform.rotation;
    }

    // 13. SANFTE CLIENT-KORREKTUR
    void FixedUpdate()
    {
        if (isServer) return;       // Host braucht keine Korrektur
        if (!isClient) return;

        // Kleine Abweichungen sanft ausgleichen
        transform.position = Vector3.Lerp(
            transform.position,
            serverPosition,
            0.1f
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            serverRotation,
            0.1f
        );
    }
}
