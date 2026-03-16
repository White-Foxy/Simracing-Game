using UnityEngine;
using Mirror;
using Telepathy;

public class CustomNetworkManager : NetworkManager
{
    TelepathyTransport transportLayer;

    public override void Awake()
    {
        base.Awake();
        transportLayer = GetComponent<TelepathyTransport>();
    }

    public void StartHostRandomPort()
    {
        ushort randomPort = (ushort)Random.Range(20000, 40000);

        transportLayer.port = randomPort;

        StartHost();

        Debug.Log("Host gestartet auf Port: " + randomPort);
    }

    public void JoinServer(string ip, int port)
    {
        transportLayer.port = (ushort)port;

        networkAddress = ip;

        StartClient();
    }
}