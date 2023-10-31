using UnityEngine;
using System.Collections;

public class Sound : Singleton<Sound>
{
    //public AudioClip bgmLobby;
    //public AudioClip bgmCustomizing;
    //public AudioClip bgmGamestart;
    //public AudioClip walk;
    //public AudioClip attack;
    //public AudioClip jump;
    //public AudioClip transitionClose;
    //public AudioClip transitionOpen;

    
    public void playSound(AudioSource audioSource, AudioClip clip, float volume, float delay=0f)
    {
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.PlayDelayed(delay);
    }
}
