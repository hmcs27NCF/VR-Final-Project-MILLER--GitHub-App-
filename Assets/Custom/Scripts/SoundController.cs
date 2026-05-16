using UnityEngine;

// AudioSource, empty audio object and sound knowledge from GoogleCardboard and Zen Garden.

public class SoundController : MonoBehaviour
{
    public AudioSource OofSound;
    public AudioSource PopSound;

    public void playOofSound()
    {
        OofSound.Play();
    }

    public void playPopSound()
    {
        PopSound.Play();
    }
}
