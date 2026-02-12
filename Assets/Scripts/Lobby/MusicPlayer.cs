using UnityEngine;

public class MusicManagerLobby : MonoBehaviour
{
    public AudioClip[] LobbyTracks;       
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayRandomTrack();
    }

    void Update()
    {
        // Prüfen, ob die Musik zu Ende ist
        if (!audioSource.isPlaying)
        {
            PlayRandomTrack();
        }
    }

    void PlayRandomTrack()
    {
        if (LobbyTracks.Length == 0) return;

        int index = Random.Range(0, LobbyTracks.Length);
        audioSource.clip = LobbyTracks[index];
        audioSource.Play();
    }
}
