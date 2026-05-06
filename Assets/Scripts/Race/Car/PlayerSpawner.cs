using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System.Collections.Generic;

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

    [Header("Color Sync Robustness")]
    public int colorRetryCount = 4;
    public float colorRetryInterval = 0.5f;
    public float postSpawnDelay = 0.3f;

    private Dictionary<ulong, ColorPair> _spawnedCarColors = new Dictionary<ulong, ColorPair>();

    private struct ColorPair
    {
        public Color c1;
        public Color c2;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(SpawnAndColorFlow());
    }

    IEnumerator SpawnAndColorFlow()
    {
        Debug.Log("[PlayerSpawner] >>> SpawnAndColorFlow START");

        float timeout = 5f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
            if (AllPlayersHaveCar()) break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (!AllPlayersHaveCar())
            Debug.LogWarning("[PlayerSpawner] Timeout — spawne mit aktuellen Daten");

        // === DIAGNOSTIC: Log full PlayerData state before spawning ===
        Debug.Log("[PlayerSpawner] === PlayerData Snapshot ===");
        if (LobbyPlayerManager.Instance != null)
        {
            var players = LobbyPlayerManager.Instance.GetPlayers();
            Debug.Log($"   Players Count: {players.Count}");
            foreach (PlayerData p in players)
            {
                Debug.Log($"   Client {p.clientId}: car='{p.selectedCar}' " +
                          $"c1=({p.colorR:F3},{p.colorG:F3},{p.colorB:F3}) " +
                          $"c2=({p.color2R:F3},{p.color2G:F3},{p.color2B:F3}) " +
                          $"colorsSet={p.colorsSet} ready={p.isReady}");
            }
        }
        else
        {
            Debug.LogError("[PlayerSpawner] LobbyPlayerManager.Instance ist NULL!");
        }

        SpawnAllPlayers();

        yield return null;
        yield return new WaitForSeconds(postSpawnDelay);

        for (int retry = 0; retry < colorRetryCount; retry++)
        {
            Debug.Log($"[PlayerSpawner] >>> Broadcast Retry {retry + 1}/{colorRetryCount}");
            BroadcastAllColors();
            yield return new WaitForSeconds(colorRetryInterval);
        }

        Debug.Log("[PlayerSpawner] <<< Color Broadcast komplett.");
    }

    bool AllPlayersHaveCar()
    {
        if (LobbyPlayerManager.Instance == null) return false;
        var players = LobbyPlayerManager.Instance.GetPlayers();
        if (players.Count == 0) return false;

        foreach (PlayerData p in players)
        {
            if (string.IsNullOrEmpty(p.selectedCar.ToString())) return false;
            if (!p.colorsSet) return false;
        }
        return true;
    }

    void SpawnAllPlayers()
    {
        bool isCity = MapManager.Instance != null &&
                      MapManager.Instance.GetSelectedSceneName() == "City";

        int spawnIndex = 0;
        _spawnedCarColors.Clear();

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            string carName = "Avendator";
            Color color1   = Color.white;
            Color color2   = Color.white;
            bool foundData = false;

            foreach (PlayerData p in LobbyPlayerManager.Instance.GetPlayers())
            {
                if (p.clientId == clientId)
                {
                    foundData = true;
                    carName = p.selectedCar.ToString();
                    if (string.IsNullOrEmpty(carName)) carName = "Avendator";

                    color1 = new Color(p.colorR,  p.colorG,  p.colorB);
                    color2 = new Color(p.color2R, p.color2G, p.color2B);

                    if (!p.colorsSet)
                    {
                        Debug.LogWarning($"[PlayerSpawner] Client {clientId} colorsSet=false → Defaults");
                        color1 = Color.white;
                        color2 = Color.white;
                    }
                    break;
                }
            }

            if (!foundData)
                Debug.LogError($"[PlayerSpawner] Keine PlayerData für Client {clientId}!");

            GameObject spawnPoint = GameObject.Find("SP" + spawnIndex);
            if (spawnPoint == null) { spawnIndex++; continue; }

            GameObject prefab = GetCarPrefab(carName, isCity);
            if (prefab == null) { spawnIndex++; continue; }

            GameObject car = Instantiate(prefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            NetworkObject netObj = car.GetComponent<NetworkObject>();
            netObj.SpawnAsPlayerObject(clientId);

            _spawnedCarColors[netObj.NetworkObjectId] = new ColorPair { c1 = color1, c2 = color2 };

            // === DIAGNOSTIC: Verify AdvancedCarController is findable ===
            AdvancedCarController rootCtrl = car.GetComponent<AdvancedCarController>();
            AdvancedCarController childCtrl = car.GetComponentInChildren<AdvancedCarController>();
            Debug.Log($"[PlayerSpawner] Gespawnt: {carName} für Client {clientId} | " +
                      $"netObjId={netObj.NetworkObjectId} | " +
                      $"Cached Farbe1={color1} Farbe2={color2}");
            Debug.Log($"   Controller-Check: Root={(rootCtrl != null ? "✓" : "✗ NULL")} | " +
                      $"InChildren={(childCtrl != null ? "✓ on '" + childCtrl.gameObject.name + "'" : "✗ NULL")}");

            spawnIndex++;
        }
    }

    void BroadcastAllColors()
    {
        if (_spawnedCarColors.Count == 0)
        {
            Debug.LogWarning("[PlayerSpawner] BroadcastAllColors: _spawnedCarColors ist LEER!");
            return;
        }

        int count = _spawnedCarColors.Count;
        ulong[] ids = new ulong[count];
        float[] r1 = new float[count], g1 = new float[count], b1 = new float[count];
        float[] r2 = new float[count], g2 = new float[count], b2 = new float[count];

        int i = 0;
        foreach (var kvp in _spawnedCarColors)
        {
            ids[i] = kvp.Key;
            r1[i] = kvp.Value.c1.r; g1[i] = kvp.Value.c1.g; b1[i] = kvp.Value.c1.b;
            r2[i] = kvp.Value.c2.r; g2[i] = kvp.Value.c2.g; b2[i] = kvp.Value.c2.b;
            i++;
        }

        Debug.Log($"[PlayerSpawner] Broadcast: {count} Autos");
        ApplyColorBatchLocal(ids, r1, g1, b1, r2, g2, b2);
        ApplyColorBatchClientRpc(ids, r1, g1, b1, r2, g2, b2);
    }

    [Rpc(SendTo.NotServer)]
    void ApplyColorBatchClientRpc(ulong[] ids,
                                   float[] r1, float[] g1, float[] b1,
                                   float[] r2, float[] g2, float[] b2)
    {
        Debug.Log($"[PlayerSpawner] Client RPC empfangen: {ids.Length} Autos");
        ApplyColorBatchLocal(ids, r1, g1, b1, r2, g2, b2);
    }

    void ApplyColorBatchLocal(ulong[] ids,
                                float[] r1, float[] g1, float[] b1,
                                float[] r2, float[] g2, float[] b2)
    {
        if (NetworkManager.Singleton == null) return;

        for (int i = 0; i < ids.Length; i++)
        {
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects
                .TryGetValue(ids[i], out NetworkObject netObj))
            {
                if (netObj == null)
                {
                    Debug.LogWarning($"[PlayerSpawner] netObj {ids[i]} ist null");
                    continue;
                }

                // Try root, then children — handles AdvancedCarController on child GameObjects
                AdvancedCarController controller = netObj.GetComponent<AdvancedCarController>();
                if (controller == null)
                    controller = netObj.GetComponentInChildren<AdvancedCarController>();

                if (controller != null)
                {
                    Debug.Log($"[PlayerSpawner] → Apply auf '{controller.gameObject.name}' " +
                              $"(netObjId={ids[i]})");
                    controller.SetCarColors(
                        new Color(r1[i], g1[i], b1[i]),
                        new Color(r2[i], g2[i], b2[i])
                    );
                }
                else
                {
                    Debug.LogError($"[PlayerSpawner] AdvancedCarController NICHT GEFUNDEN auf '{netObj.gameObject.name}' (netObjId={ids[i]})");
                }
            }
            else
            {
                Debug.LogWarning($"[PlayerSpawner] netObjId {ids[i]} nicht in SpawnedObjects");
            }
        }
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