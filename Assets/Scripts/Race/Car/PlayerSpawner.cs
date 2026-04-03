using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerSpawner : NetworkBehaviour
{
    public GameObject[] carPrefabs;
    public string[] carPrefabNames;
    public float carScale = 1f;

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

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            string carName = "Avendator";

            foreach (PlayerData p in LobbyPlayerManager.Instance.GetPlayers())
            {
                if (p.clientId == clientId)
                {
                    carName = p.selectedCar.ToString();
                    if (string.IsNullOrEmpty(carName)) carName = "Avendator";
                    break;
                }
            }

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

            GameObject car = Instantiate(prefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            car.transform.localScale = Vector3.one * carScale;
            car.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

            Debug.Log($"Gespawnt: {carName} für Client {clientId} auf SP{spawnIndex}");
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