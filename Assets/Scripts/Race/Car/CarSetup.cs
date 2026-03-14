using UnityEngine;

public class CarSetup : MonoBehaviour
{
    public WheelCollider FL, FR, RL, RR;

    void Awake()
    {
        // Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.05f;
        rb.centerOfMass = new Vector3(0, -0.4f, 0);

        // Alle 4 Wheel Collider automatisch konfigurieren
        foreach (WheelCollider w in new WheelCollider[] { FL, FR, RL, RR })
        {
            w.mass = 20f;
            w.radius = 0.35f;
            w.suspensionDistance = 0.1f;
            w.forceAppPointDistance = 0f;

            JointSpring spring = w.suspensionSpring;
            spring.spring = 25000f;
            spring.damper = 3000f;
            spring.targetPosition = 0.5f;
            w.suspensionSpring = spring;

            WheelFrictionCurve fwd = w.forwardFriction;
            fwd.stiffness = 1.5f;
            w.forwardFriction = fwd;

            WheelFrictionCurve side = w.sidewaysFriction;
            side.stiffness = 1.5f;
            w.sidewaysFriction = side;
        }
    }
}