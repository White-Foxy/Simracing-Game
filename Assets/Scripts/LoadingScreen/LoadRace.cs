using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(LoadRace());
    }

    IEnumerator LoadRace()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync("TestMultiplayer");

        while (!load.isDone)
        {
            // hier später Ladebalken setzen
            yield return null;
        }
    }
}
