using UnityEngine;
using Unity.Netcode;

public class PlayerLapController : NetworkBehaviour
{
    [Header("Aktueller Stand (readonly)")]
    [SerializeField] private int currentCheckpoint = 0;
    [SerializeField] private int currentLap = 0;

    private bool lapStarted = false;
    private bool raceFinished = false;

  
    public event System.Action OnRaceStarted;
    public event System.Action OnRaceFinished;

    private NetworkVariable<int> syncedLap = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private TrackManager trackManager;

    public override void OnNetworkSpawn()
    {
        trackManager = Object.FindFirstObjectByType<TrackManager>();
        syncedLap.OnValueChanged += OnLapChanged;
    }

    public override void OnNetworkDespawn()
    {
        syncedLap.OnValueChanged -= OnLapChanged;
    }

    private void OnLapChanged(int oldLap, int newLap)
    {
        Debug.Log($"[PlayerLapController] Spieler {OwnerClientId} → Runde {newLap}");
    }

    public void HandleTriggerEnter(Collider other)
    {
        if (!IsOwner || raceFinished) return;

        CheckpointZone cp = other.GetComponent<CheckpointZone>();
        if (cp == null) return;

        // ── FINISH / START Linie ──────────────────────────────────
        if (cp.IsFinish)
        {
            if (!lapStarted)
            {
                lapStarted = true;
                currentCheckpoint = 0;
                OnRaceStarted?.Invoke(); // ✅ Timer startet
                Debug.Log("[PlayerLapController] Start! Runde läuft.");
                return;
            }

            // Finish nur gültig wenn ALLE normalen Checkpoints abgefahren
            if (currentCheckpoint < trackManager.totalCheckpoints)
            {
                Debug.Log($"[PlayerLapController] Finish ignoriert – noch {trackManager.totalCheckpoints - currentCheckpoint} Checkpoints offen.");
                return;
            }

            // Runde abgeschlossen
            currentLap++;
            currentCheckpoint = 0;

            Debug.Log($"[PlayerLapController] Runde {currentLap} abgeschlossen!");
            ReportLapServerRpc(currentLap);

            if (currentLap >= trackManager.totalLaps)
            {
                raceFinished = true;
                OnRaceFinished?.Invoke(); // ✅ Timer stoppt
                Debug.Log("[PlayerLapController] Alle Runden fertig!");
                ReportFinishedServerRpc();
                return;
            }

            return;
        }

        // ── NORMALE CHECKPOINTS ───────────────────────────────────
        if (!lapStarted) return;

        if (cp.checkpointIndex != currentCheckpoint)
        {
            Debug.Log($"[PlayerLapController] Falscher Checkpoint ({cp.checkpointIndex}), erwartet: {currentCheckpoint}");
            return;
        }

        currentCheckpoint++;
        Debug.Log($"[PlayerLapController] Checkpoint {cp.checkpointIndex} ✓ ({currentCheckpoint}/{trackManager.totalCheckpoints})");
    }

    [ServerRpc]
    private void ReportLapServerRpc(int lap)
    {
        syncedLap.Value = lap;
    }

    [ServerRpc]
    private void ReportFinishedServerRpc()
    {
        trackManager.PlayerFinished(OwnerClientId);
    }
}