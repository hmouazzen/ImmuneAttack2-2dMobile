using UnityEngine;

public class Level1BackgroundMusic : MonoBehaviour
{
    // change background music to level 1 music

    public AudioSource musicSource;
    public AudioClip level1Music;
    void Start()
    {
        musicSource.clip = level1Music;
        musicSource.Play();     
    }
}
