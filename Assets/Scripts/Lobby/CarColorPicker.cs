// CarColorPicker.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CarColorPicker : MonoBehaviour
{
    [Header("Sliders")]
    public Slider hueSlider;
    public Slider saturationSlider;
    public Slider brightnessSlider;

    [Header("Value Labels")]
    public TextMeshProUGUI hueLabel;
    public TextMeshProUGUI saturationLabel;
    public TextMeshProUGUI brightnessLabel;

    [Header("Slider Gradient Images")]
    public RawImage hueGradientImage;
    public RawImage saturationGradientImage;
    public RawImage brightnessGradientImage;

    [Header("Color Swatch Preview")]
    public Image colorSwatchImage;

    [Header("Target Material")]
    [Tooltip("Welcher Material-Slot gefärbt wird (0 = erster)")]
    public int materialIndex = 0;

    public event Action<Color> OnColorChanged;

    private float _hue = 0.58f;
    private float _sat = 0.90f;
    private float _bri = 0.85f;

    private Texture2D _hueTex;
    private Texture2D _satTex;
    private Texture2D _briTex;

    private const int TEX_W = 256;
    private const int TEX_H = 16;

    void Awake()
    {
        // Texturen erstellen
        _hueTex = BuildHueTexture();
        _satTex = new Texture2D(TEX_W, TEX_H) { wrapMode = TextureWrapMode.Clamp };
        _briTex = new Texture2D(TEX_W, TEX_H) { wrapMode = TextureWrapMode.Clamp };

        // Nur zuweisen wenn RawImage vorhanden
        if (hueGradientImage        != null) hueGradientImage.texture        = _hueTex;
        if (saturationGradientImage != null) saturationGradientImage.texture = _satTex;
        if (brightnessGradientImage != null) brightnessGradientImage.texture = _briTex;

        // Slider Range
        if (hueSlider        != null) { hueSlider.minValue        = 0f; hueSlider.maxValue        = 360f; }
        if (saturationSlider != null) { saturationSlider.minValue = 0f; saturationSlider.maxValue = 100f; }
        if (brightnessSlider != null) { brightnessSlider.minValue = 0f; brightnessSlider.maxValue = 100f; }

        // Werte ohne Callback setzen
        if (hueSlider        != null) hueSlider.SetValueWithoutNotify(_hue * 360f);
        if (saturationSlider != null) saturationSlider.SetValueWithoutNotify(_sat * 100f);
        if (brightnessSlider != null) brightnessSlider.SetValueWithoutNotify(_bri * 100f);

        // Listener registrieren
        if (hueSlider        != null) hueSlider.onValueChanged.AddListener(v        => { _hue = v / 360f; RefreshAll(); });
        if (saturationSlider != null) saturationSlider.onValueChanged.AddListener(v => { _sat = v / 100f; RefreshAll(); });
        if (brightnessSlider != null) brightnessSlider.onValueChanged.AddListener(v => { _bri = v / 100f; RefreshAll(); });

        RefreshAll();
    }

    void RefreshAll()
    {
        UpdateLabels();
        UpdateGradients();
        NotifyColorChanged();
    }

    void UpdateLabels()
    {
        if (hueLabel        != null) hueLabel.text        = Mathf.RoundToInt(_hue * 360f).ToString();
        if (saturationLabel != null) saturationLabel.text = Mathf.RoundToInt(_sat * 100f).ToString();
        if (brightnessLabel != null) brightnessLabel.text = Mathf.RoundToInt(_bri * 100f).ToString();
    }

    void UpdateGradients()
    {
        if (_satTex != null)
        {
            Color fullHue = Color.HSVToRGB(_hue, 1f, 1f);
            FillGradient(_satTex, Color.white, fullHue);
            if (saturationGradientImage != null) saturationGradientImage.texture = _satTex;
        }

        if (_briTex != null)
        {
            Color fullSat = Color.HSVToRGB(_hue, _sat, 1f);
            FillGradient(_briTex, Color.black, fullSat);
            if (brightnessGradientImage != null) brightnessGradientImage.texture = _briTex;
        }
    }

    void FillGradient(Texture2D tex, Color from, Color to)
    {
        if (tex == null) return;
        for (int x = 0; x < TEX_W; x++)
        {
            Color c = Color.Lerp(from, to, x / (float)(TEX_W - 1));
            for (int y = 0; y < TEX_H; y++)
                tex.SetPixel(x, y, c);
        }
        tex.Apply(false);
    }

    void NotifyColorChanged()
    {
        Color c = GetCurrentColor();
        if (colorSwatchImage != null) colorSwatchImage.color = c;
        OnColorChanged?.Invoke(c);
    }

    Texture2D BuildHueTexture()
    {
        Texture2D tex = new Texture2D(TEX_W, TEX_H) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < TEX_W; x++)
        {
            Color c = Color.HSVToRGB(x / (float)(TEX_W - 1), 1f, 1f);
            for (int y = 0; y < TEX_H; y++)
                tex.SetPixel(x, y, c);
        }
        tex.Apply(false);
        return tex;
    }

    public Color GetCurrentColor() => Color.HSVToRGB(_hue, _sat, _bri);

    public void SetColorSilent(Color color)
    {
        Color.RGBToHSV(color, out _hue, out _sat, out _bri);

        if (hueSlider        != null) hueSlider.SetValueWithoutNotify(_hue * 360f);
        if (saturationSlider != null) saturationSlider.SetValueWithoutNotify(_sat * 100f);
        if (brightnessSlider != null) brightnessSlider.SetValueWithoutNotify(_bri * 100f);

        RefreshAll();
    }
}