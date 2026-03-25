using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource audioSource; // ton AudioSource
    public AudioClip currentClip;

    void Awake()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // Jouer la musique assignée
    public void PlayMusic()
    {
        if (audioSource.isPlaying) return; // déjà en train de jouer
        if (currentClip != null)
        {
            audioSource.clip = currentClip;
            audioSource.Play();
        }
    }

    // Changer la musique et jouer
    public void ChangeMusic(AudioClip newClip, bool loop = true)
    {
        if (newClip == null) return;


        audioSource.Stop();
        audioSource.clip = newClip;
        audioSource.loop = loop;
        audioSource.Play();
        audioSource.volume = 0.3f;
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }
}