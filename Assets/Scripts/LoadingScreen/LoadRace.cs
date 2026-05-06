using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using System.Collections;

public class LoadingScreenManager : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsHost)
            StartCoroutine(LoadMap());
    }

    IEnumerator LoadMap()
    {
        float minLoadTime = 10f;
        float elapsed = 0f;

        // 🔵 Phase 1: Fake Loading bis 90%
        while (elapsed < minLoadTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        Debug.Log("[Loader] 90% erreicht → Warte auf Spielerdaten...");

        // 🔵 Phase 2: Warten bis alle Daten da sind (max zusätzlich 10 Sekunden)
        float timeout = 10f;
        float waitElapsed = 0f;

        while (waitElapsed < timeout)
        {
            if (AllPlayersReady())
                break;

            waitElapsed += Time.deltaTime;
            yield return null;
        }

        if (waitElapsed >= timeout)
            Debug.LogWarning("[Loader] Timeout erreicht → Lade trotzdem Map");

        // 🔵 Phase 3: Map laden (letzte 10%)
        string map = PlayerPrefs.GetString("SelectedMap", "Forest");
        NetworkManager.Singleton.SceneManager.LoadScene(map, LoadSceneMode.Single);
    }

    bool AllPlayersReady()
    {
        if (LobbyPlayerManager.Instance == null) return false;

        var players = LobbyPlayerManager.Instance.GetPlayers();
        if (players.Count == 0) return false;

        foreach (PlayerData p in players)
        {
            // 👉 WICHTIG: prüfe echte Farbdaten, nicht colorsSet
            bool hasColor =
                !(Mathf.Approximately(p.colorR, 0f) &&
                  Mathf.Approximately(p.colorG, 0f) &&
                  Mathf.Approximately(p.colorB, 0f));

            if (!hasColor)
                return false;
        }

        return true;
    }
}