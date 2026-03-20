using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Net;
using System.Net.Sockets;

public class LobbyManager : MonoBehaviour
{
    public LobbyBroadcaster broadcaster;

    public void CreateLobby()
    {
        int port = GetFreePort();

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData("0.0.0.0", (ushort)port);

        NetworkManager.Singleton.StartHost();

        Debug.Log("Lobby erstellt auf Port: " + port);

        broadcaster.StartBroadcast(port);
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