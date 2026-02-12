using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3, -6);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        // Offset relativ zur Auto-Rotation
        Vector3 desiredPosition = target.TransformPoint(offset);

        // Weiches Folgen
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Kamera schaut in Fahrtrichtung
        transform.LookAt(target.position + target.forward * 5f);
    }
}