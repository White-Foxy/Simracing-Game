using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Net;
using System.Net.Sockets;

public class LobbyManager : MonoBehaviour
{
    public LobbyBroadcaster broadcaster;
    LobbyClient lobbyClient;

    void Start()
    {
        lobbyClient = GetComponent<LobbyClient>();
    }

    public void CreateLobby()
    {
        int port = GetFreePort();

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("0.0.0.0", (ushort)port);

        NetworkManager.Singleton.StartHost();

        Debug.Log("Lobby erstellt auf Port: " + port);

        broadcaster.StartBroadcast(port);

        // Liste verstecken wenn man Host ist
        lobbyClient.HideLobbyList();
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

        // Liste wieder anzeigen
        lobbyClient.ShowLobbyList();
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