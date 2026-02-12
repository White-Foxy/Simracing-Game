using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioClip[] tracks;       // Musik-Tracks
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
        if (tracks.Length == 0) return;

        int index = Random.Range(0, tracks.Length);
        audioSource.clip = tracks[index];
        audioSource.Play();
    }
}
