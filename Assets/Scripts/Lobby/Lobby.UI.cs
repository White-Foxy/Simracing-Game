using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    public GameStarter gameStarter;

    public void StartGame()
    {
        gameStarter.StartGame();
    }
}