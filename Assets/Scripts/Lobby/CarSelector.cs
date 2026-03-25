using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class CarSelector : MonoBehaviour
{
    public TMP_Text carNameText;
    public TMP_Text selectedCarText; // Text in der Lobby
    public Image carImage;           // Bild im CarSelectPanel
    public Sprite[] carSprites;      // Bilder pro Auto im Inspector zuweisen

    public GameObject carSelectPanel;
    public GameObject[] hideOnCarSelect;

    string[] carNames = { "Aventador", "Drift Car", "Formula 1" };
    int currentIndex = 0;
    string confirmedCar = "Aventador";

    List<GameObject> wasActive = new List<GameObject>();

    void Start()
    {
        UpdateDisplay();
        UpdateSelectedCarText();
    }

    public void OpenCarSelect()
    {
        wasActive.Clear();
        foreach (GameObject obj in hideOnCarSelect)
        {
            if (obj.activeSelf)
            {
                wasActive.Add(obj);
                obj.SetActive(false);
            }
        }
        carSelectPanel.SetActive(true);
    }

    public void CloseCarSelect()
    {
        carSelectPanel.SetActive(false);
        foreach (GameObject obj in wasActive)
            obj.SetActive(true);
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
        Debug.Log("Auto gewählt: " + confirmedCar);
        UpdateSelectedCarText();
        CloseCarSelect();
    }

    void UpdateDisplay()
    {
        if (carNameText != null)
            carNameText.text = carNames[currentIndex];

        // Bild wechseln
        if (carImage != null && carSprites != null && currentIndex < carSprites.Length)
            carImage.sprite = carSprites[currentIndex];
    }

    void UpdateSelectedCarText()
    {
        if (selectedCarText != null)
            selectedCarText.text = "Auto: " + confirmedCar;
    }

    public string GetSelectedCar()
    {
        return confirmedCar;
    }
}