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
    
        // Nur für den lokalen Spieler anzeigen
        if (IsOwner && trackManager != null)
            RaceUI.Instance?.UpdateLapDisplay(newLap, trackManager.totalLaps);
    }

    public void HandleTriggerEnter(Collider other)
    {
        if (!IsOwner || raceFinished) return;

        // TrackManager nochmals suchen falls null
        if (trackManager == null)
            trackManager = Object.FindFirstObjectByType<TrackManager>();

        if (trackManager == null)
        {
            Debug.LogWarning("[PlayerLapController] TrackManager nicht gefunden!");
            return;
        }

        CheckpointZone cp = other.GetComponent<CheckpointZone>();
        if (cp == null) return;

        // ── FINISH / START Linie ──────────────────────────────────
        if (cp.IsFinish)
        {
            if (!lapStarted)
            {
                lapStarted = true;
                currentCheckpoint = 0;
                OnRaceStarted?.Invoke();
                RaceUI.Instance?.UpdateLapDisplay(0, trackManager.totalLaps);
                Debug.Log("[PlayerLapController] Start! Runde läuft.");
                return;
            }

            if (currentCheckpoint < trackManager.totalCheckpoints)
            {
                Debug.Log($"[PlayerLapController] Finish ignoriert – noch {trackManager.totalCheckpoints - currentCheckpoint} Checkpoints offen.");
                return;
            }

            currentLap++;
            currentCheckpoint = 0;

            Debug.Log($"[PlayerLapController] Runde {currentLap} abgeschlossen!");
            ReportLapServerRpc(currentLap);

            if (currentLap >= trackManager.totalLaps)
            {
                raceFinished = true;
                OnRaceFinished?.Invoke();
                Debug.Log("[PlayerLapController] Alle Runden fertig!");
                ReportFinishedServerRpc(GetComponent<RaceTimer>().ElapsedTime);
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
    private void ReportFinishedServerRpc(float time)
    {
        trackManager.PlayerFinished(OwnerClientId, time);
    }
}