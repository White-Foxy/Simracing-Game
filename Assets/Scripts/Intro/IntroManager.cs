using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    public TMP_Text disclaimerText;
    public TMP_Text titleText;

    void Start()
    {
        disclaimerText.gameObject.SetActive(false);
        titleText.gameObject.SetActive(false);
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        disclaimerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(5f);
        disclaimerText.gameObject.SetActive(false);

        titleText.gameObject.SetActive(true);
        yield return new WaitForSeconds(5f);

        SceneManager.LoadScene("Lobby2D");
    }
}