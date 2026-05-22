using System.Collections;
using TMPro;
using UnityEngine;
using static SpawnScript;

public class CthulhuScript : RyanBehaviour
{
    [HideInInspector] public InteractableItemScript _interact;
    FaceTowardPlayerScript _faceTowardPlayer;
    public ItemIndicatorScript _indicator;

    #region STATES
    [Header("STATES")]
    public bool isTalking;
    public bool eyeIsLightingUp;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    public AudioSource cthulhuAudioSource;
    public AudioSource cthuluBaseAudioSource;
    public AudioClip[] gurgleAudioClipArray;
    public AudioClip gurgleAudioClipCurrent;
    public AudioClip monsterAlienGrowlSound;
    public AudioClip monsterWailingSound;
    public AudioClip monsterYellingNoSound;
    AudioClip cthuluMoveSound;
    AudioClip spookySwellReversedSound;
    int gurgleAudioClipIndex;
    int gurgleAudioClipIndexPrevious;
    float gurglePitchModulation;
    float gurglePitchModulationDefault;
    #endregion

    #region EYEBALLS
    [Header("EYEBALLS")]
    public Transform[] eyeballLocations = new Transform[6];
    public int eyeballCountTotal = 6;
    public int eyeballCountCurrent;
    [Range(0, 1000)] public float totalFramesForTelekinesis;
    #endregion

    public GameObject eyeballOfCthulhu;
    public GameObject cthulhuBlocker;

    #region OTHER
    //[Header("OTHER")]
    #endregion

