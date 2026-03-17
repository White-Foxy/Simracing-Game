using UnityEngine;
using TMPro;

public class RaceTimerUI : MonoBehaviour
{
    [Header("UI Elemente")]
    public TMP_Text timerText;
    public TMP_Text finalTimeText;

    private RaceTimer raceTimer;

    void Update()
    {
        if (raceTimer == null)
        {
            FindLocalTimer();
            if (timerText != null)
                timerText.text = "00:00.000";
            return;
        }

        if (raceTimer.IsFinished)
        {
            timerText.text     = raceTimer.FormatTime(raceTimer.FinalTime);
            finalTimeText.text = $"Finale Zeit: {raceTimer.FormatTime(raceTimer.FinalTime)}";
            finalTimeText.gameObject.SetActive(true);
            return;
        }

        timerText.text = raceTimer.FormatTime(raceTimer.ElapsedTime);
        finalTimeText.gameObject.SetActive(false);
    }

    private void FindLocalTimer()
    {
        foreach (RaceTimer t in Object.FindObjectsByType<RaceTimer>(FindObjectsSortMode.None))
        {
            if (t.IsOwner)
            {
                raceTimer = t;
                return;
            }
        }
    }
}