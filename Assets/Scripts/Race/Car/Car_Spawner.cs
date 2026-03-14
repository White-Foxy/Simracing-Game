using UnityEngine;
using Mirror;

public class PlayerSpawner : NetworkManager
{
    public Transform[] spawnPoints;

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        int playerIndex = numPlayers;

        Transform start = spawnPoints[playerIndex % spawnPoints.Length];

        GameObject player = Instantiate(playerPrefab, start.position, start.rotation);

        NetworkServer.AddPlayerForConnection(conn, player);
    }
}