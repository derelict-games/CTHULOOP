using UnityEngine.Audio;
using UnityEngine;

[System.Serializable]
public class Music
{
    public string musicName;

    #region AUDIO CLIPS
    [Header("AUDIO CLIPS")]
    public AudioClip clip;
    #endregion

    #region MUSIC SETTINGS
    [Header("MUSIC SETTINGS")]
    [Range(0f, 1f)] public float volume;
    [Range(0f, 2f)] public float pitch;
    public bool loop;
    public bool mute;
    #endregion

    #region AUDIO SOURCES
    [Header("AUDIO SOURCES")]
    [HideInInspector]
    public AudioSource source;
    #endregion
}