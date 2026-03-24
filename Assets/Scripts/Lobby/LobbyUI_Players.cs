using UnityEngine;
using Unity.Netcode;
using TMPro;
using UnityEngine.UI;

public class LobbyUI_Players : MonoBehaviour
{
    public static LobbyUI_Players Instance;

    public TMP_InputField nameInputField;
    public Transform playerListContainer;
    public GameObject playerEntryPrefab;
    public Button readyButton;

    bool isReady = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        nameInputField.onEndEdit.AddListener(OnNameChanged);
        readyButton.onClick.AddListener(ToggleReady);

        // Gespeicherten Namen laden
        string savedName = PlayerPrefs.GetString("PlayerName", "");
        if (!string.IsNullOrEmpty(savedName))
            nameInputField.text = savedName;
    }

    void OnNameChanged(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        PlayerPrefs.SetString("PlayerName", name);

        if (LobbyPlayerManager.Instance != null && NetworkManager.Singleton.IsConnectedClient)
            LobbyPlayerManager.Instance.SetPlayerNameServerRpc(name);
    }

    // Wird aufgerufen sobald man der Lobby beigetreten ist
    public void OnJoinedLobby()
    {
        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
            LobbyPlayerManager.Instance?.SetPlayerNameServerRpc(name);
    }

    void ToggleReady()
    {
        isReady = !isReady;
        readyButton.GetComponentInChildren<TMP_Text>().text = isReady ? "Bereit" : "Nicht bereit";
        LobbyPlayerManager.Instance?.SetReadyServerRpc(isReady);
    }

    public void UpdatePlayerList()
    {
        foreach (Transform child in playerListContainer)
            Destroy(child.gameObject);

        foreach (PlayerData player in LobbyPlayerManager.Instance.GetPlayers())
        {
            GameObject entry = Instantiate(playerEntryPrefab, playerListContainer);
            TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();
            texts[0].text = player.playerName.ToString();
            texts[1].text = player.isReady ? "Bereit" : "Nicht bereit";
        }
    }
}