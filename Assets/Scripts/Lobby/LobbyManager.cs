using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Net;
using System.Net.Sockets;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    public LobbyBroadcaster broadcaster;
    public GameObject createLobbyButton;  // "Lobby erstellen" Button
    public GameObject endHostButton;      // "end Host" Button
    LobbyClient lobbyClient;

    void Start()
    {
        lobbyClient = GetComponent<LobbyClient>();

        // Start-Zustand
        createLobbyButton.SetActive(true);
        endHostButton.SetActive(false);
    }

    public void CreateLobby()
    {
        // Blockieren wenn man bereits Client ist
        if (NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsHost)
        {
            Debug.LogWarning("Du bist bereits einer Lobby beigetreten!");
            return;
        }

        int port = GetFreePort();

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("0.0.0.0", (ushort)port);

        NetworkManager.Singleton.StartHost();

        Debug.Log("Lobby erstellt auf Port: " + port);

        broadcaster.StartBroadcast(port);

        lobbyClient.HideLobbyList();

        LobbyUI_Players.Instance?.OnJoinedLobby();

        // Buttons tauschen
        createLobbyButton.SetActive(false);
        endHostButton.SetActive(true);
    }

    public void CloseLobby()
    {
        if (!NetworkManager.Singleton.IsHost)
        {
            Debug.LogWarning("Nur der Host kann die Lobby beenden!");
            return;
        }

        broadcaster.StopBroadcast();
        NetworkManager.Singleton.Shutdown();
        Debug.Log("Lobby beendet.");

        lobbyClient.ShowLobbyList();
        LobbyUI_Players.Instance?.ResetReady();

        // Buttons tauschen
        createLobbyButton.SetActive(true);
        endHostButton.SetActive(false);
    }

    int GetFreePort()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}