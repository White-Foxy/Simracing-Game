using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class GameStarter : NetworkBehaviour
{
    public CarSelector carSelector;

    public void StartGame()
    {
        if (!IsHost)
        {
            Debug.LogWarning("Nur der Host kann das Spiel starten!");
            return;
        }

        string selectedCar = carSelector.GetSelectedCar();
        PlayerPrefs.SetString("SelectedCar", selectedCar);

        string selectedMap = MapManager.Instance.GetSelectedSceneName();
        StartGameServerRpc(selectedMap);
    }

    [ServerRpc]
    void StartGameServerRpc(string mapName)
    {
        NotifyClientsClientRpc(mapName);
        NetworkManager.Singleton.SceneManager.LoadScene("Loadingscreen", LoadSceneMode.Single);
    }

    [ClientRpc]
    void NotifyClientsClientRpc(string mapName)
    {
        PlayerPrefs.SetString("SelectedMap", mapName);
        Debug.Log($"Lade Map: {mapName} mit Auto: {PlayerPrefs.GetString("SelectedCar")}");
    }
}