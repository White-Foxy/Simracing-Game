using UnityEngine;
using TMPro;

public class RaceUI : MonoBehaviour
{
    public static RaceUI Instance;

    public TMP_Text lastTimeText;   // LastTime_Text
    public GameObject endPanel;     // EndPanel

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);

        if (endPanel != null)
            endPanel.SetActive(false);
    }

    public void ShowLastTimeCountdown(float duration)
    {
        if (lastTimeText != null)
        {
            lastTimeText.gameObject.SetActive(true);
            lastTimeText.text = $"Verbleibende Zeit: {Mathf.CeilToInt(duration)}s";
        }
    }

    public void UpdateLastTimeCountdown(int secondsLeft)
    {
        if (lastTimeText != null)
            lastTimeText.text = $"Verbleibende Zeit: {secondsLeft}s";
    }

    public void ShowEndPanel()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);

        if (endPanel != null)
            endPanel.SetActive(true);
    }
}