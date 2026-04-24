using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.Netcode;

public class CarSelector : MonoBehaviour
{
    public TMP_Text carNameText;
    public TMP_Text selectedCarText; // Text in der Lobby
    public Image carImage;           // Bild im CarSelectPanel
    public Sprite[] carSprites;      // Bilder pro Auto im Inspector zuweisen

    public GameObject carSelectPanel;
    public GameObject[] hideOnCarSelect;

    string[] carNames = { "Avendator", "Drift Car", "Formula X Car" };
    int currentIndex = 0;
    string confirmedCar = "Avendator";

    List<GameObject> wasActive = new List<GameObject>();

    void Start()
    {
        confirmedCar = PlayerPrefs.GetString("SelectedCar", "Avendator");
    
        // currentIndex auf gespeichertes Auto setzen
        for (int i = 0; i < carNames.Length; i++)
            if (carNames[i] == confirmedCar) { currentIndex = i; break; }

        UpdateDisplay();
        UpdateSelectedCarText();
    }

    public void OpenCarSelect()
    {
        Debug.Log("OpenCarSelect aufgerufen. CarSelectPanel: " + carSelectPanel);
        Debug.Log("CarSelectPanel aktiv: " + carSelectPanel?.activeSelf);
        wasActive.Clear();
        foreach (GameObject obj in hideOnCarSelect)
        {
            Debug.Log("Objekt: " + obj?.name + " aktiv: " + obj?.activeSelf);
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
        PlayerPrefs.SetString("SelectedCar", confirmedCar);
        PlayerPrefs.Save();
        Debug.Log("Auto gewählt: " + confirmedCar);
        UpdateSelectedCarText();
        CloseCarSelect();

        if (LobbyPlayerManager.Instance != null && NetworkManager.Singleton.IsConnectedClient)
        {
            LobbyPlayerManager.Instance.SetSelectedCarServerRpc(confirmedCar);
            Debug.Log("Auto sofort gesendet: " + confirmedCar);
        }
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
            selectedCarText.text = "Car: " + confirmedCar;
    }

    public string GetSelectedCar()
    {
        return confirmedCar;
    }
}