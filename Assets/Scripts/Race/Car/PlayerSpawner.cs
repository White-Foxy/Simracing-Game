using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerSpawner : NetworkBehaviour
{
    [System.Serializable]
    public class CarPrefabSet
    {
        public string carName;
        public GameObject forestPrefab;
        public GameObject cityPrefab;
    }

    public CarPrefabSet[] carPrefabs;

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
        bool isCity = MapManager.Instance != null &&
                      MapManager.Instance.GetSelectedSceneName() == "City";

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

            GameObject prefab = GetCarPrefab(carName, isCity);
            if (prefab == null)
            {
                Debug.LogWarning("Prefab nicht gefunden: " + carName);
                spawnIndex++;
                continue;
            }

            GameObject car = Instantiate(prefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            car.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

            Debug.Log($"Gespawnt: {carName} ({(isCity ? "City" : "Forest")}) für Client {clientId} auf SP{spawnIndex}");
            spawnIndex++;
        }
    }

    GameObject GetCarPrefab(string name, bool isCity)
    {
        foreach (CarPrefabSet set in carPrefabs)
        {
            Debug.Log($"Vergleiche: '{set.carName}' mit '{name}' → {set.carName == name}");
            if (set.carName == name)
                return isCity ? set.cityPrefab : set.forestPrefab;
        }

        Debug.LogWarning($"Fallback! '{name}' nicht gefunden. Verfügbar: {string.Join(", ", System.Array.ConvertAll(carPrefabs, c => c.carName))}");
        return isCity ? carPrefabs[0].cityPrefab : carPrefabs[0].forestPrefab;
    }
}