using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Einmal in der Szene. Verwaltet Runden, Countdown und das Renn-Ende.
/// Läuft nur auf dem Server/Host.
/// </summary>
public class TrackManager : NetworkBehaviour
{
    [Header("Renneinstellungen")]
    public int totalLaps = 3;
    public int totalCheckpoints = 5;

    [Header("Countdown")]
    [Tooltip("Sekunden Countdown nachdem der erste Spieler fertig ist")]
    public float countdownDuration = 40f;

    // Wie viele Spieler bereits alle Runden abgeschlossen haben
    private int finishedPlayerCount = 0;
    private int totalPlayerCount = 0;
    private bool countdownRunning = false;
    private bool raceFinished = false;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        // Spieleranzahl beim Start ermitteln
        totalPlayerCount = NetworkManager.Singleton.ConnectedClientsIds.Count;
    }

    /// <summary>
    /// Wird von PlayerLapController aufgerufen wenn ein Spieler alle Runden fertig hat.
    /// Nur auf dem Server ausführen.
    /// </summary>
    public void PlayerFinished(ulong clientId)
    {
        if (!IsServer || raceFinished) return;

        finishedPlayerCount++;
        Debug.Log($"[TrackManager] Spieler {clientId} hat das Rennen beendet. ({finishedPlayerCount}/{totalPlayerCount})");

        // Alle Spieler fertig → sofort beenden
        if (finishedPlayerCount >= totalPlayerCount)
        {
            EndRace();
            return;
        }

        // Erster Spieler fertig → Countdown starten
        if (!countdownRunning)
        {
            countdownRunning = true;
            StartCoroutine(CountdownCoroutine());

            // Alle Clients über Countdown informieren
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
            Debug.Log($"[TrackManager] Countdown: {Mathf.CeilToInt(remaining)}s");

            // Sekunden-Update an alle Clients
            UpdateCountdownClientRpc(Mathf.CeilToInt(remaining));
        }

        EndRace();
    }

    private void EndRace()
    {
        if (raceFinished) return;
        raceFinished = true;

        Debug.Log("[TrackManager] Finished!");
        RaceFinishedClientRpc();
    }

    // ── Client RPCs ──────────────────────────────────────────────

    [ClientRpc]
    private void NotifyCountdownStartClientRpc(float duration)
    {
        Debug.Log($"[TrackManager] Countdown gestartet! {duration}s verbleibend.");
        // Hier z.B. UI-Countdown anzeigen
    }

    [ClientRpc]
    private void UpdateCountdownClientRpc(int secondsLeft)
    {
        Debug.Log($"[TrackManager] Countdown: {secondsLeft}s");
        // Hier UI aktualisieren
    }

    [ClientRpc]
    private void RaceFinishedClientRpc()
    {
        Debug.Log("[TrackManager] Finished!");
        // Hier z.B. Ergebnis-Screen zeigen
    }
}