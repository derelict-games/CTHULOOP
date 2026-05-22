using UnityEngine.Audio;
using System;
using UnityEngine;

public class AudioManagerScript : MonoBehaviour
{
    #region AUDIO CLIPS
    [Header("AUDIO CLIPS")]
    public Sound[] sounds;
    public Music[] musics;
    private AudioSource currentMusic;
    private AudioSource currentSound;
    #endregion
    //
    public static AudioManagerScript audioManagerInstance;
    //
    private void Awake()
    {
        //MakePersistant();

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            //
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.mute = s.mute;
        }

        foreach (Music m in musics)
        {
            m.source = gameObject.AddComponent<AudioSource>();
            m.source.clip = m.clip;
            //
            m.source.volume = m.volume;
            m.source.pitch = m.pitch;
            m.source.loop = m.loop;
            m.source.mute = m.mute;
        }

        //PlayLevelMusic();
    }

    //public void PlayLevelMusic()
    //{
    //    string[] sceneMusicNamesStrings = new string[7] {"AloneMusic", "ARKMusic", "AwakenMusic", "CatherinesThemeMusic", "EarlyThemeSketchMusic", "EndingMusic", "GoingDownMusic"};
    //    int songNumber = UnityEngine.Random.Range(0, 6);
    //    string songToPlayString = sceneMusicNamesStrings[songNumber];
    //    Debug.Log("NOW PLAYING: " + songToPlayString);
    //    PlayMusic(songToPlayString);
    //}

    //private void MakePersistant() // makes audio manager persist between levels
    //{
    //    if (audioManagerInstance == null)
    //        audioManagerInstance = this;
    //    else
    //    {
    //        Destroy(gameObject);
    //        return;
    //    }

    //    DontDestroyOnLoad(gameObject);
    //}

    public void PlaySound(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found!");
            return;
        }
        s.source.Play();
        currentSound = s.source;
    }

    public void StopSound()
    {
        if (currentSound == null)
        {
            return;
        }
        currentSound.Stop();
    }

    public void MuteSound(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found!");
            return;
        }
        s.source.mute = true;
    }

    public void UnMuteSound(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found!");
            return;
        }
        s.source.mute = false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void PlayMusic(string musicName)
    {
        StopMusic();
        Music m = Array.Find(musics, music => music.musicName == musicName);
        if (m == null)
        {
            Debug.LogWarning("Music: " + musicName + " not found!");
            return;
        }
        m.source.Play();
        currentMusic = m.source;
    }

    public void StopMusic()
    {
        if (currentMusic == null)
        {
            return;
        }
        currentMusic.Stop();
    }
}
