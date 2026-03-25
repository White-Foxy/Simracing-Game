using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class TrackManager : NetworkBehaviour
{
    [Header("Renneinstellungen")]
    public int totalLaps = 3;
    public int totalCheckpoints = 5;

    [Header("Countdown")]
    public float countdownDuration = 40f;

    private int finishedPlayerCount = 0;
    private int totalPlayerCount = 0;
    private bool countdownRunning = false;
    private bool raceFinished = false;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        totalPlayerCount = NetworkManager.Singleton.ConnectedClientsIds.Count;
    }

    public void PlayerFinished(ulong clientId)
    {
        if (!IsServer || raceFinished) return;

        finishedPlayerCount++;
        Debug.Log($"[TrackManager] Spieler {clientId} fertig. ({finishedPlayerCount}/{totalPlayerCount})");

        if (finishedPlayerCount >= totalPlayerCount)
        {
            EndRace();
            return;
        }

        if (!countdownRunning)
        {
            countdownRunning = true;
            StartCoroutine(CountdownCoroutine());
            NotifyCountdownStartClientRpc(countdownDuration);
        }
    }

    private IEnumerator CountdownCoroutine()
    {
        float remaining = countdownDuration;

        while (remaining > 0f)
        {
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
            UpdateCountdownClientRpc(Mathf.CeilToInt(remaining));
        }

        EndRace();
    }

    private void EndRace()
    {
        if (raceFinished) return;
        raceFinished = true;
        Debug.Log("[TrackManager] Rennen beendet!");
        RaceFinishedClientRpc();
    }

    [ClientRpc]
    private void NotifyCountdownStartClientRpc(float duration)
    {
        RaceUI.Instance?.ShowLastTimeCountdown(duration);
    }

    [ClientRpc]
    private void UpdateCountdownClientRpc(int secondsLeft)
    {
        RaceUI.Instance?.UpdateLastTimeCountdown(secondsLeft);
    }

    [ClientRpc]
    private void RaceFinishedClientRpc()
    {
        RaceUI.Instance?.ShowEndPanel();
    }
}