using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class IPInputHandler : MonoBehaviour
{
    private TMP_InputField _field;
    private bool _isUpdating;

    private void Awake()
    {
        _field = GetComponent<TMP_InputField>();
        _field.contentType = TMP_InputField.ContentType.Custom;
        _field.characterValidation = TMP_InputField.CharacterValidation.None;
        _field.characterLimit = 0;
    }

    private void OnEnable()  => _field.onValueChanged.AddListener(OnChanged);
    private void OnDisable() => _field.onValueChanged.RemoveListener(OnChanged);

    private void OnChanged(string raw)
    {
        if (_isUpdating) return;
        _isUpdating = true;

        string digits = new string(raw.Where(char.IsDigit).ToArray());
        if (digits.Length > 12) digits = digits.Substring(0, 12);

        string formatted = BuildFormatted(digits);
        _field.text = formatted;

        _isUpdating = false;

        // Cursor-Fix: einen Frame warten, dann ans Ende setzen
        StartCoroutine(MoveCursorToEnd());
    }

    private static string BuildFormatted(string digits)
    {
        if (digits.Length == 0) return string.Empty;
        var parts = new List<string>();
        for (int i = 0; i < digits.Length && parts.Count < 4; i += 3)
        {
            int len = Mathf.Min(3, digits.Length - i);
            parts.Add(digits.Substring(i, len));
        }
        return string.Join(".", parts);
    }

    /// <summary>Gibt eine gültige IP zurück (z.B. "192.168.1.5"), oder null wenn unvollständig/ungültig.</summary>
    public string GetValidIP()
    {
        string[] parts = _field.text.Split('.');
        if (parts.Length != 4) return null;

        var result = new int[4];
        for (int i = 0; i < 4; i++)
        {
            if (string.IsNullOrEmpty(parts[i])) return null;
            if (!int.TryParse(parts[i], out result[i])) return null;
            if (result[i] < 0 || result[i] > 255) return null;
        }
        return string.Join(".", result); // "192.168.001.005" → "192.168.1.5"
    }

    public void ClearField() => _field.text = string.Empty;

    private System.Collections.IEnumerator MoveCursorToEnd()
    {
        yield return null; // einen Frame warten
        _field.caretPosition    = _field.text.Length;
        _field.selectionAnchorPosition = _field.text.Length;
        _field.selectionFocusPosition  = _field.text.Length;
    }
}