using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RaceUI : MonoBehaviour
{
    public static RaceUI Instance;

    public TMP_Text lastTimeText;
    public GameObject endPanel;
    public Transform resultListContainer;
    public GameObject resultEntryPrefab;
    public Button lobbyButton;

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
        if (lobbyButton != null)
            lobbyButton.gameObject.SetActive(false);
        if (resultListContainer != null)
            resultListContainer.gameObject.SetActive(false); // neu

        if (lobbyButton != null)
            lobbyButton.onClick.AddListener(() =>
                FindObjectsByType<TrackManager>(FindObjectsSortMode.None)[0]?.ReturnToLobby());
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

    public void ShowEndPanelWithoutResults()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);
        if (endPanel != null)
            endPanel.SetActive(true);
        if (resultListContainer != null)
            resultListContainer.gameObject.SetActive(false); // neu
    }

    public void ShowEndPanel()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);
        if (endPanel != null)
            endPanel.SetActive(true);
        if (resultListContainer != null)
            resultListContainer.gameObject.SetActive(true); // neu
    }

    public void AddResultEntry(int place, string playerName, float time)
    {
        if (resultListContainer == null || resultEntryPrefab == null) return;

        GameObject entry = Instantiate(resultEntryPrefab, resultListContainer);
        TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();
        texts[0].text = place + ".";
        texts[1].text = playerName;
        texts[2].text = FormatTime(time);
    }

    public void ShowLobbyButton()
    {
        if (lobbyButton != null)
            lobbyButton.gameObject.SetActive(true);
    }

    string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        int ms = (int)((time * 1000f) % 1000f);
        return $"{minutes:00}:{seconds:00}.{ms:000}";
    }
}