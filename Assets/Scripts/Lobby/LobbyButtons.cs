using Mirror;
using UnityEngine;

public class LobbyButtons : MonoBehaviour
{

    public void JoinLobby()
    {
        NetworkManager.singleton.StartClient();
    }
}
