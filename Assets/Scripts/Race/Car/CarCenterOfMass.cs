using UnityEngine;

public class CarCenterOfMass : MonoBehaviour
{
    public Vector3 centerOfMassOffset; // Schwerpunkt relativ zum Objekt

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;
    }
}
