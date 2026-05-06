using System.Net.NetworkInformation;
using System.Net.Sockets;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class ManualConnectManager : MonoBehaviour
{
    [Header("Host-Ansicht: eigene IP")]
    [SerializeField] private GameObject ownIPGroup;
    [SerializeField] private TextMeshProUGUI ownIPText;

    [Header("Client-Ansicht: manuelle Verbindung")]
    [SerializeField] private GameObject connectGroup;
    [SerializeField] private IPInputHandler ipInputHandler;
    [SerializeField] private Button connectButton;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Einstellungen")]
    [SerializeField] private ushort port = 7777;
    [SerializeField] private float connectTimeoutSeconds = 5f;

    private Coroutine _timeoutCoroutine;

    private void Start()
    {
        connectButton.onClick.AddListener(TryConnect);
        RefreshVisibility();
    }

    private void OnEnable()
    {
        NetworkManager.Singleton.OnServerStarted            += RefreshVisibility;
        NetworkManager.Singleton.OnServerStopped            += OnServerStopped;
        NetworkManager.Singleton.OnClientConnectedCallback  += OnClientStateChanged;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientStateChanged;
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnServerStarted            -= RefreshVisibility;
        NetworkManager.Singleton.OnServerStopped            -= OnServerStopped;
        NetworkManager.Singleton.OnClientConnectedCallback  -= OnClientStateChanged;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientStateChanged;
    }

    private void OnServerStopped(bool _) => StartCoroutine(DelayedRefresh());
    private void OnClientStateChanged(ulong _) => RefreshVisibility();

    private System.Collections.IEnumerator DelayedRefresh()
    {
        yield return null;
        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        bool isHost      = NetworkManager.Singleton.IsHost;
        bool isConnected = NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsServer;
        bool isIdle      = !isConnected;

        if (ownIPGroup  != null) ownIPGroup.SetActive(isHost);
        if (isHost && ownIPText != null)
            ownIPText.text = "Deine IP:  " + GetLocalIPv4();

        if (connectGroup != null) connectGroup.SetActive(isIdle);
        if (isIdle) SetStatus(string.Empty, Color.white);
    }

    private void TryConnect()
    {
        string ip = ipInputHandler.GetValidIP();

        if (ip == null)
        {
            SetStatus("Ungültige IP – bitte vollständig eingeben.", Color.red);
            return;
        }

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(ip, port);
        NetworkManager.Singleton.StartClient();

        SetStatus($"Verbinde mit  {ip}:{port} ...", Color.yellow);
        connectButton.interactable = false;

        NetworkManager.Singleton.OnClientConnectedCallback  += OnConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnFailed;

        _timeoutCoroutine = StartCoroutine(ConnectionTimeout());
    }

    private System.Collections.IEnumerator ConnectionTimeout()
    {
        yield return new WaitForSeconds(connectTimeoutSeconds);

        if (!NetworkManager.Singleton.IsConnectedClient)
        {
            NetworkManager.Singleton.Shutdown();
            SetStatus("Verbindung fehlgeschlagen.", Color.red);
            connectButton.interactable = true;
            Cleanup();
        }
    }

    private void CancelTimeout()
    {
        if (_timeoutCoroutine != null)
        {
            StopCoroutine(_timeoutCoroutine);
            _timeoutCoroutine = null;
        }
    }

    private void OnConnected(ulong _)
    {
        CancelTimeout();
        SetStatus("Verbunden ✓", Color.green);
        connectButton.interactable = true;
        Cleanup();
        RefreshVisibility();
    }

    private void OnFailed(ulong _)
    {
        CancelTimeout();
        SetStatus("Verbindung fehlgeschlagen.", Color.red);
        connectButton.interactable = true;
        Cleanup();
    }

    private void Cleanup()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnClientConnectedCallback  -= OnConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnFailed;
    }

    private void SetStatus(string msg, Color color)
    {
        if (statusText == null) return;
        statusText.text  = msg;
        statusText.color = color;
    }

    public static string GetLocalIPv4()
    {
        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up) continue;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                foreach (var addr in ni.GetIPProperties().UnicastAddresses)
                    if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                        return addr.Address.ToString();
            }
        }
        catch { }
        return "Unbekannt";
    }

    private void OnDestroy() => Cleanup();
}