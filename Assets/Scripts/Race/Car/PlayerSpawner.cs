using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class PlayerSpawner : NetworkBehaviour
{
    public GameObject[] carPrefabs; // Aventador etc. im Inspector zuweisen
    public string[] carNames;       // gleiche Reihenfolge wie carPrefabs

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += SpawnCarForClient;
            SpawnCarForClient(NetworkManager.Singleton.LocalClientId);
        }
    }

    void SpawnCarForClient(ulong clientId)
    {
        string carName = PlayerPrefs.GetString("SelectedCar", "Aventador");

        int carIndex = 0;
        for (int i = 0; i < carNames.Length; i++)
        {
            if (carNames[i] == carName)
            {
                carIndex = i;
                break;
            }
        }

        // Spawnpunkt finden
        GameObject spawnPoint = GameObject.FindWithTag("SpawnPoint");
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.transform.position : Vector3.zero;

        GameObject car = Instantiate(carPrefabs[carIndex], spawnPos, Quaternion.identity);
        car.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
    }

    public override void OnDestroy()
    {
        if (IsServer && NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnCarForClient;
    }
}