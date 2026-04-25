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
        // Immer zuerst players initialisieren — BEVOR Singleton-Check
        if (players == null)
            players = new NetworkList<PlayerData>();

        if (Instance != null && Instance != this)
        {
            // Altes Objekt behalten, neues zerstören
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

            // Bereits verbundene Clients manuell hinzufügen (nach Scene-Reload)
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

    // Verhindert Duplikate
    void OnClientConnected(ulong clientId)
    {
        if (players == null) return;

        // Bereits in Liste? Überspringen
        foreach (PlayerData p in players)
            if (p.clientId == clientId) return;

        string savedName = PlayerPrefs.GetString("PlayerName", "Spieler");
        string savedCar = PlayerPrefs.GetString("SelectedCar", "Avendator");

        players.Add(new PlayerData
        {
            clientId = clientId,
            playerName = savedName,
            isReady = false,
            selectedCar = savedCar
        });
    }


    // bereits verbundene Clients nach Scene-Reload eintragen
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

    void CheckAllReady()
    {
        if (players == null || players.Count == 0) return;
        foreach (PlayerData p in players)
            if (!p.isReady) return;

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