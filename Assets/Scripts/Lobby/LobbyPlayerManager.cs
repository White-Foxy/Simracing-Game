using UnityEngine;
using Unity.Netcode;
using Unity.Collections;
using System.Collections;

public class LobbyPlayerManager : NetworkBehaviour
{
    public static LobbyPlayerManager Instance;
    NetworkList<PlayerData> players;

    void Awake()
    {
        if (players == null)
            players = new NetworkList<PlayerData>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        if (players == null)
            players = new NetworkList<PlayerData>();

        players.OnListChanged += OnPlayersChanged;

        if (IsServer)
        {
            players.Clear();
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            StartCoroutine(AddConnectedPlayersDelayed());
        }
    }

    public override void OnNetworkDespawn()
    {
        if (players != null)
            players.OnListChanged -= OnPlayersChanged;

        if (IsServer)
        {
            players?.Clear();

            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            }
        }
    }

    // -------------------------------------------------------
    // Client Connect / Disconnect
    // -------------------------------------------------------

    void OnClientConnected(ulong clientId)
    {
        if (players == null) return;

        foreach (PlayerData p in players)
            if (p.clientId == clientId) return;

        string savedName = $"Player_{clientId}";
        string savedCar  = "Avendator";

        players.Add(new PlayerData
        {
            clientId    = clientId,
            playerName  = savedName,
            isReady     = false,
            selectedCar = savedCar,
            colorR      = 1f,
            colorG      = 1f,
            colorB      = 1f,
            color2R     = 1f,
            color2G     = 1f,
            color2B     = 1f,
            colorsSet   = false
        });
    }

    private IEnumerator AddConnectedPlayersDelayed()
    {
        yield return null;

        Debug.Log($"[LobbyPlayerManager] ConnectedClients: {NetworkManager.Singleton.ConnectedClientsIds.Count}, Players: {players.Count}");

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
            OnClientConnected(clientId);

        Debug.Log($"[LobbyPlayerManager] Nach Add – Players: {players.Count}");
    }

    void OnClientDisconnected(ulong clientId)
    {
        if (players == null) return;

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
                players.RemoveAt(i);
                return;
            }
        }
    }

    void OnPlayersChanged(NetworkListEvent<PlayerData> changeEvent)
    {
        LobbyUI_Players.Instance?.UpdatePlayerList();
        CheckAllReady();
    }

    // -------------------------------------------------------
    // Server RPCs
    // -------------------------------------------------------

    [Rpc(SendTo.Server)]
    public void SetPlayerNameServerRpc(string name, RpcParams rpcParams = default)
    {
        if (players == null) return;
        ulong clientId = rpcParams.Receive.SenderClientId;
        PlayerPrefs.SetString("PlayerName", name);

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
                PlayerData data = players[i];
                data.playerName = name;
                players[i] = data;
                return;
            }
        }
    }

    [Rpc(SendTo.Server)]
    public void SetSelectedCarServerRpc(string car, RpcParams rpcParams = default)
    {
        if (players == null) return;
        ulong clientId = rpcParams.Receive.SenderClientId;
        PlayerPrefs.SetString("SelectedCar", car);

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
                PlayerData data = players[i];
                data.selectedCar = car;
                players[i] = data;
                return;
            }
        }
        Debug.LogWarning($"Client {clientId} nicht in der Liste gefunden!");
    }

    // Beide Farben in einem RPC – setzt colorsSet = true
    [Rpc(SendTo.Server)]
    public void SetCarColorsServerRpc(float r1, float g1, float b1,
                                       float r2, float g2, float b2,
                                       RpcParams rpcParams = default)
                                       
    {
        if (players == null) return;
        ulong clientId = rpcParams.Receive.SenderClientId;

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
                PlayerData data = players[i];
                data.colorR    = r1;
                data.colorG    = g1;
                data.colorB    = b1;
                data.color2R   = r2;
                data.color2G   = g2;
                data.color2B   = b2;
                data.colorsSet = true;
                players[i] = data;
                Debug.Log($"[Colors] Client {clientId}: ({r1},{g1},{b1}) / ({r2},{g2},{b2})");
                return;
            }
        }
        Debug.LogWarning($"[Colors] Client {clientId} nicht gefunden!");
        StartCoroutine(ForceSyncNextFrame());
    }

    IEnumerator ForceSyncNextFrame()
    {
        yield return null;
    }

    [Rpc(SendTo.Server)]
    public void SetReadyServerRpc(bool ready, RpcParams rpcParams = default)
    {
        if (players == null) return;
        ulong clientId = rpcParams.Receive.SenderClientId;

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
                PlayerData data = players[i];
                data.isReady = ready;
                players[i] = data;
                return;
            }
        }
    }

    // -------------------------------------------------------
    // Helpers
    // -------------------------------------------------------

    public Color GetColorForClient(ulong clientId)
    {
        if (players == null) return Color.white;

        for (int i = 0; i < players.Count; i++)
            if (players[i].clientId == clientId)
                return new Color(players[i].colorR, players[i].colorG, players[i].colorB);

        return Color.white;
    }

    public Color GetColor2ForClient(ulong clientId)
    {
        if (players == null) return Color.white;

        for (int i = 0; i < players.Count; i++)
            if (players[i].clientId == clientId)
                return new Color(players[i].color2R, players[i].color2G, players[i].color2B);

        return Color.white;
    }

    public void ResetReadyStates()
    {
        if (!IsServer || players == null) return;

        for (int i = 0; i < players.Count; i++)
        {
            PlayerData data = players[i];
            data.isReady = false;
            players[i] = data;
        }
    }

    void CheckAllReady()
    {
        if (players == null || players.Count == 0) return;
        
        foreach (PlayerData p in players)
        {
            if (!p.isReady) return;
            if (!p.colorsSet) return;
        }

        Debug.Log("Alle bereit — Spiel wird gestartet!");
        if (IsHost)
            FindObjectsByType<GameStarter>(FindObjectsSortMode.None)[0]?.StartGame();
    }

    public NetworkList<PlayerData> GetPlayers() => players;

    public override void OnDestroy()
    {
        players?.Clear();

        if (Instance == this)
            Instance = null;

        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }
}