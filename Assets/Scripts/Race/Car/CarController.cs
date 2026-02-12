using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{

    // Einstellbare Parameter
    [Header("Geschwindigkeit")]
    public float maxSpeed = 18f;
    public float acceleration = 8f;      
    public float deceleration = 12f;

    [Header("Lenken")]
    public float turnSpeed = 90f;
    public float minSteerSpeed = 2f;     

    [Header("Grip")]
    public float grip = 8f;

    Rigidbody rb;
    float accelInput;
    float steerInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        accelInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

    
        // VORWÄRTSGESCHWINDIGKEIT
        float currentSpeed = Vector3.Dot(velocity, transform.forward);
        float targetSpeed = accelInput * maxSpeed;

        float accelRate = Mathf.Abs(targetSpeed) > Mathf.Abs(currentSpeed)
            ? acceleration
            : deceleration;

        float newSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            accelRate * Time.fixedDeltaTime
        );

        Vector3 forwardVelocity = transform.forward * newSpeed;

        
        // SEITLICHEN DRIFT REDUZIEREN
        Vector3 lateralVelocity = Vector3.Project(velocity, transform.right);
        Vector3 correctedVelocity = forwardVelocity + lateralVelocity * (1f - grip * Time.fixedDeltaTime);

        rb.linearVelocity = correctedVelocity;

       
        // LENKEN (auch im Stand)
        float steerFactor = Mathf.Max(
            Mathf.Abs(newSpeed),
            minSteerSpeed
        ) / maxSpeed;

        float turn = steerInput * turnSpeed * steerFactor * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }
}
