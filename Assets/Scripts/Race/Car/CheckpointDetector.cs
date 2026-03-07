using UnityEngine;

public class PlayerLapController : MonoBehaviour
{
    public int currentCheckpoint = 0;
    public int currentLap = 0;

    private TrackManager trackManager;

    void Start()
    {
        trackManager = Object.FindFirstObjectByType<TrackManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Checkpoint cp = other.GetComponent<Checkpoint>();

        if (cp == null) return;

        if (cp.checkpointIndex == currentCheckpoint)
        {
            currentCheckpoint++;

            if (currentCheckpoint >= trackManager.totalCheckpoints)
            {
                currentCheckpoint = 0;
                currentLap++;

                Debug.Log("Lap: " + currentLap);

                if (currentLap >= trackManager.totalLaps)
                {
                    Debug.Log("Round Finished");
                }
            }
        }
    }
}