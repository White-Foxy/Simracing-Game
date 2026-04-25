using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.Netcode;

public class RaceUI : MonoBehaviour
{
    public static RaceUI Instance;

    public TMP_Text lastTimeText;
    public TMP_Text lapText;
    public GameObject endPanel;
    public Transform resultListContainer;
    public GameObject resultEntryPrefab;
    public Button lobbyButton;
    public Button returnToLobbyButton;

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
            resultListContainer.gameObject.SetActive(false);

        if (lobbyButton != null)
            lobbyButton.onClick.AddListener(OnLobbyButtonClicked);

        if (returnToLobbyButton != null)
        {
            bool solo = NetworkManager.Singleton.ConnectedClientsIds.Count <= 1;
            returnToLobbyButton.gameObject.SetActive(solo);
            returnToLobbyButton.onClick.AddListener(() =>
            {
                TrackManager[] managers = FindObjectsByType<TrackManager>(FindObjectsSortMode.None);
                if (managers.Length > 0)
                    managers[0].ReturnToLobby();
            });
        }
    }

    void OnLobbyButtonClicked()
    {
        TrackManager[] managers = FindObjectsByType<TrackManager>(FindObjectsSortMode.None);
        if (managers.Length > 0)
            managers[0].ReturnToLobby();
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

    public void UpdateLapDisplay(int currentLap, int totalLaps)
    {
        if (lapText != null)
            lapText.text = $"Lap: {currentLap}/{totalLaps}";
    }

    public void ShowEndPanelWithoutResults()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);
        if (endPanel != null)
            endPanel.SetActive(true);
        if (resultListContainer != null)
            resultListContainer.gameObject.SetActive(false);
    }

    public void ShowEndPanel()
    {
        if (lastTimeText != null)
            lastTimeText.gameObject.SetActive(false);
        if (endPanel != null)
            endPanel.SetActive(true);
        if (resultListContainer != null)
            resultListContainer.gameObject.SetActive(true);

        // Ergebnisse aus RaceResultManager laden
        if (RaceResultManager.Instance == null) return;

        var results = RaceResultManager.Instance.GetResults();
        for (int i = 0; i < results.Count; i++)
            AddResultEntry(i + 1, results[i].playerName, results[i].time);
    }

    public void AddResultEntry(int place, string playerName, float time)
    {
        if (resultListContainer == null || resultEntryPrefab == null) return;

        // Alte Eintraege loeschen bevor neue hinzugefuegt werden
        foreach (Transform child in resultListContainer)
            Destroy(child.gameObject);

        GameObject entry = Instantiate(resultEntryPrefab, resultListContainer);
        TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();
        if (texts.Length >= 3)
        {
            texts[0].text = place + ".";
            texts[1].text = playerName;
            texts[2].text = FormatTime(time);
        }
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