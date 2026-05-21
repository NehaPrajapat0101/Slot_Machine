using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // audiosource is the component that actually plays sounds
    public AudioSource sfx;

    // individual audio clips assigned from inspector
    public AudioClip lever;
    public AudioClip spin;
    public AudioClip win;
    public AudioClip lose;

    // plays lever pull sound once
    public void PlayLever()
    {
        sfx.PlayOneShot( lever );
    }

    // plays win sound once
    public void PlayWin()
    {
        sfx.PlayOneShot( win );
    }

    // plays lose sound once
    public void PlayLose()
    {
        sfx.PlayOneShot( lose );
    }

    // starts spinning reels sound continuously in loop
    public void StartSpin()
    {
        sfx.clip = spin;

        sfx.loop = true;

        sfx.Play();
    }

    // stops reels spinning sound
    public void StopSpin()
    {
        sfx.Stop();

        sfx.loop = false;
    }
}