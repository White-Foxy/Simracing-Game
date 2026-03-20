using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class LobbyBroadcaster : MonoBehaviour
{
    UdpClient udp;
    int broadcastPort = 7777;
    int gamePort;

    public void StartBroadcast(int port)
    {
        gamePort = port;

        udp = new UdpClient();
        udp.EnableBroadcast = true;

        InvokeRepeating(nameof(SendBroadcast), 1f, 1f);
    }

    void SendBroadcast()
    {
        string message = "LOBBY:" + gamePort;
        byte[] data = Encoding.UTF8.GetBytes(message);

        udp.Send(data, data.Length, new IPEndPoint(IPAddress.Broadcast, broadcastPort));
    }
}