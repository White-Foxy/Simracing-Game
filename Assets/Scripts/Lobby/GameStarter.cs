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

        // Direkt aus PlayerPrefs lesen – zuverlässiger als NetworkVariable
        int mapIndex = PlayerPrefs.GetInt("LastSelectedMapIndex", 0);
        string selectedMap = MapManager.Instance.maps[mapIndex].sceneName;

        Debug.Log($"Starte mit Map: {selectedMap} (Index {mapIndex})");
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