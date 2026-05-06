using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;

public class CarSelector : MonoBehaviour
{
    [Header("Car Selection UI")]
    public TMP_Text carNameText;
    public TMP_Text selectedCarText;
    public Image carImage;
    public Sprite[] carSprites;

    [Header("Panels")]
    public GameObject carSelectPanel;
    public GameObject[] hideOnCarSelect;

    [Header("Color Pickers")]
    public CarColorPicker colorPicker;
    public CarColorPicker colorPicker2;

    [Header("Material Index Overrides pro Auto")]
    [Tooltip("Index für ColorPicker 1, pro Auto")]
    public int[] materialIndexOverride1;

    [Tooltip("Index für ColorPicker 2, pro Auto")]
    public int[] materialIndexOverride2;

    [Tooltip("Mirror-Index für Picker 1 pro Auto (-1 = kein Mirror)")]
    public int[] materialMirrorIndex1;

    [Header("3D Car Preview")]
    public GameObject[] previewCarDummies;
    public RawImage previewRenderTextureImage;

    private MeshRenderer[][] previewRenderers;
    private Color[] originalColors1;
    private Color[] originalColors2;

    string[] carNames = { "Avendator", "Drift Car", "Formula X Car" };
    int currentIndex = 0;
    string confirmedCar = "Avendator";

    List<GameObject> wasActive = new List<GameObject>();

    string ColorKey(int carIdx, int pickerIdx, string channel)
        => $"Car_{carIdx}_Color{pickerIdx}_{channel}";

    // -------------------------------------------------------
    // Lifecycle
    // -------------------------------------------------------

    void Start()
    {
        confirmedCar = PlayerPrefs.GetString("SelectedCar", "Avendator");

        for (int i = 0; i < carNames.Length; i++)
            if (carNames[i] == confirmedCar) { currentIndex = i; break; }

        SetupPreviewRenderers();
        CacheOriginalColors();
        UpdateDisplay();
        UpdateSelectedCarText();

        RegisterPicker(colorPicker,  1);
        RegisterPicker(colorPicker2, 2);

        StartCoroutine(SendColorsLoop());
    }

    IEnumerator SendColorsLoop()
    {
        while (true)
        {
            if (NetworkManager.Singleton != null &&
                NetworkManager.Singleton.IsConnectedClient &&
                LobbyPlayerManager.Instance != null)
            {
                Color c1 = GetSelectedColor();
                Color c2 = GetSelectedColor2();

                LobbyPlayerManager.Instance.SetCarColorsServerRpc(
                    c1.r, c1.g, c1.b,
                    c2.r, c2.g, c2.b
                );

                LobbyPlayerManager.Instance.SetSelectedCarServerRpc(confirmedCar);

                Debug.Log($"[CarSelector LOOP] Farben gesendet: {c1} / {c2}");
            }

            yield return new WaitForSeconds(0.5f); // 🔁 alle 0.5 Sekunden
        }
    }

    void RegisterPicker(CarColorPicker picker, int pickerIdx)
    {
        if (picker == null) return;
        picker.OnColorChanged += (color) => OnPickerChanged(picker, pickerIdx, color);
        Debug.Log("[CarSelector] Farbe geändert → sende sofort");
    }

    void OnDestroy() { }

    IEnumerator SendColorsWhenReady()
    {
        float timeout = 10f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
            if (NetworkManager.Singleton != null &&
                NetworkManager.Singleton.IsConnectedClient &&
                LobbyPlayerManager.Instance != null)
                break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsConnectedClient)
            yield break;

        Color c1 = GetSelectedColor();
        Color c2 = GetSelectedColor2();

        LobbyPlayerManager.Instance.SetCarColorsServerRpc(
            c1.r, c1.g, c1.b,
            c2.r, c2.g, c2.b
        );
        LobbyPlayerManager.Instance.SetSelectedCarServerRpc(confirmedCar);

