using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingScreenPercent : MonoBehaviour
{
    public TextMeshProUGUI percentText;

    void Start()
    {
        StartCoroutine(LoadRaceMap());
    }

    IEnumerator LoadRaceMap()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync("RaceScene1");
        load.allowSceneActivation = false;

        while (load.progress < 0.9f)
        {
            float percent = load.progress / 0.9f * 100f;
            percentText.text = Mathf.RoundToInt(percent) + " %";
            yield return null;
        }

        percentText.text = "100 %";
        load.allowSceneActivation = true;
    }
}
