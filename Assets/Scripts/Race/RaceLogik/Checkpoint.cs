using UnityEngine;

public class CheckpointZone : MonoBehaviour
{
    [Tooltip("Reihenfolge: 0, 1, 2 ... Finish = -1 setzen")]
    public int checkpointIndex;

    public bool IsFinish => checkpointIndex == -1;
}