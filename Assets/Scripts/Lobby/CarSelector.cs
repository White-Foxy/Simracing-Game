using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CarSelector : MonoBehaviour
{
    public TMP_Text carNameText;
    public GameObject carSelectPanel;
    public GameObject[] hideOnCarSelect;

    string[] carNames = { "Aventador", "Drift Car", "Formula 1" };
    int currentIndex = 0;
    string confirmedCar = "Aventador";

    // Merkt sich welche Objekte vorher aktiv waren
    List<GameObject> wasActive = new List<GameObject>();

    void Start()
    {
        UpdateDisplay();
    }

    public void OpenCarSelect()
    {
        Debug.Log("OpenCarSelect aufgerufen");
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

        // Nur die wiederherstellen die vorher aktiv waren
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
        CloseCarSelect();
    }

    void UpdateDisplay()
    {
        if (carNameText != null)
            carNameText.text = carNames[currentIndex];
    }

    public string GetSelectedCar()
    {
        return confirmedCar;
    }
}