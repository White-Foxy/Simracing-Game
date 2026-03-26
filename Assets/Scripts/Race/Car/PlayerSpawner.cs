using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerSpawner : NetworkBehaviour
{
    public GameObject[] carPrefabs;
    public string[] carPrefabNames;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(WaitAndSpawn());
    }

    IEnumerator WaitAndSpawn()
    {
        float timeout = 5f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
            if (AllPlayersHaveCar()) break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        SpawnAllPlayers();
    }

    bool AllPlayersHaveCar()
    {
        if (LobbyPlayerManager.Instance == null) return false;
        var players = LobbyPlayerManager.Instance.GetPlayers();
        if (players.Count == 0) return false;

        foreach (PlayerData p in players)
            if (string.IsNullOrEmpty(p.selectedCar.ToString()))
                return false;

        return true;
    }

    void SpawnAllPlayers()
    {
        int spawnIndex = 0;

        foreach (PlayerData player in LobbyPlayerManager.Instance.GetPlayers())
        {
            string carName = player.selectedCar.ToString();
            if (string.IsNullOrEmpty(carName)) carName = "Aventador";

            // Spawnpunkt suchen
            GameObject spawnPoint = GameObject.Find("SP" + spawnIndex);
            if (spawnPoint == null)
            {
                Debug.LogWarning("Kein Spawnpunkt SP" + spawnIndex);
                spawnIndex++;
                continue;
            }

            GameObject prefab = GetCarPrefab(carName);
            if (prefab == null)
            {
                Debug.LogWarning("Prefab nicht gefunden: " + carName);
                spawnIndex++;
                continue;
            }

            // Leicht versetzt spawnen damit BoxCollider nicht ineinander sind
            Vector3 spawnPos = spawnPoint.transform.position;

            GameObject car = Instantiate(prefab, spawnPos, spawnPoint.transform.rotation);
            car.GetComponent<NetworkObject>().SpawnAsPlayerObject(player.clientId);

            Debug.Log($"Gespawnt: {carName} für Client {player.clientId} auf SP{spawnIndex}");
            spawnIndex++;
        }
    }

    GameObject GetCarPrefab(string name)
    {
        for (int i = 0; i < carPrefabNames.Length; i++)
            if (carPrefabNames[i] == name)
                return carPrefabs[i];

        Debug.LogWarning("Fallback auf: " + carPrefabNames[0]);
        return carPrefabs[0];
    }
}
