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

        if (nameInputField == null)
            nameInputField = GameObject.Find("NameInputField")?.GetComponent<TMP_InputField>();
        if (readyButton == null)
            readyButton = GameObject.Find("Button Bereit")?.GetComponent<Button>();
        if (playerListContainer == null)
            playerListContainer = GameObject.Find("PlayerListContainer")?.transform;
    }

    void Start()
    {
        Debug.Log($"[LobbyUI] Start – IsListening={NetworkManager.Singleton.IsListening}, IsConnectedClient={NetworkManager.Singleton.IsConnectedClient}, IsHost={NetworkManager.Singleton.IsHost}");
        Debug.Log($"[LobbyUI] readyButton={readyButton}, nameInputField={nameInputField}");

        nameInputField.onEndEdit.AddListener(OnNameChanged);
        readyButton.onClick.AddListener(ToggleReady);

        string savedName = PlayerPrefs.GetString("PlayerName", "");
        if (!string.IsNullOrEmpty(savedName))
            nameInputField.text = savedName;

        isReady = false;
        readyButton.GetComponentInChildren<TMP_Text>().text = "Not Ready";

        StartCoroutine(ResetReadyOnReturn());
    }

    private System.Collections.IEnumerator ResetReadyOnReturn()
    {
        yield return new WaitUntil(() =>
            NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsListening &&
            NetworkManager.Singleton.IsConnectedClient &&
            LobbyPlayerManager.Instance != null &&
            LobbyPlayerManager.Instance.IsSpawned);

        // Einen extra Frame warten damit AddConnectedPlayersDelayed fertig ist
        yield return null;
        yield return null;

        LobbyPlayerManager.Instance.SetReadyServerRpc(false);

        // Name und Auto neu senden nach Rückkehr
        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
            LobbyPlayerManager.Instance.SetPlayerNameServerRpc(name);

        CarSelector[] selectors = FindObjectsByType<CarSelector>(FindObjectsSortMode.None);
        string car = selectors.Length > 0 ? selectors[0].GetSelectedCar() : "Avendator";
        LobbyPlayerManager.Instance.SetSelectedCarServerRpc(car);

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
        string car = selectors.Length > 0 ? selectors[0].GetSelectedCar() : "Avendator";
        LobbyPlayerManager.Instance?.SetSelectedCarServerRpc(car);
    }

    void ToggleReady()
    {
        Debug.Log($"[ToggleReady] IsConnectedClient={NetworkManager.Singleton.IsConnectedClient}");
        
        if (!NetworkManager.Singleton.IsConnectedClient)
        {
            StartLocalLobby();
            return;
        }

        isReady = !isReady;
        readyButton.GetComponentInChildren<TMP_Text>().text = isReady ? "Ready" : "Not Ready";
        LobbyPlayerManager.Instance?.SetReadyServerRpc(isReady);
    }

    void StartLocalLobby()
    {
        Unity.Netcode.Transports.UTP.UnityTransport transport =
            NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();

        transport.SetConnectionData("127.0.0.1", 7777);
        NetworkManager.Singleton.StartHost();

        isReady = true;
        readyButton.GetComponentInChildren<TMP_Text>().text = "Ready";

        StartCoroutine(SendDataThenReady());
    }

    System.Collections.IEnumerator SendDataThenReady()
    {
        yield return null;
        yield return null;

        string name = nameInputField.text;
        if (!string.IsNullOrEmpty(name))
            LobbyPlayerManager.Instance?.SetPlayerNameServerRpc(name);

        CarSelector[] selectors = FindObjectsByType<CarSelector>(FindObjectsSortMode.None);
        string car = selectors.Length > 0 ? selectors[0].GetSelectedCar() : "Avendator";
        LobbyPlayerManager.Instance?.SetSelectedCarServerRpc(car);

        yield return null;
        yield return null;
        yield return null;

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
                texts[1].text = player.isReady ? "Ready" : "Not Ready";
            }
        }
    }

    public void ResetReadyOnly()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Not Ready";

        if (NetworkManager.Singleton.IsConnectedClient)
            LobbyPlayerManager.Instance?.SetReadyServerRpc(false);
    }

    public void ResetReady()
    {
        isReady = false;
        if (readyButton != null)
            readyButton.GetComponentInChildren<TMP_Text>().text = "Not Ready";

        if (playerListContainer != null)
            foreach (Transform child in playerListContainer)
                Destroy(child.gameObject);
    }
}