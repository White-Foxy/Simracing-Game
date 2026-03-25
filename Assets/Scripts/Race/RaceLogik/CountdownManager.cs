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
            StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        // Inputs sperren
        SetInputsClientRpc(false);
        countdownText.text = "";

        yield return new WaitForSeconds(1f);

        // 3
        ShowCountdownClientRpc("3");
        yield return new WaitForSeconds(1f);

        // 2
        ShowCountdownClientRpc("2");
        yield return new WaitForSeconds(1f);

        // 1
        ShowCountdownClientRpc("1");
        yield return new WaitForSeconds(1f);

        // GO
        ShowCountdownClientRpc("GO!");
        yield return new WaitForSeconds(0.5f);

        // Inputs freigeben + Text leeren
        ShowCountdownClientRpc("");
        SetInputsClientRpc(true);
    }

    [ClientRpc]
    void ShowCountdownClientRpc(string text)
    {
        countdownText.text = text;
    }

    [ClientRpc]
    void SetInputsClientRpc(bool enabled)
    {
        AdvancedCarController[] cars = FindObjectsByType<AdvancedCarController>(FindObjectsSortMode.None);
        foreach (AdvancedCarController car in cars)
        {
            if (car.IsOwner)
                car.SetInputEnabled(enabled);
        }
    }
}