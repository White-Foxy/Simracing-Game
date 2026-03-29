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

        // Ready Button zuruecksetzen
        isReady = false;
        readyButton.GetComponentInChildren<TMP_Text>().text = "Nicht bereit";

        // Liste sofort aufbauen falls Spieler bereits vorhanden (z.B. nach Rückkehr)
        StartCoroutine(RefreshDelayed());
    }

    System.Collections.IEnumerator RefreshDelayed()
    {
        yield return null;
        yield return null;
        UpdatePlayerList();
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
        yield return null;
        yield return null;

        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
            LobbyPlayerManager.Instance?.SetPlayerNameServerRpc(name);

        CarSelector[] selectors = FindObjectsByType<CarSelector>(FindObjectsSortMode.None);
        string car = selectors.Length > 0 ? selectors[0].GetSelectedCar() : "Aventador";
        Debug.Log("Sende Auto: " + car);
        LobbyPlayerManager.Instance?.SetSelectedCarServerRpc(car);
    }

    void ToggleReady()
    {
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
        Unity.Netcode.Transports.UTP.UnityTransport transport =
            NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();

        transport.SetConnectionData("127.0.0.1", 7777);
        NetworkManager.Singleton.StartHost();

        Debug.Log("Lokale Lobby gestartet auf 127.0.0.1:7777");

        isReady = true;
        readyButton.GetComponentInChildren<TMP_Text>().text = "Bereit";

        // Alles in einem Coroutine damit Reihenfolge stimmt
        StartCoroutine(SendDataThenReady());
    }

    System.Collections.IEnumerator SendDataThenReady()
    {
        yield return null;
        yield return null;

        // Zuerst Name und Auto senden
        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
            LobbyPlayerManager.Instance?.SetPlayerNameServerRpc(name);

        CarSelector[] selectors = FindObjectsByType<CarSelector>(FindObjectsSortMode.None);
        string car = selectors.Length > 0 ? selectors[0].GetSelectedCar() : "Avendator";
        LobbyPlayerManager.Instance?.SetSelectedCarServerRpc(car);

        yield return null;
        yield return null;
        yield return null;

        // Dann erst Ready senden
        LobbyPlayerManager.Instance?.SetReadyServerRpc(true);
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
            if (texts.Length >= 2)
            {
                texts[0].text = player.playerName.ToString();
                texts[1].text = player.isReady ? "Bereit" : "Nicht bereit";
            }
        }
    }

    // Nur Ready-Status zuruecksetzen — wird nach Rennende aufgerufen
    public void ResetReadyOnly()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Nicht bereit";
    }

    // Alles zuruecksetzen — wird beim manuellen Beenden der Lobby aufgerufen
    public void ResetReady()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Nicht bereit";

        if (playerListContainer != null)
            foreach (Transform child in playerListContainer)
                Destroy(child.gameObject);
    }
}