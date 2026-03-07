using Mirror.Examples.Basic;
using UnityEngine;

public class CheckpointSingle : MonoBehaviour{
    private void OnTriggerEnter(Collider other) {
        if (other.TryGetComponent<Player>(out Player player)) {
           Debug.Log("Checkpoint reached by " + player.name);
        }
    }

    
}
