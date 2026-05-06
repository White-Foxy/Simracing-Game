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
        {
            if (string.IsNullOrEmpty(p.selectedCar.ToString())) return false;
            if (!p.colorsSet) return false;  // ← Warten bis Farben gesetzt
        }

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
            Color color1   = Color.white;
            Color color2   = Color.white;

            foreach (PlayerData p in LobbyPlayerManager.Instance.GetPlayers())
            {
                if (p.clientId == clientId)
                {
                    carName = p.selectedCar.ToString();
                    if (string.IsNullOrEmpty(carName)) carName = "Avendator";

                    // Farbe aus PlayerData nehmen falls gesetzt, sonst PlayerPrefs
                    if (p.colorsSet)
                    {
                        color1 = new Color(p.colorR,  p.colorG,  p.colorB);
                        color2 = new Color(p.color2R, p.color2G, p.color2B);
                    }
                    else
                    {
                        // Direkt aus PlayerPrefs lesen (funktioniert für Host)
                        int carIdx = GetCarIndex(carName);
                        color1 = new Color(
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color1_R", 1f),
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color1_G", 1f),
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color1_B", 1f)
                        );
                        color2 = new Color(
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color2_R", 1f),
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color2_G", 1f),
                            PlayerPrefs.GetFloat($"Car_{carIdx}_Color2_B", 1f)
                        );
                        Debug.Log($"[Spawner] Farben aus PlayerPrefs gelesen für {carName}");
                    }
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

            GameObject car = Instantiate(
                prefab,
                spawnPoint.transform.position,
                spawnPoint.transform.rotation
            );

            NetworkObject netObj = car.GetComponent<NetworkObject>();
            netObj.SpawnAsPlayerObject(clientId);

            AdvancedCarController controller = car.GetComponent<AdvancedCarController>();
            if (controller != null)
                controller.SetCarColors(color1, color2);

            ApplyColorsClientRpc(netObj.NetworkObjectId,
                color1.r, color1.g, color1.b,
                color2.r, color2.g, color2.b);

            Debug.Log($"Gespawnt: {carName} für Client {clientId} | Farbe1: {color1} | Farbe2: {color2}");
            spawnIndex++;
        }
    }

    int GetCarIndex(string carName)
    {
        string[] names = { "Avendator", "Drift Car", "Formula X Car" };
        for (int i = 0; i < names.Length; i++)
            if (names[i] == carName) return i;
        return 0;
    }

    [Rpc(SendTo.NotServer)]
    void ApplyColorsClientRpc(ulong networkObjectId, float r1, float g1, float b1,
                                                     float r2, float g2, float b2)
    {
        // Kurz warten bis das Objekt auf dem Client gespawnt ist
        StartCoroutine(ApplyColorsDelayed(networkObjectId,
            new Color(r1, g1, b1),
            new Color(r2, g2, b2)));
    }

    IEnumerator ApplyColorsDelayed(ulong networkObjectId, Color color1, Color color2)
    {
        // Warten bis NetworkObject auf diesem Client bekannt ist
        float timeout = 3f;
        float elapsed = 0f;

        NetworkObject netObj = null;
        while (elapsed < timeout)
        {
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects
                .TryGetValue(networkObjectId, out netObj))
                break;

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (netObj == null)
        {
            Debug.LogWarning($"[PlayerSpawner] NetworkObject {networkObjectId} nicht gefunden!");
            yield break;
        }

        AdvancedCarController controller = netObj.GetComponent<AdvancedCarController>();
        if (controller != null)
            controller.SetCarColors(color1, color2);
    }

    GameObject GetCarPrefab(string name, bool isCity)
    {
        foreach (CarPrefabSet set in carPrefabs)
        {
            if (set.carName == name)
                return isCity ? set.cityPrefab : set.forestPrefab;
        }

        Debug.LogWarning($"Fallback! '{name}' nicht gefunden.");
        return isCity ? carPrefabs[0].cityPrefab : carPrefabs[0].forestPrefab;
    }
}