    int dialogueNumberCurrent;


    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        eyeballOfCthulhu = Resources.Load<GameObject>("Prefabs/EyeballOfCthulhu");
        cthulhuBlocker = RyanMethod.FindGameObjectWithString("CthulhuBlocker");
        _interact = GetComponent<InteractableItemScript>();
        _faceTowardPlayer = GetComponent<FaceTowardPlayerScript>();
        _indicator = transform.Find("IndicatorContainer").GetComponent<ItemIndicatorScript>();
        GetAudioClips();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        GetEyeballLocations();
    }

    void GetAudioClips()
    {
        cthulhuAudioSource = GetComponent<AudioSource>();
        gurglePitchModulationDefault = cthulhuAudioSource.pitch;
        cthuluBaseAudioSource = transform.Find("CthulhuBase").GetComponent<AudioSource>();
        string monsterFolderName = "Sounds/MonsterSounds/";
        string monsterGurgleFolderName = monsterFolderName + "MonsterGurgleSounds/Resources/";
        //gurgleAudioClipArray = new AudioClip[(monsterGurgleFolderName)]; // this would break the game
        gurgleAudioClipArray = Resources.LoadAll<AudioClip>(monsterGurgleFolderName);
        monsterAlienGrowlSound = Resources.Load<AudioClip>(monsterFolderName + "MonsterAlienGrowlSound");
        monsterWailingSound = Resources.Load<AudioClip>(monsterFolderName + "MonsterWailingSound");
        monsterYellingNoSound = Resources.Load<AudioClip>(monsterFolderName + "MonsterYellingNoSound");
        cthuluMoveSound = Resources.Load<AudioClip>(monsterFolderName + "cthuluMoveSound");
        spookySwellReversedSound = Resources.Load<AudioClip>("Sounds/spookySwellReversedSound");
    }

    void GetEyeballLocations()
    {
        if (_collector._dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: GetEyeballLocations()");
        Transform eyeballLocationsContainerTransform = transform.Find("EyeballLocations");
        for (int i = 0; i < eyeballLocationsContainerTransform.childCount; i++)
        {
            eyeballLocations[i] = eyeballLocationsContainerTransform.GetChild(i);
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_interact.isInteracted && !_gameState.isCutscene)
        {
            //Debug.Log("DEBUG: Cthulu interacted with");
            if (_playerState.hasEyeballOfCthulhu)
            {
                GameObject eyeball = _playerHandRight.equippedItemCurrent;
                _playerHandRight.GiveEyeball();
                ReceiveEyeball(eyeball, eyeballCountCurrent);
            }
            else CthulhuDialogueStart();
        }
        if (isTalking || eyeIsLightingUp)
        {
            CthulhuMakesPlayerGoMad();
        }
        //CheckForScrapeSound();
    }

    void CthulhuMakesPlayerGoMad()
    {
        if (!cthulhuAudioSource.isPlaying) GurgleSound(cthulhuAudioSource, 1);
        if (_spawn.checkpointCurrent is not Checkpoint.GameEnd)
        {
            _cameraShake.CameraShakeContinuous(0.5f);
            _camera.SetFOVOverride(60, 0.05f);
        }
        _screenEffects.lensDistortionLerpSpeedCurrent = 0.01f;
        _screenEffects.lensDistortionIntensityCurrent = 80;
        _screenEffects.lensDistortionYCurrent = 1;
    }

    public void CthulhuDialogueStart()
    {
        //Debug.Log("CthulhuDialogueStart");
        // UPDATE STATE
        _gameState.IsCutscene(true);
        _interact.blockInteractionOverride = true;
        _screenEffects.LetterboxToggle(true);
        StartCoroutine(CthulhuDialogueCoroutine());
    }

    IEnumerator CthulhuDialogueCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: CthulhuDialogueCoroutine()");
        StartCoroutine(_camera.CameraLookAtCoroutine(cthulhuHeadObject, 30));
        yield return new WaitForSeconds(1);
        // SHOW DIALOGUE
        _dialogueDump.DisplayCthulhuDialogue(dialogueNumberCurrent);
        // WAIT FOR DIALOGUE TO BE OVER
        while (_dialogueDisplay.isShowingDialogue)
        {
            isTalking = (_dialogueDisplay.isTyping);
            yield return null;
        }
        isTalking = false;
        CthulhuDialogueFinish();
        _camera.ResetFOVOverride();
        _screenEffects.ResetLensDistortion();
        yield return new WaitForSeconds(2);
        _interact.blockInteractionOverride = false;
    }

    void CthulhuDialogueFinish()
    {
        _screenEffects.LetterboxToggle(false);
        // ADVANCE DIALOGUE NUMBER
        if (dialogueNumberCurrent == _dialogueDump.dialogueArrayCthulhu.Length - 1) dialogueNumberCurrent = 0;
        else dialogueNumberCurrent++;
        // UPDATE STATE
        _gameState.IsCutscene(false);
        if (_spawn.checkpointCurrent is Checkpoint.ElevatorBottom) _spawn.UpdateCheckpoint(Checkpoint.Loop0);
    }
    
    public void GurgleSound(AudioSource audiosource, float volume)
    {
        // PICK A RANDOM NUMBER TO REPRESENT A SPOT IN THE GURGLE AUDIO CLIP LIST
        gurgleAudioClipIndex = Random.Range(0, gurgleAudioClipArray.Length);
        // IF THE GURGLE INDEX IS A REPEAT OF THE PREVIOUS GURGLE, JUST USE THE NEXT ONE IN THE LIST INSTEAD
        if (gurgleAudioClipIndex == gurgleAudioClipIndexPrevious)
        {
            if (gurgleAudioClipIndex == gurgleAudioClipArray.Length - 1) gurgleAudioClipIndex = 0;
            gurgleAudioClipIndex++;
        }
        // USE INDEX TO GRAB RANDOM GURGLE AUDIO CLIP FROM LIST
        gurgleAudioClipCurrent = gurgleAudioClipArray[gurgleAudioClipIndex];
        // PLAY GURGLE SOUND
        gurglePitchModulation = Random.Range(0, 0.25f) * -Mathf.Sign(gurglePitchModulation);
        audiosource.volume = volume;
        audiosource.pitch = gurglePitchModulationDefault + gurglePitchModulation;
        audiosource.PlayOneShot(gurgleAudioClipCurrent);
        // KEEP TRACK OF WHICH GURGLE WAS JUST USED TO ENSURE NO REPEATS
        gurgleAudioClipIndexPrevious = gurgleAudioClipIndex;
    }

    //void CheckForScrapeSound()
    //{
    //    if (!cthuluBaseAudioSource.isPlaying && _faceTowardPlayer.angularVelocityCurrent > 0.1f)
    //    {
    //        ScrapeSound();
    //    }
    //    //else if (_faceTowardPlayer.angularVelocityCurrent > 0)
    //    if (cthuluBaseAudioSource.isPlaying && _faceTowardPlayer.angularVelocityCurrent < 0.1f)
    //    {
    //        //Debug.LogWarning(_faceTowardPlayer.angularVelocityCurrent);
    //        cthuluBaseAudioSource.Stop(); //this has to be dumb because the velocity value keeps dropping down to 0 every other frame
    //    }
    //}

    public void CheckEyes()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: CheckEyes({_spawn.checkpointCurrent})");
        switch (_spawn.checkpointCurrent)
        {
            case (Checkpoint.Loop2):
                {
                    SpawnEyeOntoCthulhu(0);
                    break;
                }
            case (Checkpoint.Loop3):
                {
                    SpawnEyeOntoCthulhu(1);
                    break;
                }
            case (Checkpoint.Loop4):
                {
                    SpawnEyeOntoCthulhu(2);
                    break;
                }
            case (Checkpoint.Loop5):
                {
                    SpawnEyeOntoCthulhu(3);
                    break;
                }
            case (Checkpoint.Loop6):
                {
                    SpawnEyeOntoCthulhu(4);
                    break;
                }
            case (Checkpoint.LoopFinal):
                {
                    SpawnEyeOntoCthulhu(5);
                    break;
                }
            case (Checkpoint.GameEnd):
                {
                    SpawnEyeOntoCthulhu(5);
                    break;
                }
            default: break;
        }
    }

    void SpawnEyeOntoCthulhu(int iEnd)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: SpawnEyeOntoCthulhu({iEnd})");
        if (eyeballLocations[0] == null) GetEyeballLocations();
        for (int i = 0; i < iEnd + 1; i++)
        {
            if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: SpawnEyeOntoCthulhu({eyeballLocations[i]})");
            if (eyeballLocations[i].childCount > 0) return;
            GameObject eyeball = Instantiate(eyeballOfCthulhu, eyeballLocations[i].position, eyeballLocations[i].rotation, eyeballLocations[i]);
            eyeball.transform.localScale = Vector3.one;
            ActivateCthulhuEyeballLightInstantaneous(eyeball);
            eyeball.GetComponent<InteractableItemScript>().blockInteractionOverride = true;
        }
        eyeballCountCurrent = iEnd + 1;
    }

    public void ScrapeSound()
    {
        cthuluBaseAudioSource.volume = 1;
        if (!cthuluBaseAudioSource.isPlaying) cthuluBaseAudioSource.PlayOneShot(cthuluMoveSound);
    }

    void ReceiveEyeball(GameObject eyeballObject, int eyeballNumber)
    {
        _gameState.IsCutscene(true);
        eyeballCountCurrent++;
        // STOP EYE FROM DESPAWNING WHEN DREAM RESETS
        _dream.eyeballOfCthulhuCurrent = null;
        _gameController.CurrentLoopComplete(true);
        _screenEffects.LetterboxToggle(true);
        StartCoroutine(_camera.CameraLookAtCoroutine(cthulhuHeadObject, 30));
        StartCoroutine(TakeEyeball(eyeballObject, eyeballNumber));
        _playerState.HasEyeballOfCthulhu(false);
        if (_spawn.checkpointCurrent is Checkpoint.Dream6End) _spawn.UpdateCheckpoint(Checkpoint.Loop6End);
    }

    public IEnumerator TakeEyeball(GameObject eyeballObject, int eyeballNumber)
    {
        yield return new WaitForEndOfFrame();
        // AUDIO
        cthulhuAudioSource.PlayOneShot(spookySwellReversedSound);
        Vector3 scaleTarget = Vector3.one;
        Transform eyeSocketTransform = eyeballLocations[eyeballNumber];
        // MAKE OBJECT A CHILD OF CTHULHU
        eyeballObject.transform.parent = eyeSocketTransform;
        // FIND TOTAL MOVEMENT/ROTATION/SCALE VALUES
        float distanceToTravel = (eyeSocketTransform.position - eyeballObject.transform.position).magnitude;
        float anglesToTurn = Quaternion.Angle(eyeSocketTransform.transform.rotation, eyeballObject.transform.rotation);
        float scaleToScale = (scaleTarget - eyeballObject.transform.localScale).magnitude;
        // FIND DISTANCE/ANGLES/SCALE PER FRAME FOR TRAVEL
        float distancePerFrame = distanceToTravel / totalFramesForTelekinesis;
        float anglesPerFrame = anglesToTurn / totalFramesForTelekinesis;
        float scalePerFrame = scaleToScale / totalFramesForTelekinesis;
        // MOVE CAMERA ONE FRAME AT A TIME
        int frameCount = 0;
        while (frameCount < totalFramesForTelekinesis)
        {
            yield return new WaitForEndOfFrame();
            // POSITION CHANGE
            eyeballObject.transform.position = Vector3.MoveTowards(eyeballObject.transform.position, eyeSocketTransform.transform.position, distancePerFrame * 60 * Time.deltaTime);
            // ROTATION CHANGE
            eyeballObject.transform.rotation = Quaternion.RotateTowards(eyeballObject.transform.rotation, eyeSocketTransform.transform.rotation, anglesPerFrame * 60 * Time.deltaTime);
            // SCALE CHANGE
            eyeballObject.transform.localScale = Vector3.MoveTowards(eyeballObject.transform.localScale, scaleTarget, scalePerFrame * 60 * Time.deltaTime);
            //Debug.Log($"IN CAMERA SNAP LOOP for {frameCount} frame(s))");
            frameCount++;
        }
        // DO THE REST OF THE MOVEMENT/ROTATION/SCALING
        eyeballObject.transform.position = eyeSocketTransform.transform.position;
        eyeballObject.transform.rotation = eyeSocketTransform.transform.rotation;
        eyeballObject.transform.localScale = scaleTarget;
        eyeballObject.GetComponent<FaceTowardPlayerScript>().enabled = true;
        // LIGHT UP THE EYEBALL
        StartCoroutine(ActivateCthulhuEyeballLight(eyeballObject));
        // AUDIO
        cthulhuAudioSource.PlayOneShot(monsterAlienGrowlSound);
        eyeballObject.GetComponent<AudioSource>().enabled = false;
    }

    void ActivateCthulhuEyeballLightInstantaneous(GameObject eyeballObject)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: ActivateCthulhuEyeballLightInstantaneous({eyeballObject})");
        // ACTIVATE LIGHT
        GameObject eyeballSpotlight = eyeballObject.transform.Find("EyeballSpotlight").gameObject;
        Light eyeballSpotlightLight = eyeballSpotlight.GetComponent<Light>();
        eyeballSpotlight.SetActive(true);
        eyeballSpotlightLight.intensity = 100;
    }

    IEnumerator ActivateCthulhuEyeballLight(GameObject eyeballObject)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: ActivateCthulhuEyeballLight({eyeballObject})");
        // UPDATE STATE
        eyeIsLightingUp = true;
        // ACTIVATE LIGHT
        GameObject eyeballSpotlight = eyeballObject.transform.Find("EyeballSpotlight").gameObject;
        Light eyeballSpotlightLight = eyeballSpotlight.GetComponent<Light>();
        float intensityTarget = 100;
        float lightIntensityRampDuration = 240;
        eyeballSpotlight.SetActive(true);
        while (eyeballSpotlightLight.intensity < intensityTarget)
        {
            eyeballSpotlightLight.intensity += intensityTarget / (lightIntensityRampDuration) * 60 * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        _screenEffects.LetterboxToggle(false);
        // UPDATE STATE
        _gameState.IsCutscene(false);
        eyeIsLightingUp = false;
        _camera.ResetFOVOverride();
        _screenEffects.ResetLensDistortion();
    }

    public void RemoveCthulhuBlocker()
    {
        if (!cthulhuBlocker.activeSelf) return;
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuScript: RemoveCthulhuBlocker()");
        StartCoroutine(RemoveCthulhuBlockerCoroutine());
    }

    public IEnumerator RemoveCthulhuBlockerCoroutine()
    {
        while (cthulhuBlocker.transform.lossyScale.x > 0.1f)
        {
            yield return new WaitForEndOfFrame();
            cthulhuBlocker.transform.localScale -= 0.001f * Vector3.one;
        }
        cthulhuBlocker.SetActive(false);
    }
}