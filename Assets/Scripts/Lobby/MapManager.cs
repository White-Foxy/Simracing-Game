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

    public NetworkVariable<int> SelectedLaps = new NetworkVariable<int>(
        3,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private int _offlineIndex = 0;
    private int _offlineLaps = 3; // ← Fallback wie bei Map

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        // _offlineLaps in NetworkVariable übertragen wenn Host startet
        if (IsServer)
        {
            SelectedLaps.Value = _offlineLaps;
            _selectedIndex.Value = _offlineIndex;
        }
    
    }

    bool IsNetworked => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    public bool CanSelectMap()
    {
        if (!IsNetworked) return true;
        return IsHost;
    }

    public void SelectMap(int index)
    {
        if (!CanSelectMap()) return;
        if (index < 0 || index >= maps.Length) return;

        PlayerPrefs.SetInt("LastSelectedMapIndex", index);
        PlayerPrefs.Save();

        if (IsNetworked && IsServer)
            _selectedIndex.Value = index;
        else
            _offlineIndex = index;
    }

    public void SetLaps(int laps)
    {
        if (!CanSelectMap()) return;
        laps = Mathf.Clamp(laps, 1, 20);

        if (IsNetworked && IsServer && IsSpawned)
            SelectedLaps.Value = laps;
        else
            _offlineLaps = laps; // ← kein NetworkVariable schreiben offline
    }

    public int GetSelectedIndex() => IsNetworked ? _selectedIndex.Value : _offlineIndex;
    public int GetSelectedLaps() => (IsNetworked && IsSpawned) ? SelectedLaps.Value : _offlineLaps;
    public string GetSelectedDisplayName() => maps[GetSelectedIndex()].displayName;
    public string GetSelectedSceneName() => maps[GetSelectedIndex()].sceneName;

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
}