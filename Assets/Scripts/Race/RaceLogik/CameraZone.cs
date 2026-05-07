using UnityEngine;

/// <summary>
/// Platziere dieses Script auf einem GameObject mit BoxCollider (Trigger) auf der Map.
/// Wenn das Auto reinfährt, wechselt die Kamera zum angegebenen Offset.
/// </summary>
public class CameraZone : MonoBehaviour
{
    [Tooltip("Kamera-Offset innerhalb dieser Zone (z.B. höher und weiter hinten)")]
    public Vector3 offsetOverride = new Vector3(0f, 9f, -11f);

    [Tooltip("Wie smooth die Kamera in den neuen Offset übergeht")]
    [Range(1f, 10f)]
    public float transitionSpeed = 3f;

    private void OnTriggerEnter(Collider other)
    {
        CameraFollow cam = other.transform.root.GetComponentInChildren<CameraFollow>();
        if (cam != null)
            cam.SetOffsetOverride(offsetOverride, transitionSpeed);
    }

    private void OnTriggerExit(Collider other)
    {
        CameraFollow cam = other.transform.root.GetComponentInChildren<CameraFollow>();
        if (cam != null)
            cam.ResetOffset(transitionSpeed);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.3f);
        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}