using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.Netcode;

public class MapSelector : MonoBehaviour
{
    [Header("Map Buttons")]
    public Button forestButton;
    public Button cityButton;

    [Header("Hintergrundbild")]
    public RawImage backgroundImage;
    public Texture[] mapBackgrounds;

    [Header("Farben")]
    public Color selectedColor = new Color(1f, 0.5f, 0f);
    public Color defaultColor = Color.white;

    private const string PrefKey = "LastSelectedMapIndex";

    void Start()
    {
        forestButton.onClick.AddListener(() => OnUserSelectMap(0));
        cityButton.onClick.AddListener(() => OnUserSelectMap(1));
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        // Warten bis MapManager da UND NGO vollständig bereit ist
        yield return new WaitUntil(() => 
            MapManager.Instance != null && 
            NetworkManager.Singleton != null && 
            NetworkManager.Singleton.IsListening);

        MapManager.Instance._selectedIndex.OnValueChanged += OnMapIndexChanged;

        if (MapManager.Instance.CanSelectMap())
        {
            int savedIndex = PlayerPrefs.GetInt(PrefKey, 0);
            MapManager.Instance.SelectMap(savedIndex);
            // Falls _selectedIndex sich nicht ändert (gleicher Wert), manuell updaten
            UpdateUI();
            UpdateBackground(savedIndex);
        }
        else
        {
            UpdateUI();
            UpdateBackground(MapManager.Instance.GetSelectedIndex());
        }
    }

    void OnDestroy()
    {
        if (MapManager.Instance != null)
            MapManager.Instance._selectedIndex.OnValueChanged -= OnMapIndexChanged;
    }

    private void OnMapIndexChanged(int oldValue, int newValue)
    {
        UpdateUI();
        UpdateBackground(newValue);
    }

    void OnUserSelectMap(int index)
    {
        if (MapManager.Instance == null || !MapManager.Instance.CanSelectMap()) return;

        MapManager.Instance.SelectMap(index);
        PlayerPrefs.SetInt(PrefKey, index);
        PlayerPrefs.Save();
        UpdateUI();
        UpdateBackground(index);
    }

    void UpdateBackground(int index)
    {
        if (backgroundImage == null || mapBackgrounds == null) return;
        if (index < 0 || index >= mapBackgrounds.Length) return;
        backgroundImage.texture = mapBackgrounds[index];
    }

    void UpdateUI()
    {
        if (MapManager.Instance == null) return;
        if (forestButton == null || cityButton == null) return;

        bool canSelect = MapManager.Instance.CanSelectMap();
        int selected = MapManager.Instance.GetSelectedIndex();

        forestButton.interactable = canSelect;
        cityButton.interactable = canSelect;

        var fImg = forestButton.GetComponent<Image>();
        var cImg = cityButton.GetComponent<Image>();
        if (fImg != null) fImg.color = (selected == 0) ? selectedColor : defaultColor;
        if (cImg != null) cImg.color = (selected == 1) ? selectedColor : defaultColor;
    }
}