using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class TrackManager : NetworkBehaviour
{
    [Header("Renneinstellungen")]
        private NetworkVariable<int> networkTotalLaps = new NetworkVariable<int>(
        3,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public int totalLaps => networkTotalLaps.Value;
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
        if (MapManager.Instance != null)
            networkTotalLaps.Value = MapManager.Instance.GetSelectedLaps();
    }

    public void PlayerFinished(ulong clientId, float time)
    {
        if (!IsServer || raceFinished) return;

        finishedPlayerCount++;
        Debug.Log($"[TrackManager] Spieler {clientId} fertig. ({finishedPlayerCount}/{totalPlayerCount})");

        RaceResultManager.Instance?.AddResult(clientId, time);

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
        {
            RaceUI.Instance?.ShowEndPanelWithoutResults();
            ApplyFinishStateToLocalCar();
        }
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
        ApplyFinishStateToLocalCar();
    }

    [ClientRpc]
    private void ShowLobbyButtonClientRpc()
    {
        if (IsHost)
            RaceUI.Instance?.ShowLobbyButton();
    }

    private void ApplyFinishStateToLocalCar()
    {
        var playerObj = NetworkManager.Singleton.LocalClient?.PlayerObject;
        if (playerObj == null) return;

        // Steuerung blockieren
        var controller = playerObj.GetComponent<AdvancedCarController>();
        if (controller != null) controller.enabled = false;

        // BoxCollider deaktivieren
        var col = playerObj.GetComponent<BoxCollider>();
        if (col != null) col.enabled = false;

        // Halbtransparent machen
        foreach (Renderer r in playerObj.GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in r.materials)
            {
                mat.SetFloat("_Surface", 1);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
                Color c = mat.color;
                c.a = 0.35f;
                mat.color = c;
            }
        }
    }

    public void ReturnToLobby()
    {
        // NetworkManager.Singleton.IsHost ist zuverlässiger als IsHost auf dem NetworkBehaviour
        if (!NetworkManager.Singleton.IsHost) return;

        bool isSolo = NetworkManager.Singleton.ConnectedClientsIds.Count <= 1;
        if (isSolo)
            StartCoroutine(ReturnToLobbySolo());
        else
            StartCoroutine(ReturnToLobbyCoroutine());
    }

    private IEnumerator ReturnToLobbySolo()
    {
        // Player NetworkObjects despawnen wie im Multiplayer
        List<NetworkObject> toDestroy = new List<NetworkObject>();
        foreach (var obj in FindObjectsByType<NetworkObject>(FindObjectsSortMode.None))
        {
            if (obj.GetComponent<NetworkManager>() != null) continue;
            if (obj.IsSceneObject.HasValue && obj.IsSceneObject.Value) continue;
            toDestroy.Add(obj);
        }

        foreach (var obj in toDestroy)
        {
            if (obj != null && obj.IsSpawned)
                obj.Despawn(true);
        }

        yield return new WaitForSeconds(0.1f);

        LobbyPlayerManager.Instance?.ResetReadyStates();
        NetworkManager.Singleton.SceneManager.LoadScene("Lobby2D", LoadSceneMode.Single);
    }

    private IEnumerator ReturnToLobbyCoroutine()
    {
        List<NetworkObject> toDestroy = new List<NetworkObject>();
        foreach (var obj in FindObjectsByType<NetworkObject>(FindObjectsSortMode.None))
        {
            if (obj.GetComponent<NetworkManager>() != null) continue;
            if (obj.IsSceneObject.HasValue && obj.IsSceneObject.Value) continue;
            toDestroy.Add(obj);
        }

        foreach (var obj in toDestroy)
        {
            if (obj != null && obj.IsSpawned)
                obj.Despawn(true);
        }

        yield return new WaitForSeconds(0.2f);

        LobbyPlayerManager.Instance?.ResetReadyStates();
        NetworkManager.Singleton.SceneManager.LoadScene("Lobby2D", LoadSceneMode.Single);
    }

    [ClientRpc]
    private void ResetReadyStatusClientRpc()
    {
        LobbyUI_Players.Instance?.ResetReadyOnly();
    }
}