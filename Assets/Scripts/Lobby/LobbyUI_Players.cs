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

    public void OnJoinedLobby()
    {
    StartCoroutine(SendPlayerDataDelayed());
    }

    System.Collections.IEnumerator SendPlayerDataDelayed()
    {
        // 2 Frames warten, damit alle LobbyPlayer-Instanzen erstellt und verbunden sind
        yield return null;
        yield return null;

        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
        {
            LobbyPlayerManager.Instance?.SetPlayerNameServerRpc(name);
        }

        string car = FindObjectsByType<CarSelector>(FindObjectsSortMode.None)[0]?.GetSelectedCar() ?? "Aventador";
        Debug.Log("Sende Auto: " + car);
        LobbyPlayerManager.Instance?.SetSelectedCarServerRpc(car);

        Debug.Log("Auto gesendet: " + car);
    }

   void ToggleReady()
    {
        // Wenn nicht in einer Lobby → automatisch lokale Lobby starten
        if (!NetworkManager.Singleton.IsConnectedClient)
        {
            StartLocalLobby();
            return;
        }

        isReady = !isReady;
        readyButton.GetComponentInChildren<TMP_Text>().text = isReady ? "Bereit" : "Nicht bereit";
        LobbyPlayerManager.Instance?.SetReadyServerRpc(isReady);
    }

    void StartLocalLobby()
    {
        // Lokale Lobby mit Loopback-Adresse starten
        Unity.Netcode.Transports.UTP.UnityTransport transport =
            NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();

        transport.SetConnectionData("127.0.0.1", 7777);
        NetworkManager.Singleton.StartHost();

        Debug.Log("Lokale Lobby gestartet auf 127.0.0.1:7777");

        // Daten senden
        LobbyUI_Players.Instance?.OnJoinedLobby();

        // Direkt bereit setzen
        isReady = true;
        readyButton.GetComponentInChildren<TMP_Text>().text = "Bereit";
        LobbyPlayerManager.Instance?.SetReadyServerRpc(true);
    }

    public void ResetReady()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Nicht bereit";

        foreach (Transform child in playerListContainer)
            Destroy(child.gameObject);
    }

    public void UpdatePlayerList()
    {
        if (playerListContainer == null) return;

        foreach (Transform child in playerListContainer)
            Destroy(child.gameObject);

        if (LobbyPlayerManager.Instance == null) return;

        foreach (PlayerData player in LobbyPlayerManager.Instance.GetPlayers())
            {
            if (playerEntryPrefab == null || playerListContainer == null) return;
                GameObject entry = Instantiate(playerEntryPrefab, playerListContainer);
                TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();
                texts[0].text = player.playerName.ToString();
                texts[1].text = player.isReady ? "Bereit" : "Nicht bereit";
            }
    }

    public void ResetReadyOnly()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Nicht bereit";
    }
}