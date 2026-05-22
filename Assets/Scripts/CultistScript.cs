using System.Collections;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using static SpawnScript;

public class CultistScript : RyanBehaviour
{
    InteractableItemScript _interact;
    FaceTowardPlayerScript _faceTowardPlayerBody;
    FaceTowardPlayerScript _faceTowardPlayerHead;

    #region STATES
    [Header("STATES")]
    public bool isTalking;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource cultistAudioSource;
    AudioClip[] voiceAudioClipArray;
    AudioClip voiceAudioClipCurrent;
    int voiceAudioClipIndex;
    int voiceAudioClipIndexPrevious;
    float voicePitchModulation;
    float voicePitchModulationDefault;
    #endregion

    #region OTHER
    //[Header("OTHER")]
    #endregion

    public int dialogueStartIndex;
    public int dialogueFinishIndex;
    public int dialogueCurrentIndex;
    GameObject cultistHeadObject;
    GameObject indicator;
    GameObject cultistEyeball;
    GameObject[] windZoneObjects;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _interact = GetComponent<InteractableItemScript>();
        cultistHeadObject = RyanMethod.FindGameObjectWithString(transform, "CultistHead");
        _faceTowardPlayerBody = GetComponent<FaceTowardPlayerScript>();
        _faceTowardPlayerHead = cultistHeadObject.GetComponent<FaceTowardPlayerScript>();
        cultistEyeball = cultistHeadObject.transform.Find("CultistActualHead").Find("Eyeball").gameObject;
        windZoneObjects = new GameObject[3];
        windZoneObjects[0] = transform.Find("WindZone0").gameObject;
        windZoneObjects[1] = transform.Find("WindZone1").gameObject;
        windZoneObjects[2] = transform.Find("WindZone2").gameObject;
        GetAudioClips();
    }

    void GetAudioClips()
    {
        cultistAudioSource = GetComponent<AudioSource>();
        voicePitchModulationDefault = cultistAudioSource.pitch;
        string cultistFolderName = "Sounds/CultistSounds/";
        string gurgleFolderName = cultistFolderName + "CultistGurgleSounds/";
        //voiceAudioClipArray = new AudioClip[RyanMethod.CountFiles(gurgleFolderName)]; // this would break the game
        voiceAudioClipArray = Resources.LoadAll<AudioClip>(gurgleFolderName);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_interact.isInteracted && !_gameState.isCutscene) CultistDialogueStart();
        if (!cultistAudioSource.isPlaying && isTalking && _spawn.checkpointCurrent is not Checkpoint.LoopFinal) TalkingSound();
    }

    public void CultistDialogueStart()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CultistScript: CultistDialogueStart()");
        // UPDATE STATE
        _gameState.IsCutscene(true);
        // DISALLOW INTERACTION
        _interact.blockInteractionOverride = true;
        // LETTERBOX THE SCREEN
        _screenEffects.LetterboxToggle(true);
        // FIND DIALOGUE FROM DUMP
        _dialogueDump.CultistDialogueDump();
        // LOOK AT SPEAKER
        StartCoroutine(_camera.CameraLookAtCoroutine(cultistHeadObject, 30));
        // RUN THROUGH DIALOGUE
        StartCoroutine(CultistDialogueCoroutine());
        return;
    }

    IEnumerator CultistDialogueCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CultistScript: CultistDialogueCoroutine()");
        // RESET DIALOGUE INDEX TO BEGINNING
        dialogueCurrentIndex = 0;
        // FIND DIALOGUE LENGTH
        dialogueFinishIndex = _dialogueDump.dialogueArrayCultist.Length - 1;
        yield return new WaitForSeconds(1);
        // SHOW DIALOGUE
        while (dialogueCurrentIndex < dialogueFinishIndex + 1)
        {
            //Debug.Log("Dialogue: " + dialogueNumberCurrent + "/" + dialogueFinishIndex);
            _dialogueDump.DisplayCultistDialogue(dialogueCurrentIndex);
            // WAIT FOR DIALOGUE TO BE OVER
            while (_dialogueDisplay.isShowingDialogue)
            {
                isTalking = (_dialogueDisplay.isTyping);
                yield return null;
            }
            dialogueCurrentIndex++;
        }
        isTalking = false;
        CultistDialogueFinish();
        yield return new WaitForSeconds(2);
        _interact.blockInteractionOverride = false;
    }

    void CultistDialogueFinish()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CultistScript: CultistDialogueFinish()");
        _screenEffects.LetterboxToggle(false);
        // HANDLE GAME PROGRESSION
        switch (_spawn.checkpointCurrent)
        {
            case (Checkpoint.Loop1): _gameController.DreamStart(Checkpoint.Dream1Start); break;
                {
                    
                }
            case (Checkpoint.Loop2): _gameController.DreamStart(Checkpoint.Dream2Start); break;
            case (Checkpoint.Dream2End):
                {
                    _spawn.UpdateCheckpoint(Checkpoint.Loop2End); 
                    _spawn.SpawnLevel();
                    break;
                }
            case (Checkpoint.Loop3): _gameController.DreamStart(Checkpoint.Dream3Start); break;
            case (Checkpoint.Dream3End):
                {
                    _spawn.UpdateCheckpoint(Checkpoint.Loop3End);
                    _spawn.SpawnLevel();
                    break;
                }
            case (Checkpoint.Loop4): _gameController.DreamStart(Checkpoint.Dream4Start); break;
            case (Checkpoint.Dream4End):
                {
                    _spawn.UpdateCheckpoint(Checkpoint.Loop4End);
                    _spawn.SpawnLevel();
                    break;
                }
            case (Checkpoint.Loop5): _gameController.DreamStart(Checkpoint.Dream5Start); break;
            case (Checkpoint.Dream5End):
                {
                    _spawn.UpdateCheckpoint(Checkpoint.Loop5End);
                    _spawn.SpawnLevel();
                    break;
                }
            case (Checkpoint.Loop6): _gameController.DreamStart(Checkpoint.Dream6Start); break;
            case (Checkpoint.Dream6End):
                {
                    _spawn.UpdateCheckpoint(Checkpoint.Loop6End);
                    _gameController.DestroyDream6();
                    break;
                } 
            case (Checkpoint.LoopFinal):
                {
                    _gameController.UnlockFinalBoss();
                    Die();
                    break;
                }
            default: break;
        }
        // UPDATE STATE
        _gameState.IsCutscene(false);
    }

    void TalkingSound()
    {
        // PICK A RANDOM NUMBER TO REPRESENT A SPOT IN THE GURGLE AUDIO CLIP LIST
        voiceAudioClipIndex = Random.Range(0, voiceAudioClipArray.Length);
        // IF THE GURGLE INDEX IS A REPEAT OF THE PREVIOUS GURGLE, JUST USE THE NEXT ONE IN THE LIST INSTEAD
        if (voiceAudioClipIndex == voiceAudioClipIndexPrevious)
        {
            if (voiceAudioClipIndex == voiceAudioClipArray.Length - 1) voiceAudioClipIndex = 0;
            voiceAudioClipIndex++;
        }
        // USE INDEX TO GRAB RANDOM GURGLE AUDIO CLIP FROM LIST
        voiceAudioClipCurrent = voiceAudioClipArray[voiceAudioClipIndex];
        // PLAY GURGLE SOUND
        voicePitchModulation = Random.Range(0, 0.25f) * -Mathf.Sign(voicePitchModulation);
        cultistAudioSource.pitch = voicePitchModulationDefault + voicePitchModulation;
        cultistAudioSource.PlayOneShot(voiceAudioClipCurrent);
        // KEEP TRACK OF WHICH GURGLE WAS JUST USED TO ENSURE NO REPEATS
        voiceAudioClipIndexPrevious = voiceAudioClipIndex;
    }

    public void DisableFaceTowardPlayer()
    {
        _faceTowardPlayerBody.enabled = false;
        transform.rotation = Quaternion.identity;
        _faceTowardPlayerHead.enabled = false;
        cultistHeadObject.transform.localRotation = Quaternion.identity;
        _interact.itemIndicator.SetActive(false);
    }

    public void Die()
    {
        cultistEyeball.GetComponent<FaceTowardPlayerScript>().enabled = false;
        StartCoroutine(StopMovingTentaclesCoroutine());
        _interact.enabled = false;
    }

    IEnumerator StopMovingTentaclesCoroutine()
    {
        WindZone[] windZones = new WindZone[windZoneObjects.Length];
        for (int i = 0; i <windZones.Length; i++)
        {
            windZones[i] = windZoneObjects[i].GetComponent<WindZone>();
        }
        float windZonePower = Mathf.Max(Mathf.Abs(windZones[0].radius), Mathf.Abs(windZones[1].radius), Mathf.Abs(windZones[2].radius));
        while (Mathf.Abs(windZonePower) > 0)
        {
            yield return new WaitForEndOfFrame();
            windZonePower = Mathf.MoveTowards(windZonePower, 0, 0.001f);
            foreach (WindZone windZone in windZones)
            {
                windZone.radius = windZonePower;
            }
        }
        foreach (GameObject windZoneObject in windZoneObjects)
        {
            windZoneObject.SetActive(false);
        }
    }
}