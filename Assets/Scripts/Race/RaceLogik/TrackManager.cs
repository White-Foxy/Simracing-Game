using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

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

    public void PlayerFinished(ulong clientId, float time)
    {
        if (!IsServer || raceFinished) return;

        finishedPlayerCount++;
        Debug.Log($"[TrackManager] Spieler {clientId} fertig. ({finishedPlayerCount}/{totalPlayerCount})");

        RaceResultManager.Instance?.AddResult(clientId, time);

        // Nur dem fertigen Spieler EndPanel zeigen
        ShowEndPanelForClientRpc(clientId);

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
        StartCoroutine(ShowLobbyButtonDelayed());
    }

    private IEnumerator ShowLobbyButtonDelayed()
    {
        yield return new WaitForSeconds(5f);
        ShowLobbyButtonClientRpc();
    }

    [ClientRpc]
    private void ShowEndPanelForClientRpc(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId == clientId)
            RaceUI.Instance?.ShowEndPanelWithoutResults();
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

    [ClientRpc]
    private void ShowLobbyButtonClientRpc()
    {
        if (IsHost)
            RaceUI.Instance?.ShowLobbyButton();
    }

    public void ReturnToLobby()
    {
        if (!IsHost) return;
    
        // Ready states zuruecksetzen, Auto und Name bleiben
        LobbyPlayerManager.Instance?.ResetReadyStates();
    
        NetworkManager.Singleton.SceneManager.LoadScene("Lobby2D", LoadSceneMode.Single);
    }

    [ClientRpc]
    private void ResetReadyStatusClientRpc()
    {
        LobbyUI_Players.Instance?.ResetReadyOnly();
    }
}