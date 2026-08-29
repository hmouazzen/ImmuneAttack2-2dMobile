using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("--------- Audio Source ---------")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("--------- Audio Clips ---------")]
    public AudioClip backgroundMusic;
    public AudioClip level1Music;
    public AudioClip shootSFX;
    public AudioClip explosionSFX;


    private void Start()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);    
    }
    
}
