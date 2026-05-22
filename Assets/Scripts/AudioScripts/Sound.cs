using UnityEngine.Audio;
using UnityEngine;

[System.Serializable]
public class Sound
{
    public string soundName;

    #region AUDIO CLIPS
    [Header("AUDIO CLIPS")]
    public AudioClip clip;
    #endregion

    #region SOUND SETTINGS
    [Header("SOUND SETTINGS")]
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