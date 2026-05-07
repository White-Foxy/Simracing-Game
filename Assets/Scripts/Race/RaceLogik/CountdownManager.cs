using UnityEngine;
using Unity.Netcode;
using TMPro;
using System.Collections;

public class CountdownManager : NetworkBehaviour
{
    public TMP_Text countdownText;

    public override void OnNetworkSpawn()
    {
        if (IsHost)
            StartCoroutine(WaitForPlayersAndStart());
    }

    IEnumerator WaitForPlayersAndStart()
    {
        int expectedPlayers = LobbyPlayerManager.Instance?.GetPlayers().Count ?? 1;
        Debug.Log("Erwarte " + expectedPlayers + " Spieler");

        float timeout = 10f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
            AdvancedCarController[] cars = FindObjectsByType<AdvancedCarController>(FindObjectsSortMode.None);
            Debug.Log("Gefundene Autos: " + cars.Length);
            if (cars.Length >= expectedPlayers)
                break;

            elapsed += Time.deltaTime;
            yield return null;
        }

        Debug.Log("Starte Countdown");
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        SetInputsClientRpc(false);
        ShowCountdownClientRpc("");

        yield return new WaitForSeconds(1f);

        ShowCountdownClientRpc("3");
        yield return new WaitForSeconds(1f);

        ShowCountdownClientRpc("2");
        yield return new WaitForSeconds(1f);

        ShowCountdownClientRpc("1");
        yield return new WaitForSeconds(1f);

        ShowCountdownClientRpc("GO!");
        yield return new WaitForSeconds(0.5f);

        ShowCountdownClientRpc("");
        SetInputsClientRpc(true);
    }

    [ClientRpc]
    void ShowCountdownClientRpc(string text)
    {
        if (countdownText == null)
        {
            TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
            Debug.Log("Suche Countdown_Text, gefundene TMP_Texts: " + allTexts.Length);
            foreach (TMP_Text t in allTexts)
            {
                Debug.Log("TMP_Text gefunden: " + t.gameObject.name);
                if (t.gameObject.name == "Countdown_Text")
                {
                    countdownText = t;
                    Debug.Log("Countdown_Text zugewiesen!");
                    break;
                }
            }
        }

        if (countdownText != null)
        {
            Debug.Log("Setze Text: " + text);
            countdownText.text = text;
        }
        else
            Debug.LogWarning("Countdown_Text nicht gefunden!");
    }

    [ClientRpc]
    void SetInputsClientRpc(bool enabled)
    {
        AdvancedCarController[] cars = FindObjectsByType<AdvancedCarController>(FindObjectsSortMode.None);
        foreach (AdvancedCarController car in cars)
        {
            if (car.IsOwner)
                car.SetInputEnabled(enabled);

            // Schwerkraft während Countdown deaktivieren, danach wieder aktivieren
            Rigidbody rb = car.GetComponentInParent<Rigidbody>();
            if (rb != null)
                rb.useGravity = enabled;
        }
    }
}