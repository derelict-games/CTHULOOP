using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepScript : RyanBehaviour
{
    #region AUDIO
    [Header("AUDIO")]
    public AudioSource footstepAudioSource;
    public AudioClip footstepAudioClipCurrent;
    public AudioClip[] footstepAudioClipArrayCurrent;
    AudioClip[] footstepCrunchAudioClips;
    AudioClip[] footstepStoneAudioClips;
    AudioClip[] footstepMetalAudioClips;
    #endregion

    float timeSinceLastFootstep;
    [Range(0f, 1f)] public float timeSinceLastFootstepMin;
    int footstepAudioClipIndex;
    int footstepAudioClipIndexPrevious;
    public Dictionary<Material, AudioClip[]> footstepArrayDictionary;
    public Material stoneGroundMaterial;
    public Material grassGroundMaterial;
    public Material metalGroundMaterial;
    public float footstepPitchModulation;
    float footstepVolumeDefault;
    public GroundCheckScript.GroundType groundTypeCurrent;
    public float headYAngleLastFrame;
    public bool stepStale;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        footstepAudioSource = GetComponent<AudioSource>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        footstepArrayDictionary = new Dictionary<Material, AudioClip[]>();
        GetAudioClips("CrunchFootstepSounds", out footstepCrunchAudioClips, grassGroundMaterial);
        GetAudioClips("StoneFootstepSounds", out footstepStoneAudioClips, stoneGroundMaterial);
        GetAudioClips("MetalFootstepSounds", out footstepMetalAudioClips, metalGroundMaterial);
        if (timeSinceLastFootstepMin == 0) timeSinceLastFootstepMin = 0.1f;
        footstepVolumeDefault = footstepAudioSource.volume;
        FindGroundMaterial();
    }

    void GetAudioClips(string folderName, out AudioClip[] audioClips, Material groundMaterial)
    {
        folderName = "Sounds/FootstepSounds/" + folderName;
        //audioClips = new AudioClip[RyanMethod.CountFiles(folderName)];
        audioClips = Resources.LoadAll<AudioClip>(folderName);
        footstepArrayDictionary.Add(groundMaterial, audioClips);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CalculateFootstep();
        if (footstepAudioClipArrayCurrent.Length == 0) FindGroundMaterial();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    // GET FOOTSTEP ARRAY CURRENT
    void FindGroundMaterial()
    {
        // LADDER
        if (_playerState.isClimbing)
        {
            footstepAudioSource.volume = footstepVolumeDefault;
            footstepAudioClipArrayCurrent = footstepMetalAudioClips;
            return;
        }
        groundTypeCurrent = _groundCheck.DetectGroundMaterialTag();
        // GRASS
        if (groundTypeCurrent is GroundCheckScript.GroundType.Grass)
        {
            footstepAudioSource.volume = footstepVolumeDefault * 3.5f;
            footstepAudioClipArrayCurrent = footstepCrunchAudioClips;
        }
        // STONE
        if (groundTypeCurrent is GroundCheckScript.GroundType.Stone)
        {
            footstepAudioSource.volume = footstepVolumeDefault;
            footstepAudioClipArrayCurrent = footstepStoneAudioClips;
        }
    }

    void CalculateFootstep()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"FootstepScript: CalculateFootstep()");
        timeSinceLastFootstep += Time.deltaTime;
        if (stepStale) _playerState.JustStepped(false);
        if (_playerState.IsMoving() && _headBob.headBobAngle.y < headYAngleLastFrame && !stepStale)
        {
            stepStale = true;
            _playerState.JustStepped(true);
        }
        if (_headBob.headBobAngle.y > headYAngleLastFrame) stepStale = false;
        headYAngleLastFrame = _headBob.headBobAngle.y;
        if (_playerState.JustStepped() && timeSinceLastFootstep > timeSinceLastFootstepMin) ExecuteFootstep();
    }

    public void ExecuteFootstep()
    {
        //Debug.LogWarning("FootstepScript: ExecuteFootstep()");
        FindGroundMaterial();
        if (footstepAudioClipArrayCurrent.Length == 0) return;
        // PICK A RANDOM NUMBER TO REPRESENT A SPOT IN THE FOOTSTEP AUDIO CLIP LIST
        footstepAudioClipIndex = Random.Range(0, footstepAudioClipArrayCurrent.Length);
        // IF THE FOOTSTEP INDEX IS A REPEAT OF THE PREVIOUS FOOTSTEP, JUST USE THE NEXT ONE IN THE LIST INSTEAD
        if (footstepAudioClipIndex == footstepAudioClipIndexPrevious)
        {
            if (footstepAudioClipIndex == footstepAudioClipArrayCurrent.Length - 1) footstepAudioClipIndex = 0;
            footstepAudioClipIndex++;
        }
        // USE INDEX TO GRAB RANDOM FOOTSTEP AUDIO CLIP FROM LIST
        footstepAudioClipCurrent = footstepAudioClipArrayCurrent[footstepAudioClipIndex];
        // PLAY FOOTSTEP SOUND
        footstepPitchModulation = Random.Range(0, 0.25f) * -Mathf.Sign(footstepPitchModulation);
        footstepAudioSource.pitch = 1 + footstepPitchModulation;
        footstepAudioSource.PlayOneShot(footstepAudioClipCurrent);
        // RESET TIME SINCE LAST FOOTSTEP TO ZERO
        timeSinceLastFootstep = 0;
        // KEEP TRACK OF WHICH FOOTSTEP WAS JUST USED TO ENSURE NO REPEATS
        footstepAudioClipIndexPrevious = footstepAudioClipIndex;
    }
}