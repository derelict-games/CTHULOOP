using UnityEngine;

public class MusicPlayerScript : MonoBehaviour
{
    AudioSource audioSource;
    public AudioClip[] audioClips; // THESE CLIPS ARE ADDED MANUALLY IN THE INSPECTOR
    public int clipNumber;
    public bool randomizeTracks;
    public AudioClip currentTrack;
    public bool continuouslyPlayMusic = true;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (continuouslyPlayMusic && audioClips.Length > 0) PlayMusicTracks();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void PlayMusicTracks()
    {
        if (IsClipPlaying()) return;
        if (randomizeTracks)
        {
            int randomClipNumber = Random.Range(0, audioClips.Length);
            if (randomClipNumber != clipNumber) clipNumber = randomClipNumber;
            else IncrementClipNumber();
        }
        PlayAudioClip(clipNumber);
        if (!randomizeTracks) IncrementClipNumber();
    }

    public void PlayAudioClip(int clipNumber)
    {
        audioSource.PlayOneShot(audioClips[clipNumber]);
        currentTrack = audioClips[clipNumber];
        //Debug.LogWarning("NOW PLAYING: " + audioClips[clipNumber]);
    }

    void IncrementClipNumber()
    {
        if (clipNumber >= audioClips.Length - 1) clipNumber = 0;
        else clipNumber++;
    }

    public bool IsClipPlaying()
    {
        return audioSource.isPlaying;
    }

    public void ContinuouslyPlayMusic(bool value)
    {
        continuouslyPlayMusic = value;
    }
}