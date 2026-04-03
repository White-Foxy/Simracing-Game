using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class MapSelector : NetworkBehaviour
{
    [Header("Map Buttons")]
    public Button forestButton;
    public Button cityButton;

    [Header("Farben")]
    public Color selectedColor = new Color(1f, 0.5f, 0f);
    public Color defaultColor = Color.white;

    private const string PrefKey = "LastSelectedMapIndex";
    private bool _userHasSelected = false;

    void Start()
    {
        forestButton.onClick.AddListener(() => OnUserSelectMap(0));
        cityButton.onClick.AddListener(() => OnUserSelectMap(1));

        // Gespeicherte Map sofort setzen bevor Netzwerk bereit ist
        int savedIndex = PlayerPrefs.GetInt(PrefKey, 0);
        if (MapManager.Instance != null)
            MapManager.Instance.SelectMap(savedIndex);

        UpdateUI();
    }

    public override void OnNetworkSpawn()
    {
        // Nur Host, nur wenn User noch nichts manuell geändert hat
        if (IsHost && !_userHasSelected)
        {
            int savedIndex = PlayerPrefs.GetInt(PrefKey, 0);
            MapManager.Instance.SelectMap(savedIndex);
        }

        UpdateUI();
    }

    void OnUserSelectMap(int index)
    {
        if (MapManager.Instance == null || !MapManager.Instance.CanSelectMap()) return;
        _userHasSelected = true;
        MapManager.Instance.SelectMap(index);
        PlayerPrefs.SetInt(PrefKey, index);
        PlayerPrefs.Save();
        UpdateUI();
    }

    void UpdateUI()
    {
        if (MapManager.Instance == null) return;

        bool canSelect = MapManager.Instance.CanSelectMap();
        int selected = MapManager.Instance.GetSelectedIndex();

        forestButton.interactable = canSelect;
        cityButton.interactable = canSelect;

        forestButton.GetComponent<Image>().color = (selected == 0) ? selectedColor : defaultColor;
        cityButton.GetComponent<Image>().color = (selected == 1) ? selectedColor : defaultColor;
    }

    void Update()
    {
        if (IsSpawned && !IsHost)
            UpdateUI();
    }
}