using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class MapManager : NetworkBehaviour
{
    public static MapManager Instance;

    [System.Serializable]
    public class MapOption
    {
        public string displayName;
        public string sceneName;
    }

    public MapOption[] maps;

    public NetworkVariable<int> _selectedIndex = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private int _offlineIndex = 0;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    bool IsNetworked => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    // Gibt zurück ob der lokale Spieler die Map wechseln darf
    public bool CanSelectMap()
    {
        if (!IsNetworked) return true; // Offline / Solo → immer erlaubt
        return IsHost;                 // Online → nur Host
    }

    // Von UI-Buttons aufrufen mit dem Index der Map
    public void SelectMap(int index)
    {
        if (!CanSelectMap()) return;
        if (index < 0 || index >= maps.Length) return;

        // Immer in PlayerPrefs sichern als Backup
        PlayerPrefs.SetInt("LastSelectedMapIndex", index);
        PlayerPrefs.Save();

        if (IsNetworked && IsServer)
            _selectedIndex.Value = index;
        else
            _offlineIndex = index;
    }

    public int GetSelectedIndex() => IsNetworked ? _selectedIndex.Value : _offlineIndex;
    public string GetSelectedDisplayName() => maps[GetSelectedIndex()].displayName;
    public string GetSelectedSceneName() => maps[GetSelectedIndex()].sceneName;

    // Vom Host aufrufen wenn das Rennen startet
    public void LoadSelectedMap()
    {
        if (IsNetworked)
        {
            if (!IsServer) return;
            NetworkManager.Singleton.SceneManager.LoadScene(GetSelectedSceneName(), LoadSceneMode.Single);
        }
        else
        {
            SceneManager.LoadScene(GetSelectedSceneName());
        }
    }

    public NetworkVariable<int> SelectedLaps = new NetworkVariable<int>(
        3,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public void SetLaps(int laps)
    {
        if (!CanSelectMap()) return;
        laps = Mathf.Clamp(laps, 1, 20);
    
        if (IsNetworked && IsServer && IsSpawned)
            SelectedLaps.Value = laps;
        else if (!IsNetworked)
            SelectedLaps.Value = laps;
    }

    public int GetSelectedLaps() => SelectedLaps.Value;

}