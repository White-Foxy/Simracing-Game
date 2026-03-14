using UnityEngine;

public class CarWheelFix : MonoBehaviour
{
    public WheelCollider FL, FR, RL, RR;

    void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.mass = 1500f;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.05f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.centerOfMass = new Vector3(0, -0.9f, 0);

        SetupWheel(FL);
        SetupWheel(FR);
        SetupWheel(RL);
        SetupWheel(RR);
    }

    void SetupWheel(WheelCollider w)
    {
        w.mass = 20f;
        w.radius = 0.35f;
        w.wheelDampingRate = 0.25f;
        w.suspensionDistance = 0.15f;
        w.forceAppPointDistance = 0.01f;
        w.center = new Vector3(0, 0, 0);

        JointSpring spring = new JointSpring();
        spring.spring = 35000f;
        spring.damper = 4500f;
        spring.targetPosition = 0.5f;
        w.suspensionSpring = spring;

        WheelFrictionCurve fwd = new WheelFrictionCurve();
        fwd.extremumSlip = 0.4f;
        fwd.extremumValue = 1f;
        fwd.asymptoteSlip = 0.8f;
        fwd.asymptoteValue = 0.5f;
        fwd.stiffness = 1f;
        w.forwardFriction = fwd;

        WheelFrictionCurve side = new WheelFrictionCurve();
        side.extremumSlip = 0.2f;
        side.extremumValue = 1f;
        side.asymptoteSlip = 0.5f;
        side.asymptoteValue = 0.75f;
        side.stiffness = 1f;
        w.sidewaysFriction = side;
    }
}