using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.Netcode;
using TMPro;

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

    [Header("Runden")]
    public Button lapsMinusButton;
    public Button lapsPlusButton;
    public TMP_Text lapsText;

    private const string PrefKey = "LastSelectedMapIndex";

    void Start()
    {
        forestButton.onClick.AddListener(() => OnUserSelectMap(0));
        cityButton.onClick.AddListener(() => OnUserSelectMap(1));

        UpdateLapsUI();
        UpdateUI();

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
            UpdateLapsUI();
        }
        else
        {
            UpdateUI();
            UpdateBackground(MapManager.Instance.GetSelectedIndex());
        }

        MapManager.Instance.SelectedLaps.OnValueChanged += OnLapsChanged;
        UpdateLapsUI();

    }

    void OnDestroy()
    {
        if (MapManager.Instance != null)
            MapManager.Instance._selectedIndex.OnValueChanged -= OnMapIndexChanged;

        if (MapManager.Instance != null)
        MapManager.Instance.SelectedLaps.OnValueChanged -= OnLapsChanged;
    }

    private void OnLapsChanged(int oldValue, int newValue)
    {
        UpdateLapsUI();
    }

    void UpdateLapsUI()
    {  
        if (lapsText != null)
            lapsText.text = MapManager.Instance != null
                ? $"Laps: {MapManager.Instance.GetSelectedLaps()}"
                : "Laps: 3";

        bool canSelect = MapManager.Instance != null && MapManager.Instance.CanSelectMap();
        if (lapsMinusButton != null)
        {
            lapsMinusButton.interactable = canSelect;
            var img = lapsMinusButton.GetComponent<Image>();
            if (img != null) img.color = canSelect ? defaultColor : new Color(0.5f, 0.5f, 0.5f, 1f);
        }
        if (lapsPlusButton != null)
        {
            lapsPlusButton.interactable = canSelect;
            var img = lapsPlusButton.GetComponent<Image>();
            if (img != null) img.color = canSelect ? defaultColor : new Color(0.5f, 0.5f, 0.5f, 1f);
        }
    }

    public void OnLapsMinus()
    {
        if (MapManager.Instance == null || !MapManager.Instance.CanSelectMap()) return;
        MapManager.Instance.SetLaps(MapManager.Instance.GetSelectedLaps() - 1);
        UpdateLapsUI();
    }

    public void OnLapsPlus()
    {
        if (MapManager.Instance == null || !MapManager.Instance.CanSelectMap()) return;
        MapManager.Instance.SetLaps(MapManager.Instance.GetSelectedLaps() + 1);
        UpdateLapsUI();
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
        
        // Setzt Farben
        if (canSelect)
        {
            // Freigeschaltet → Standardfarbe
            if (fImg != null) fImg.color = (selected == 0) ? selectedColor : defaultColor;
            if (cImg != null) cImg.color = (selected == 1) ? selectedColor : defaultColor;
        }
        else
        {
            // Gesperrt → grau
            Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
            if (fImg != null) fImg.color = lockedColor;
            if (cImg != null) cImg.color = lockedColor;
        }
    }

    public void ForceUpdateUI()
    {
        if (forestButton != null)
        {
            forestButton.interactable = true;
            var fImg = forestButton.GetComponent<Image>();
            if (fImg != null) fImg.color = (MapManager.Instance?.GetSelectedIndex() == 0) ? selectedColor : defaultColor;
        }
        if (cityButton != null)
        {
            cityButton.interactable = true;
            var cImg = cityButton.GetComponent<Image>();
            if (cImg != null) cImg.color = (MapManager.Instance?.GetSelectedIndex() == 1) ? selectedColor : defaultColor;
        }
        if (lapsMinusButton != null)
        {
            lapsMinusButton.interactable = true;
            var img = lapsMinusButton.GetComponent<Image>();
            if (img != null) img.color = defaultColor;
        }
        if (lapsPlusButton != null)
        {
            lapsPlusButton.interactable = true;
            var img = lapsPlusButton.GetComponent<Image>();
            if (img != null) img.color = defaultColor;
        }

        if (lapsText != null)
            lapsText.text = MapManager.Instance != null
                ? $"Laps: {MapManager.Instance.GetSelectedLaps()}"
                : "Laps: 3";
    }
}