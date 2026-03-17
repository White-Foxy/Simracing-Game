using UnityEngine;
using Unity.Netcode;

public class RaceTimer : NetworkBehaviour
{
    public float ElapsedTime { get; private set; } = 0f;
    public bool IsRunning    { get; private set; } = false;
    public bool IsFinished   { get; private set; } = false;
    public float FinalTime   { get; private set; } = 0f;

    private PlayerLapController lapController;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        lapController = GetComponent<PlayerLapController>();

        if (lapController == null)
        {
            Debug.LogWarning("[RaceTimer] Kein PlayerLapController gefunden!");
            return;
        }

        lapController.OnRaceStarted  += StartTimer;
        lapController.OnRaceFinished += StopTimer;
    }

    public override void OnNetworkDespawn()
    {
        if (lapController == null) return;
        lapController.OnRaceStarted  -= StartTimer;
        lapController.OnRaceFinished -= StopTimer;
    }

    void Update()
    {
        if (!IsRunning) return;
        ElapsedTime += Time.deltaTime;
    }

    private void StartTimer()
    {
        ElapsedTime = 0f;
        IsRunning   = true;
        IsFinished  = false;
        Debug.Log("[RaceTimer] Timer gestartet.");
    }

    private void StopTimer()
    {
        IsRunning  = false;
        IsFinished = true;
        FinalTime  = ElapsedTime;
        Debug.Log($"[RaceTimer] Finale Zeit: {FormatTime(FinalTime)}");
    }

    public string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        int ms      = (int)((time * 1000f) % 1000f);
        return $"{minutes:00}:{seconds:00}.{ms:000}";
    }
}