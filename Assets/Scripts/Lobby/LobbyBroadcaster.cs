using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class LobbyBroadcaster : MonoBehaviour
{
    UdpClient udp;
    int gamePort;

    // broadcastPort wird vom LobbyClient gesetzt
    public static int ClientListenPort = 7778;

    public void StartBroadcast(int port)
    {
        gamePort = port;
        udp = new UdpClient();
        udp.EnableBroadcast = true;
        InvokeRepeating(nameof(SendBroadcast), 1f, 1f);
        Debug.Log($"Broadcast gestartet → Port {ClientListenPort}");
    }

    public void StopBroadcast()
    {
        CancelInvoke(nameof(SendBroadcast));
        if (udp != null)
        {
            udp.Close();
            udp = null;
        }
        Debug.Log("Broadcast gestoppt.");
    }

    void SendBroadcast()
    {
        string message = "LOBBY:" + gamePort;
        byte[] data = Encoding.UTF8.GetBytes(message);
        udp.Send(data, data.Length, new IPEndPoint(IPAddress.Broadcast, ClientListenPort));
    }
}