        Debug.Log($"[CarSelector] Farben gesendet: {c1} / {c2} / Auto: {confirmedCar}");
    }

    // -------------------------------------------------------
    // Originalfarben cachen
    // -------------------------------------------------------

    void CacheOriginalColors()
    {
        int count = previewCarDummies != null ? previewCarDummies.Length : 0;
        originalColors1 = new Color[count];
        originalColors2 = new Color[count];

        for (int carIdx = 0; carIdx < count; carIdx++)
        {
            originalColors1[carIdx] = ReadDummyColor(carIdx, 1);
            originalColors2[carIdx] = ReadDummyColor(carIdx, 2);
        }
    }

    Color ReadDummyColor(int carIdx, int pickerIdx)
    {
        if (previewRenderers == null) return Color.white;
        if (carIdx >= previewRenderers.Length) return Color.white;
        if (previewRenderers[carIdx] == null) return Color.white;

        int matIdx = GetMatIndexFor(carIdx, pickerIdx);

        foreach (var r in previewRenderers[carIdx])
        {
            if (r == null) continue;
            if (IsWheelRenderer(r)) continue;
            if (matIdx >= r.materials.Length) continue;
            return r.materials[matIdx].color;
        }
        return Color.white;
    }

    Color DefaultColor(int carIdx, int pickerIdx)
    {
        if (pickerIdx == 1 && originalColors1 != null && carIdx < originalColors1.Length)
            return originalColors1[carIdx];
        if (pickerIdx == 2 && originalColors2 != null && carIdx < originalColors2.Length)
            return originalColors2[carIdx];
        return Color.white;
    }

    // -------------------------------------------------------
    // Farben laden / speichern
    // -------------------------------------------------------

    void LoadColorsForCar()
    {
        LoadPickerColor(colorPicker,  1);
        LoadPickerColor(colorPicker2, 2);
    }

    void LoadPickerColor(CarColorPicker picker, int pickerIdx)
    {
        if (picker == null) return;

        Color def = DefaultColor(currentIndex, pickerIdx);

        Color c = new Color(
            PlayerPrefs.GetFloat(ColorKey(currentIndex, pickerIdx, "R"), def.r),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, pickerIdx, "G"), def.g),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, pickerIdx, "B"), def.b)
        );

        picker.SetColorSilent(c);
        ApplyColorToPreview(c, GetMatIndex(pickerIdx), pickerIdx);
    }

    void SavePickerColor(int carIdx, int pickerIdx, Color color)
    {
        PlayerPrefs.SetFloat(ColorKey(carIdx, pickerIdx, "R"), color.r);
        PlayerPrefs.SetFloat(ColorKey(carIdx, pickerIdx, "G"), color.g);
        PlayerPrefs.SetFloat(ColorKey(carIdx, pickerIdx, "B"), color.b);
        PlayerPrefs.Save();
    }

    // -------------------------------------------------------
    // Reset
    // -------------------------------------------------------

    public void ResetColorsForCurrentCar()
    {
        for (int pickerIdx = 1; pickerIdx <= 2; pickerIdx++)
        {
            PlayerPrefs.DeleteKey(ColorKey(currentIndex, pickerIdx, "R"));
            PlayerPrefs.DeleteKey(ColorKey(currentIndex, pickerIdx, "G"));
            PlayerPrefs.DeleteKey(ColorKey(currentIndex, pickerIdx, "B"));
        }
        PlayerPrefs.Save();

        Color def1 = DefaultColor(currentIndex, 1);
        Color def2 = DefaultColor(currentIndex, 2);

        if (colorPicker != null)
        {
            colorPicker.SetColorSilent(def1);
            ApplyColorToPreview(def1, GetMatIndex(1), 1);
        }
        if (colorPicker2 != null)
        {
            colorPicker2.SetColorSilent(def2);
            ApplyColorToPreview(def2, GetMatIndex(2), 2);
        }

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsConnectedClient &&
            LobbyPlayerManager.Instance != null)
        {
            LobbyPlayerManager.Instance.SetCarColorsServerRpc(
                def1.r, def1.g, def1.b,
                def2.r, def2.g, def2.b
            );
        }
    }

    // -------------------------------------------------------
    // Car Selection
    // -------------------------------------------------------

    public void OpenCarSelect()
    {
        wasActive.Clear();
        foreach (GameObject obj in hideOnCarSelect)
        {
            if (obj != null && obj.activeSelf)
            {
                wasActive.Add(obj);
                obj.SetActive(false);
            }
        }
        if (carSelectPanel != null)
            carSelectPanel.SetActive(true);
    }

    public void CloseCarSelect()
    {
        if (carSelectPanel != null)
            carSelectPanel.SetActive(false);

        foreach (GameObject obj in wasActive)
            if (obj != null) obj.SetActive(true);

        wasActive.Clear();
    }

    public void NextCar()
    {
        currentIndex = (currentIndex + 1) % carNames.Length;
        UpdateDisplay();
    }

    public void PreviousCar()
    {
        currentIndex = (currentIndex - 1 + carNames.Length) % carNames.Length;
        UpdateDisplay();
    }

    public void SelectCar()
    {
        confirmedCar = carNames[currentIndex];
        PlayerPrefs.SetString("SelectedCar", confirmedCar);
        PlayerPrefs.Save();

        UpdateSelectedCarText();
        CloseCarSelect();

        if (LobbyPlayerManager.Instance != null && NetworkManager.Singleton.IsConnectedClient)
            LobbyPlayerManager.Instance.SetSelectedCarServerRpc(confirmedCar);
    }

    public string GetSelectedCar() => confirmedCar;

    public Color GetSelectedColor()
    {
        if (colorPicker != null) return colorPicker.GetCurrentColor();
        Color def = DefaultColor(currentIndex, 1);
        return new Color(
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 1, "R"), def.r),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 1, "G"), def.g),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 1, "B"), def.b)
        );
    }

    public Color GetSelectedColor2()
    {
        if (colorPicker2 != null) return colorPicker2.GetCurrentColor();
        Color def = DefaultColor(currentIndex, 2);
        return new Color(
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 2, "R"), def.r),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 2, "G"), def.g),
            PlayerPrefs.GetFloat(ColorKey(currentIndex, 2, "B"), def.b)
        );
    }

    // -------------------------------------------------------
    // Color Picker Callbacks
    // -------------------------------------------------------

    void OnPickerChanged(CarColorPicker picker, int pickerIdx, Color color)
    {
        ApplyColorToPreview(color, GetMatIndex(pickerIdx), pickerIdx);
        SavePickerColor(currentIndex, pickerIdx, color);

        if (LobbyPlayerManager.Instance != null && NetworkManager.Singleton.IsConnectedClient)
        {
            Color c1 = colorPicker  != null ? colorPicker.GetCurrentColor()  : GetSelectedColor();
            Color c2 = colorPicker2 != null ? colorPicker2.GetCurrentColor() : GetSelectedColor2();
            LobbyPlayerManager.Instance.SetCarColorsServerRpc(
                c1.r, c1.g, c1.b,
                c2.r, c2.g, c2.b
            );
        }
    }

    // -------------------------------------------------------
    // Preview
    // -------------------------------------------------------

    int GetMatIndex(int pickerIdx) => GetMatIndexFor(currentIndex, pickerIdx);

    int GetMatIndexFor(int carIdx, int pickerIdx)
    {
        if (pickerIdx == 1)
        {
            if (materialIndexOverride1 != null && carIdx < materialIndexOverride1.Length)
                return materialIndexOverride1[carIdx];
            return colorPicker != null ? colorPicker.materialIndex : 0;
        }
        else
        {
            if (materialIndexOverride2 != null && carIdx < materialIndexOverride2.Length)
                return materialIndexOverride2[carIdx];
            return colorPicker2 != null ? colorPicker2.materialIndex : 0;
        }
    }

    void SetupPreviewRenderers()
    {
        if (previewCarDummies == null) return;
        previewRenderers = new MeshRenderer[previewCarDummies.Length][];
        for (int i = 0; i < previewCarDummies.Length; i++)
            if (previewCarDummies[i] != null)
                previewRenderers[i] = previewCarDummies[i].GetComponentsInChildren<MeshRenderer>();
    }

    void ShowPreviewForIndex(int index)
    {
        if (previewCarDummies == null) return;
        for (int i = 0; i < previewCarDummies.Length; i++)
            if (previewCarDummies[i] != null)
                previewCarDummies[i].SetActive(i == index);

        LoadColorsForCar();
    }

    void ApplyColorToPreview(Color color, int matIndex, int pickerIdx, bool isMirror = false)
    {
        if (previewRenderers == null) return;
        if (currentIndex >= previewRenderers.Length) return;
        if (previewRenderers[currentIndex] == null) return;

        foreach (var r in previewRenderers[currentIndex])
        {
            if (r == null) continue;
            if (matIndex >= r.materials.Length) continue;
            if (IsWheelRenderer(r)) continue;

            Material[] mats = r.materials;
            mats[matIndex].color = color;
            r.materials = mats;
        }

        if (!isMirror && pickerIdx == 1)
        {
            if (materialMirrorIndex1 != null && currentIndex < materialMirrorIndex1.Length)
            {
                int mirrorIdx = materialMirrorIndex1[currentIndex];
                if (mirrorIdx >= 0)
                    ApplyColorToPreview(color, mirrorIdx, 1, true);
            }
        }
    }

    bool IsWheelRenderer(MeshRenderer r)
    {
        Transform t = r.transform;
        while (t != null)
        {
            if (t.name.ToLower().Contains("wheel")) return true;
            t = t.parent;
        }
        return false;
    }

    void UpdateDisplay()
    {
        if (carNameText != null)
            carNameText.text = carNames[currentIndex];

        if (carImage != null && carSprites != null && currentIndex < carSprites.Length)
            carImage.sprite = carSprites[currentIndex];

        ShowPreviewForIndex(currentIndex);
    }

    void UpdateSelectedCarText()
    {
        if (selectedCarText != null)
            selectedCarText.text = "Car: " + confirmedCar;
    }
}