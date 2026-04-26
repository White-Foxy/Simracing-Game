using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using TMPro;
using UnityEngine.UI;

public class LobbyClient : MonoBehaviour
{
    UdpClient udp;
    public List<string> lobbies = new List<string>();
    public GameObject connectedPanel;
    public Transform lobbyListContainer;
    public GameObject lobbyButtonPrefab;
    public TMP_Text noLobbiesText;
    public GameObject createLobbyButton;
    private bool _isConnectedToLobby = false;

    void Awake()
    {
        if (connectedPanel == null)
            connectedPanel = GameObject.Find("ConnectedPanel");
        if (lobbyListContainer == null)
            lobbyListContainer = GameObject.Find("LobbyListContainer")?.transform;
        if (noLobbiesText == null)
            noLobbiesText = GameObject.Find("NoLobbiesText")?.GetComponent<TMPro.TMP_Text>();
        if (createLobbyButton == null)
            createLobbyButton = GameObject.Find("CreateLobbyButton");
    }

    void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;
        NetworkManager.Singleton.OnClientConnectedCallback += OnConnectedSuccessfully;

        if (noLobbiesText != null)
            noLobbiesText.gameObject.SetActive(true);

        if (lobbyListContainer != null)
            lobbyListContainer.gameObject.SetActive(true);

        try
        {
            udp = new UdpClient();
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7778));
            udp.EnableBroadcast = true;
            udp.BeginReceive(Receive, null);
            Debug.Log("LobbyClient lauscht auf Port 7778");
        }
        catch (SocketException e)
        {
            Debug.LogError("UDP Fehler: " + e.Message);
        }
    }

    private void OnConnectedSuccessfully(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId)
            _isConnectedToLobby = true;
    }


    private void OnDisconnected(ulong clientId)
    {
        // Nur für Clients (nicht Host) und nur wenn wir selbst disconnected werden
        if (NetworkManager.Singleton.IsHost) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;
        if (!_isConnectedToLobby) return;

        Debug.Log("Host hat Lobby geschlossen – kehre zur Lobby-Liste zurück.");

        // Nach dem Disconnect einen Frame warten damit NGO vollständig heruntergefahren ist
        StartCoroutine(UnlockUIDelayed());
        HideConnectedUI();
        ShowLobbyList();

        if (LobbyUI_Players.Instance != null)
            LobbyUI_Players.Instance.ResetReady();

        if (createLobbyButton != null)
            createLobbyButton.SetActive(true);

        MapSelector mapSelector = FindObjectsByType<MapSelector>(FindObjectsSortMode.None)[0];
        if (mapSelector != null)
        {
            // Nach dem Disconnect einen Frame warten damit NGO vollständig heruntergefahren ist
            StartCoroutine(UnlockUIDelayed());
            mapSelector.ForceUpdateUI();
        }
    }

    private System.Collections.IEnumerator UnlockUIDelayed()
    {
        yield return null;
        yield return null;

        MapSelector[] selectors = FindObjectsByType<MapSelector>(FindObjectsSortMode.None);
        if (selectors.Length > 0)
            selectors[0].ForceUpdateUI();
    }

    void Receive(System.IAsyncResult ar)
    {
        try
        {
            if (udp == null) return;

            IPEndPoint ep = new IPEndPoint(IPAddress.Any, 7778);
            byte[] data = udp.EndReceive(ar, ref ep);
            string msg = Encoding.UTF8.GetString(data);

            if (msg.StartsWith("LOBBY:"))
            {
                string port = msg.Split(':')[1];
                string entry = ep.Address.ToString() + ":" + port;

                if (!lobbies.Contains(entry))
                {
                    lobbies.Add(entry);
                    Debug.Log("Lobby gefunden: " + entry);
                    UnityMainThreadDispatcher.Enqueue(() => UpdateLobbyList());
                }
            }

            udp.BeginReceive(Receive, null);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Receive Fehler: " + e.Message);
        }
    }

    void UpdateLobbyList()
    {
        if (lobbyListContainer == null || lobbyButtonPrefab == null || noLobbiesText == null)
        {
            Debug.LogError("LobbyClient: Fehlende Referenzen im Inspector!");
            return;
        }

        foreach (Transform child in lobbyListContainer)
            Destroy(child.gameObject);

        if (lobbies.Count == 0)
        {
            noLobbiesText.gameObject.SetActive(true);
            return;
        }

        noLobbiesText.gameObject.SetActive(false);

        foreach (string lobby in lobbies)
        {
            string port = lobby.Split(':')[1];

            GameObject btn = Instantiate(lobbyButtonPrefab, lobbyListContainer);
            btn.GetComponentInChildren<TMP_Text>().text = "Lobby " + port;

            string capturedLobby = lobby;
            btn.GetComponent<Button>().onClick.AddListener(() => JoinLobby(capturedLobby));
        }
    }

    void OnConnectedToLobby(ulong clientId)
    {
    if (clientId == NetworkManager.Singleton.LocalClientId)
        {
        LobbyUI_Players.Instance?.OnJoinedLobby();
        NetworkManager.Singleton.OnClientConnectedCallback -= OnConnectedToLobby;
        }
    }

    void JoinLobby(string lobby)
    {
        if (NetworkManager.Singleton.IsHost)
        {
            Debug.LogWarning("Du bist bereits Host!");
            return;
        }

        string[] parts = lobby.Split(':');
        string ip = parts[0];

        if (!ushort.TryParse(parts[1], out ushort port))
        {
            Debug.LogWarning("Ungültiger Port: " + parts[1]);
            return;
        }

        Debug.Log($"Verbinde mit Lobby: IP={ip}, Port={port}");

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(ip, port);
        NetworkManager.Singleton.StartClient();

        HideLobbyList();
        ShowConnectedUI();

        // Lobby erstellen Button verstecken
        if (createLobbyButton != null)
            createLobbyButton.SetActive(false);
        
        NetworkManager.Singleton.OnClientConnectedCallback += OnConnectedToLobby;
    }

  

    public void ShowConnectedUI()
    {
        if (connectedPanel != null)
            connectedPanel.SetActive(true);
    }

    public void HideConnectedUI()
    {
        if (connectedPanel != null)
            connectedPanel.SetActive(false);
    }

    public void Leavelobby()
    {
       NetworkManager.Singleton.Shutdown();
       Debug.Log("Lobby verlassen.");

        HideConnectedUI();
        ShowLobbyList();

        if (LobbyUI_Players.Instance != null)
        LobbyUI_Players.Instance.ResetReady();

        if (createLobbyButton != null)
        createLobbyButton.SetActive(true);
    }

    public void HideLobbyList()
    {
        if (lobbyListContainer != null)
            lobbyListContainer.gameObject.SetActive(false);

        if (noLobbiesText != null)
            noLobbiesText.gameObject.SetActive(false);
    }

    public void ShowLobbyList()
    {
        lobbies.Clear();

        if (lobbyListContainer != null)
            lobbyListContainer.gameObject.SetActive(true);

        if (noLobbiesText != null)
        {
            noLobbiesText.gameObject.SetActive(true);
            noLobbiesText.text = "Keine Lobbies gefunden";
        }

        UpdateLobbyList();
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
            NetworkManager.Singleton.OnClientConnectedCallback -= OnConnectedSuccessfully;
        }

        if (udp != null)
        {
            udp.Close();
            udp = null;
        }
    }
}