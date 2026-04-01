using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using System.Collections;

public class LoadingScreenManager : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsHost)
            StartCoroutine(LoadMap());
    }

    IEnumerator LoadMap()
    {
        yield return new WaitForSeconds(10f); // Loading Screen Zeit

        string map = PlayerPrefs.GetString("SelectedMap", "Forest");
        NetworkManager.Singleton.SceneManager.LoadScene(map, LoadSceneMode.Single);
    }
}