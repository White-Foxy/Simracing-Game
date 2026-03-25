using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class PlayerSpawner : NetworkBehaviour
{
    public GameObject[] carPrefabs;
    public string[] carPrefabNames; // gleiche Reihenfolge wie carPrefabs

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnCarForClient;

        // Host selbst spawnen
        SpawnCarForClient(NetworkManager.Singleton.LocalClientId);
    }

    void SpawnCarForClient(ulong clientId)
    {
        // Auto-Name aus PlayerData holen
        string carName = "Aventador";
        foreach (PlayerData p in LobbyPlayerManager.Instance.GetPlayers())
        {
            if (p.clientId == clientId)
            {
                carName = p.selectedCar.ToString();
                break;
            }
        }
        

        int spawnIndex = GetSpawnIndex(clientId);
        GameObject spawnPoint = GameObject.Find("SP" + spawnIndex);

        if (spawnPoint == null)
        {
           Debug.LogWarning("Kein Spawnpunkt SP" + spawnIndex + " gefunden!");
            return;
        }

        GameObject prefab = GetCarPrefab(carName);
        GameObject car = Instantiate(prefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
        car.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        Debug.Log($"Client {clientId} gespawnt auf SP{spawnIndex} mit {carName}");
    }

    int GetSpawnIndex(ulong clientId)
    {
        int index = 0;
        foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (id == clientId) return index;
            index++;
        }
        return 0;
    }

    GameObject GetCarPrefab(string name)
    {
        for (int i = 0; i < carPrefabNames.Length; i++)
        {
            if (carPrefabNames[i] == name)
                return carPrefabs[i];
        }
        return carPrefabs[0]; // Fallback
    }

    public override void OnDestroy()
    {
        if (IsServer && NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnCarForClient;
    }
}