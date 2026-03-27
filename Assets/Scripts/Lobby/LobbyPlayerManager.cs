using UnityEngine;
using Unity.Netcode;
using Unity.Collections;

public class LobbyPlayerManager : NetworkBehaviour
{
    public static LobbyPlayerManager Instance;
    NetworkList<PlayerData> players;

    void Awake()
    {
        Instance = this;
        players = new NetworkList<PlayerData>();
        DontDestroyOnLoad(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        players.OnListChanged += OnPlayersChanged;

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        }
    }

    public override void OnNetworkDespawn()
    {
        players.OnListChanged -= OnPlayersChanged;

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
        // players.Clear() NICHT aufrufen!
    }

    void OnClientConnected(ulong clientId)
    {
        players.Add(new PlayerData
        {
            clientId = clientId,
            playerName = "Spieler",
            isReady = false
        });
    }

    void OnClientDisconnected(ulong clientId)
    {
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

    [Rpc(SendTo.Server)]
    public void SetSelectedCarServerRpc(string car, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
        Debug.Log($"Server empfängt Auto '{car}' von Client {clientId}");

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].clientId == clientId)
            {
             PlayerData data = players[i];
                data.selectedCar = car;
                players[i] = data;
                Debug.Log($"Auto gesetzt: {car} für Client {clientId}");
                return;
            }
        }
        Debug.LogWarning($"Client {clientId} nicht in der Liste gefunden!");
    }

    void CheckAllReady()
    {
    if (players.Count == 0) return;
    foreach (PlayerData p in players)
        if (!p.isReady) return;

    Debug.Log("Alle bereit — Spiel wird gestartet!");
    if (IsHost)
        FindObjectsByType<GameStarter>(FindObjectsSortMode.None)[0]?.StartGame();
    }

    [Rpc(SendTo.Server)]
    public void SetPlayerNameServerRpc(string name, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;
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
    public void SetReadyServerRpc(bool ready, RpcParams rpcParams = default)
    {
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


    
    
    public NetworkList<PlayerData> GetPlayers() => players;

    public override void OnDestroy()
    {
        players?.Clear();
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }
}