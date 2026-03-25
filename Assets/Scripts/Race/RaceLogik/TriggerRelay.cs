using UnityEngine;

public class TriggerRelay : MonoBehaviour
{
    private PlayerLapController lapController;

    void Start()
    {
        lapController = GetComponentInParent<PlayerLapController>();

        if (lapController == null)
            Debug.LogWarning("[TriggerRelay] Kein PlayerLapController im Parent gefunden!");
        else
            Debug.Log("[TriggerRelay] PlayerLapController gefunden.");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TriggerRelay] Trigger mit: {other.gameObject.name}");

        if (lapController != null)
            lapController.HandleTriggerEnter(other);
    }
}