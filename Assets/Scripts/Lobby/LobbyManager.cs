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

        // Kurz warten bis NetworkManager State stabil ist
        StartCoroutine(InitDelayed());
    }

    System.Collections.IEnumerator InitDelayed()
    {
        yield return null;
        yield return null;

        if (NetworkManager.Singleton.IsHost)
        {
            createLobbyButton.SetActive(false);
            endHostButton.SetActive(true);
            lobbyClient.HideLobbyList();
        }
        else if (NetworkManager.Singleton.IsClient)
        {
            createLobbyButton.SetActive(false);
            endHostButton.SetActive(false);
            lobbyClient.HideLobbyList();
            lobbyClient.ShowConnectedUI();
        }
        else
        {
            createLobbyButton.SetActive(true);
            endHostButton.SetActive(false);
        }
    }

    void ResetAllPlayersReady()
    {
        if (LobbyPlayerManager.Instance == null) return;
        var players = LobbyPlayerManager.Instance.GetPlayers();
        for (int i = 0; i < players.Count; i++)
        {
            PlayerData data = players[i];
            data.isReady = false;
            players[i] = data;
        }
    }

    public void CreateLobby()
    {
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
        createLobbyButton.SetActive(false);
        endHostButton.SetActive(true);

        // Verzögert senden damit Host zuerst in players Liste ist
        StartCoroutine(SendHostDataDelayed());
    }

    System.Collections.IEnumerator SendHostDataDelayed()
    {
        yield return null;
        yield return null;
        LobbyUI_Players.Instance?.OnJoinedLobby();
        Debug.Log("Host Daten gesendet");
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