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

    void Start()
    {
        forestButton.onClick.AddListener(() => SelectMap(0));
        cityButton.onClick.AddListener(() => SelectMap(1));
        UpdateUI();
    }

    public override void OnNetworkSpawn()
    {
        // Erst HIER laden – Netzwerk ist jetzt bereit
        if (IsHost)
        {
            int savedIndex = PlayerPrefs.GetInt(PrefKey, 0);
            MapManager.Instance.SelectMap(savedIndex);
        }
        UpdateUI();
    }

    void SelectMap(int index)
    {
        if (MapManager.Instance == null || !MapManager.Instance.CanSelectMap()) return;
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