using UnityEngine;

public class TrackManager : MonoBehaviour
{
    public Transform[] checkpoints;
    public Transform[] spawnPoints;

    public int totalLaps = 3;

    public int totalCheckpoints
    {
        get { return checkpoints.Length; }
    }
}