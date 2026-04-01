using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Unity.Netcode;

public class LoadingScreenPercent : MonoBehaviour
{
    public TextMeshProUGUI percentText;

    void Start()
    {
        StartCoroutine(ShowProgress());
    }

    IEnumerator ShowProgress()
    {
        float timer = 0f;
        float duration = 10f; // Loading Screen Dauer

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float percent = timer / duration * 100f;
            percentText.text = Mathf.RoundToInt(percent) + " %";
            yield return null;
        }

        percentText.text = "100 %";
    }
}