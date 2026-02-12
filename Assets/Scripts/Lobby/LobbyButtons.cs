using Mirror;
using UnityEngine;

public class LobbyButtons : MonoBehaviour
{
    public void CreateLobby()
    {
        NetworkManager.singleton.StartHost();
    }

    public void JoinLobby()
    {
        NetworkManager.singleton.StartClient();
    }
}
