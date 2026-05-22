//using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using static CthulhuDreamScript;
using static SpawnScript;
using static UnityEngine.Rendering.DebugUI;

public class CthulhuDreamScript : RyanBehaviour
{
    public enum Dream { Dream1, Dream2, Dream3, Dream4, Dream5, Dream6 };
    [SerializeField] public Dream dreamCurrent;

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject dreamObject2;
    GameObject dreamObject3;
    GameObject dreamObject4;
    public GameObject dreamObject5;
    GameObject dreamObject6;
    GameObject[] dreamObjects;
    GameObject dreamObjectCurrent;
    GameObject bridgeObject;
    GameObject wallsOpenObject;
    [HideInInspector] public GameObject wallsClosedObject;
    GameObject eyeballDecoy;
    GameObject ringsContainerObject;
    GameObject ringsInner;
    GameObject ringsOuter;
    GameObject dream5StartStuff;
    GameObject dream5EndStuff;
    public List<GameObject> dreamEyeballsObjectList;
    public GameObject[] dreamEyeballsObjectArray;
    public GameObject eyeballOfCthulhuCurrent;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    public InteractEnableZoneScript _enable;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool playerInDreamZone;
    public bool dreamLocked;
    public bool eyeballsExploding;
    public bool eyeballsSpawned;
    public bool dream6AlreadyPrepared;
    public bool dream6AlreadyStarted;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    public AudioSource audioSource;
    public AudioClip slamWithReverbSound;
    AudioClip jumpScareSound;
    AudioClip ringsRaiseSound;
    #endregion

    #region CHALLENGE
    [Header("CHALLENGE")]
    public bool useInnerRing;
    public bool useOuterRing;
    public bool decoyEyeballsLookTheSame;
    public bool decoyEyeballsFollowPlayer;
    public bool ringsSpin;
    public bool decoyEyeballsRoll;
    public bool decoyEyeballsFloat;
    public bool cthulhuEyeballWhispers;
    public bool cthulhuEyeballFollowsPlayer;
    public float ringSpinSpeed;
    #endregion

    #region OTHER
    [Header("OTHER")]
    Vector3 dreamPosition;
    public int eyeballCountTarget;
    public int eyeballCountCurrent;
    public bool eyesBumpedOffTheWalls;
    public Material wallGlowMaterial;
    public Material wallDefaultMaterial;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        FindStuff();
    }
    void FindStuff()
    {
        _enable = RyanMethod.GetComponentFromGameObject<InteractEnableZoneScript>(RyanMethod.FindGameObjectWithString(transform, "DreamZoneSensor"));
        wallsOpenObject = RyanMethod.FindGameObjectWithString(transform, "LoopWallsOpen");
        wallsClosedObject = RyanMethod.FindGameObjectWithString(transform, "LoopWallsClosed");
        bridgeObject = RyanMethod.FindGameObjectWithString(transform, "Bridge");
        dreamObject2 = RyanMethod.FindGameObjectWithString(transform, "Dream2");
        dreamObject3 = RyanMethod.FindGameObjectWithString(transform, "Dream3");
        dreamObject4 = RyanMethod.FindGameObjectWithString(transform, "Dream4");
        dreamObject5 = RyanMethod.FindGameObjectWithString(transform, "Dream5");
        dreamObject6 = RyanMethod.FindGameObjectWithString(transform, "Dream6");
        dreamObjects = new GameObject[5] { dreamObject2, dreamObject3, dreamObject4, dreamObject5, dreamObject6 };
        dream5StartStuff = dreamObject5.transform.Find("DreamStartStuff").gameObject;
        dream5EndStuff = dreamObject5.transform.Find("DreamEndStuff").gameObject;
        ringsContainerObject = RyanMethod.FindGameObjectWithString(transform, "RingsContainerObject");
        ringsInner = RyanMethod.FindGameObjectWithString(ringsContainerObject.transform, "RingsInner");
        ringsOuter = RyanMethod.FindGameObjectWithString(ringsContainerObject.transform, "RingsOuter");
        eyeballDecoy = Resources.Load<GameObject>("Prefabs/EyeballDecoy");
        eyeballDecoy.GetComponent<Collider>().isTrigger = true;
        eyeballDecoy.GetComponent<Rigidbody>().isKinematic = true;
        audioSource = GetComponent<AudioSource>();
        slamWithReverbSound = Resources.Load<AudioClip>("Sounds/slamWithReverbSound");
        jumpScareSound = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterYellingNoSound");
        ringsRaiseSound = Resources.Load<AudioClip>("Sounds/ringRaiseSound");
        wallGlowMaterial = RyanMethod.FindGameObjectWithString(transform, "CenterPillar").GetComponent<MeshRenderer>().material;
        wallDefaultMaterial = RyanMethod.FindGameObjectWithString(transform, "Floor (Upper)").GetComponent<MeshRenderer>().material;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        InitialState();
    }
    void InitialState()
    {
        wallsClosedObject.SetActive(false);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
    public void PrepareDream()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: PrepareDream(): _spawn.Checkpoint.{_spawn.checkpointCurrent}");
        switch (_spawn.checkpointCurrent)
        {
            case (Checkpoint.Loop2):
                {
                    dreamCurrent = Dream.Dream2;
                    ActivateSubDream(dreamObject2);
                    break;
                }
            case (Checkpoint.Loop3):
                {
                    dreamCurrent = Dream.Dream3;
                    ActivateSubDream(dreamObject3);
                    break;
                }
            case (Checkpoint.Loop4):
                {
                    dreamCurrent = Dream.Dream4;
                    ActivateSubDream(dreamObject4);
                    break;
                }
            case (Checkpoint.Loop5):
                {
                    dreamCurrent = Dream.Dream5;
                    ActivateSubDream(dreamObject5);
                    dream5EndStuff.SetActive(false);
                    break;
                }
            case (Checkpoint.Dream5Start):
                {
                    dreamCurrent = Dream.Dream5;
                    ActivateSubDream(dreamObject5);
                    dream5EndStuff.SetActive(false);
                    break;
                }
            case (Checkpoint.Dream5End):
                {
                    dreamCurrent = Dream.Dream5;
                    ActivateSubDream(dreamObject5);
                    dream5StartStuff.SetActive(false);
                    break;
                }
            case (Checkpoint.Loop6):
                {
                    dreamCurrent = Dream.Dream6;
                    ActivateSubDream(dreamObject6);
                    transform.Find("Ceiling").gameObject.SetActive(false);
                    ringsInner.SetActive(false);
                    transform.Find("CenterPillar").gameObject.SetActive(false);
                    if (!dream6AlreadyPrepared) StartCoroutine(SpawnEyeballsCoroutine());
                    break;
                }
            case (Checkpoint.Dream6Start):
                {
                    dreamCurrent = Dream.Dream6;
                    ActivateSubDream(dreamObject6);
                    transform.Find("Ceiling").gameObject.SetActive(false);
                    ringsInner.SetActive(false);
                    transform.Find("CenterPillar").gameObject.SetActive(false);
                    if (!dream6AlreadyStarted) StartCoroutine(SpawnEyeballsCoroutine());
                    break;
                }
            case (Checkpoint.Dream6End):
                {
                    dreamCurrent = Dream.Dream6;
                    ActivateSubDream(dreamObject6);
                    transform.Find("Ceiling").gameObject.SetActive(false);
                    ringsInner.SetActive(false);
                    transform.Find("CenterPillar").gameObject.SetActive(false);
                    break;
                }
            default: break;
        }
        // POSITION THE DREAM
        //transform.position = dreamPosition;
        if (dreamCurrent is not Dream.Dream6) ResetRingPosition();
        UnlockDream();
    }
    public void ActivateSubDream(GameObject subDreamCurrent)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: ActivateSubDream({subDreamCurrent})");
        // DEACTIVATE ALL NON-CURRENT DREAMS
        foreach (GameObject subDreamObject in dreamObjects) if (subDreamObject != subDreamCurrent) DeactivateSubDream(subDreamObject);
        subDreamCurrent.SetActive(true);
    }
    public void DeactivateSubDream(GameObject subDreamNotCurrent)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: DeactivateSubDream({subDreamNotCurrent})");
        subDreamNotCurrent.SetActive(false);
    }
    public void AllowAccessToDreamAndSpawnEyeballs()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: AllowAccessToDreamAndSpawnEyeballs()");
        // SPAWN EYEBALLS
        if (dreamCurrent is not Dream.Dream6) StartCoroutine(SpawnEyeballsCoroutine());
        //StartCoroutine(SpawnEyeballsCoroutine());
        //StartCoroutine(SpawnEyeballsCoroutine());
        switch (dreamCurrent)
        {
            case (Dream.Dream2):
                {
                    dreamObjectCurrent = dreamObject2;
                    dreamObject2.transform.Find("Bridge").gameObject.GetComponent<BridgeScript>().DeployBridge();
                    break;
                }
            case (Dream.Dream3):
                {
                    dreamObjectCurrent = dreamObject3;
                    dreamObject3.transform.Find("Bridge").gameObject.GetComponent<BridgeScript>().DeployBridge();
                    break;
                }
            case (Dream.Dream4):
                {
                    dreamObjectCurrent = dreamObject4;
                    dreamObject4.transform.Find("Ladder").gameObject.GetComponent<LadderScript>().LowerLadder();
                    break;
                }
            case (Dream.Dream5):
                {
                    dreamObjectCurrent = dreamObject5;
                    dream5StartStuff.transform.Find("Ladder").gameObject.GetComponent<LadderScript>().LowerLadder();
                    break;
                }
            case (Dream.Dream6):
                {
                    dreamObjectCurrent = dreamObject6;
                    break;
                }
            default: break;
        }
        _spawn.SpawnKOZs();
    }

    public void ResetRingPosition()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: ResetRingPosition()");
        ringsInner.transform.localPosition = Vector3.zero + Vector3.up * 10;
        foreach (Transform ring in ringsInner.transform) ring.transform.localPosition = ring.GetComponent<FloatAndSpinScript>().initialLocalPosition;
        ringsOuter.transform.localPosition = Vector3.zero + Vector3.up * 10;
        foreach (Transform ring in ringsOuter.transform) ring.transform.localPosition = ring.GetComponent<FloatAndSpinScript>().initialLocalPosition;
        // MOVE RINGS OUT OF THE WAY
        //RaiseAllRings();
    }
    public void RaiseAllRings()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: RaiseAllRings()");
        audioSource.volume = 0.5f;
        RaiseRingContainer(ringsContainerObject, 10, 360, audioSource);
    }
    public void RaiseRingContainer(GameObject ringContainerObject, float distanceToMove, int framesforMovement, AudioSource audioSource)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: RaiseRingContainer({ringContainerObject})");
        foreach (Transform ring in ringContainerObject.transform)
        {
            _task.MoveObjectToPosition(ring.gameObject, ringContainerObject.transform.position + ring.transform.localPosition + Vector3.up * distanceToMove, framesforMovement);
            if (_playerState.hasEyeballOfCthulhu || _spawn.checkpointCurrent is Checkpoint.Loop6)
            {
                //audioSource.volume = 0.5f;
                audioSource.pitch = 1f;
                //audioSource.Stop();
                audioSource.PlayOneShot(ringsRaiseSound);
                _cameraShake.CameraShakeInstantaneous(0.25f, 6);
            }
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_gameState.isRespawning) return;
        if (!dreamLocked && !_playerState.hasEyeballOfCthulhu && CheckIfPlayerInDreamZone())
        {
            switch (_spawn.checkpointCurrent)
            {
                default: break;
                case (Checkpoint.Dream2Start): StartDreamSequence(); break;
                case (Checkpoint.Dream3Start): StartDreamSequence(); break;
                case (Checkpoint.Dream4Start): StartDreamSequence(); break;
                case (Checkpoint.Dream5Start): StartDreamSequence(); break;
                case (Checkpoint.Dream6Start): StartDreamSequence(); break;
            }
        }
        if (IsDreamCompleted()) StartCoroutine(EndDreamSequence());
    }

    public bool CheckIfPlayerInDreamZone()
    {
        playerInDreamZone = (_enable.playerInInteractEnableZone);
        return playerInDreamZone;
    }
    public void StartDreamSequence()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: StartDreamSequence()");
        // LOCK DREAM
        LockDream();
        // LOWER RINGS
        if (!(dreamCurrent is Dream.Dream6 && dream6AlreadyStarted)) LowerRings();
        // START GOING LOOPY
        _madness.GoingLoopy(true);
        // DREAM 6
        if (dreamCurrent is Dream.Dream6 && !dream6AlreadyStarted) StartCoroutine(DropEyeballsFromSky());
    }
    public void LockDream()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: LockDream()");
        wallsClosedObject.SetActive(true);
        wallsOpenObject.SetActive(false);
        if (dreamCurrent is not Dream.Dream6) _spawn.SpawnLevelShrine(false);
        dreamLocked = true;
    }
    public IEnumerator SpawnEyeballsCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: SpawnEyeballsCoroutine()");
        _gameState.CanRespawn(false);
        if ((dreamEyeballsObjectArray.Length > 0 || dreamEyeballsObjectList.Count > 0) && dreamCurrent is not Dream.Dream6) DestroyAllEyeballs();
        CalculateChallenge();
        if (useInnerRing) foreach (Transform ring in ringsInner.transform)
        {
            if (useOuterRing) StartCoroutine(PlaceEyeballsAroundRingCoroutine(ring.gameObject, eyeballCountTarget / ringsInner.transform.childCount / 2));
            else StartCoroutine(PlaceEyeballsAroundRingCoroutine(ring.gameObject, eyeballCountTarget / ringsInner.transform.childCount));
            yield return new WaitForSeconds(0.5f);
        }
        if (useOuterRing) foreach (Transform ring in ringsOuter.transform)
        {
            StartCoroutine(PlaceEyeballsAroundRingCoroutine(ring.gameObject, eyeballCountTarget / ringsInner.transform.childCount / 2));
            yield return new WaitForSeconds(0.5f);
        }
        if (dreamCurrent is Dream.Dream6)
        {
            StartCoroutine(PlaceEyeballsInSkyCoroutine());
            //yield break;
        }
        while (eyeballCountCurrent < eyeballCountTarget)
        {
            //if (_gameState.isRespawning) yield break;
            yield return new WaitForEndOfFrame();
            eyeballCountCurrent = dreamEyeballsObjectList.Count;
            // GET ARRAY OF ALL ACTIVE EYEBALLS
            dreamEyeballsObjectArray = new GameObject[eyeballCountCurrent];
            dreamEyeballsObjectArray = dreamEyeballsObjectList.ToArray();
        }
        //if (_gameState.isRespawning) yield break;
        // MAKE DECOY EYEBALLS LOOK/BEHAVE DIFFERENTLY THAN EYEBALL OF CTHULHU
        AddChallenge();
        // REPLACE A RANDOM DECOY EYEBALL WITH AN EYEBALL OF CTHULHU
        ReplaceRandomEyeWithSerpentEye(dreamEyeballsObjectArray);
        // UPDATE STATE
        eyeballsSpawned = true;
        _gameState.CanRespawn(true);
    }
    public IEnumerator PlaceEyeballsAroundRingCoroutine(GameObject ringObject, int eyeballCount)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: PlaceEyeballsAroundRingCoroutine({ringObject}, {eyeballCount})");
        Transform eyeballSpawnTransform = RyanMethod.FindGameObjectWithString(ringObject.transform, "EyeballSpawnTransform").transform;
        int i = 0;
        while (i < eyeballCount)
        {
            //if (_gameState.isRespawning) yield break;
            GameObject eyeballDecoyCurrent = Instantiate(eyeballDecoy, eyeballSpawnTransform.position, eyeballSpawnTransform.rotation);
            eyeballDecoyCurrent.transform.parent = ringObject.transform;
            eyeballDecoyCurrent.transform.localScale = Vector3.one * 25;
            eyeballDecoyCurrent.transform.RotateAround(ringObject.transform.position, ringObject.transform.up, 360 / eyeballCount * i);
            dreamEyeballsObjectList.Add(eyeballDecoyCurrent);
            eyeballDecoyCurrent.GetComponent<EyeballScript>().CreateAndHideGoreChunks();
            i++;
            yield return new WaitForEndOfFrame();
        }
    }
    public IEnumerator PlaceEyeballsInSkyCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: PlaceEyeballsInSkyCoroutine()");
        _gameState.CanRespawn(false);
        yield return new WaitForSeconds(5);
        Transform eyeballSpawnTransform = RyanMethod.FindGameObjectWithString(dreamObject6.transform, "EyeSpawnPoint").transform;
        int eyeballCountFromTransform = (int)eyeballSpawnTransform.childCount;
        int i = 0;
        while (i < eyeballCountFromTransform)
        {
            //if (_gameState.isRespawning) yield break;
            Vector3 spawnPosition = eyeballSpawnTransform.position + Random.insideUnitSphere * 10;
            spawnPosition.y = eyeballSpawnTransform.position.y;
            yield return new WaitForEndOfFrame();
            GameObject eyeballDecoyCurrent = eyeballSpawnTransform.GetChild(0).gameObject;
            yield return new WaitForEndOfFrame();
            eyeballDecoyCurrent.transform.position = spawnPosition;
            eyeballDecoyCurrent.transform.parent = dreamObject6.transform;
            yield return new WaitForEndOfFrame();
            dreamEyeballsObjectList.Add(eyeballDecoyCurrent);
            eyeballDecoyCurrent.GetComponent<EyeballScript>().CreateAndHideGoreChunks();
            i++;
        }
        dream6AlreadyPrepared = true;
        _gameState.CanRespawn(true);
    }
    public IEnumerator DropEyeballsFromSky()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: DropEyeballsFromSky()");
        _gameState.CanRespawn(false);
        yield return new WaitForSeconds(3);
        audioSource.volume = 1;
        audioSource.pitch = 0.4f;
        audioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        yield return new WaitForSeconds(2);
        int i = 0;
        while (i < dreamEyeballsObjectArray.Length)
        {
            //if (_gameState.isRespawning) yield break;
            GameObject eyeballCurrent;
            if ((bool)dreamEyeballsObjectArray[i]) eyeballCurrent = dreamEyeballsObjectArray[i];
            else eyeballCurrent = eyeballOfCthulhuCurrent;
            eyeballCurrent.GetComponent<Rigidbody>().isKinematic = false;
            eyeballCurrent.GetComponent<Rigidbody>().useGravity = true;
            eyeballCurrent.GetComponent<Collider>().isTrigger = false;
            eyeballCurrent.GetComponent<EyeballFloatScript>().enabled = true;
            eyeballCurrent.GetComponent<EyeballScript>().FollowPlayer(true);
            eyeballCurrent.SetActive(true);
            eyeballCurrent.transform.localScale = Vector3.one * 25;
            i++;
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
        }
        dream6AlreadyStarted = true;
        _gameState.CanRespawn(true);
    }

    public void LowerRings()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: LowerRings()");
        if (useInnerRing) foreach (Transform ring in ringsInner.transform) StartCoroutine(LowerRingCoroutine(ring.gameObject, 30, true));
        if (useOuterRing) foreach (Transform ring in ringsOuter.transform) StartCoroutine(LowerRingCoroutine(ring.gameObject, 30, true));
    }
    public IEnumerator LowerRingCoroutine(GameObject ringObject, int framesForMovement, bool makeSound)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: LowerRingCoroutine({ringObject}, {framesForMovement})");
        _gameState.CanRespawn(false);
        Vector3 localPositionInitial = ringObject.transform.localPosition;
        Vector3 ringsPositionTarget = ringsContainerObject.transform.position + localPositionInitial;
        yield return new WaitForSecondsRealtime(ringObject.transform.GetSiblingIndex());
        _task.MoveObjectToPosition(ringObject, ringsPositionTarget, framesForMovement);
        if (makeSound)
        {
            _dream.audioSource.pitch = 0.25f;
            _dream.audioSource.volume = 1f;
            audioSource.PlayOneShot(slamWithReverbSound);
        }
        while ((ringsPositionTarget - ringObject.transform.position).magnitude > 0.01f) yield return new WaitForEndOfFrame();
        ringObject.transform.position = ringsPositionTarget;
        if (useOuterRing && ringObject.transform.GetSiblingIndex() == (ringObject.transform.parent.childCount - 1)) MakeLoopWallClosedMaterialGlow(true, true);
        _cameraShake.CameraShakeInstantaneous(4f, 0.75f);
        _gameState.CanRespawn(true);
    }

    public void LowerOuterRingsImmediate()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: LowerRingsImmediate()");
        foreach (Transform ring in ringsOuter.transform)
        {
            Vector3 localPositionInitial = ring.localPosition;
            Vector3 ringsPositionTarget = ringsContainerObject.transform.position + localPositionInitial;
            ring.position = ringsPositionTarget;
        }
        MakeLoopWallClosedMaterialGlow(true, true);
    }

    public void CalculateChallenge()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: CalculateChallenge({dreamCurrent})");
        ringSpinSpeed = 2.5f;
        switch (dreamCurrent)
        {
            case (Dream.Dream2):
                {
                    eyeballCountTarget = 60;
                    useInnerRing = true;
                    useOuterRing = false;
                    decoyEyeballsLookTheSame = false;
                    decoyEyeballsFollowPlayer = false;
                    cthulhuEyeballFollowsPlayer = false;
                    cthulhuEyeballWhispers = false;
                    break;
                }
            case (Dream.Dream3):
                {
                    eyeballCountTarget = 120;
                    useInnerRing = true;
                    useOuterRing = true;
                    decoyEyeballsLookTheSame = true;
                    decoyEyeballsFollowPlayer = false;
                    cthulhuEyeballFollowsPlayer = true;
                    cthulhuEyeballWhispers = false;
                    break;
                }
            case (Dream.Dream4):
                {
                    eyeballCountTarget = 120;
                    useInnerRing = true;
                    useOuterRing = true;
                    decoyEyeballsLookTheSame = true;
                    decoyEyeballsFollowPlayer = false;
                    ringsSpin = true;
                    cthulhuEyeballFollowsPlayer = true;
                    cthulhuEyeballWhispers = false;
                    ringSpinSpeed = 4;
                    break;
                }
            case (Dream.Dream5):
                {
                    eyeballCountTarget = 120;
                    useInnerRing = true;
                    useOuterRing = true;
                    decoyEyeballsLookTheSame = true;
                    decoyEyeballsFollowPlayer = true;
                    ringsSpin = true;
                    cthulhuEyeballFollowsPlayer = true;
                    cthulhuEyeballWhispers = true;
                    ringSpinSpeed = 7.5f;
                    break;
                }
            case (Dream.Dream6):
                {
                    eyeballCountTarget = 150;
                    useInnerRing = false;
                    useOuterRing = false;
                    decoyEyeballsLookTheSame = true;
                    decoyEyeballsFollowPlayer = true;
                    ringsSpin = true;
                    cthulhuEyeballFollowsPlayer = true;
                    cthulhuEyeballWhispers = true;
                    ringSpinSpeed = 25;
                    break;
                }
            default: break;
        }
    }
    public void AddChallenge()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: AddChallenge()");
        // MAKE DECOY EYEBALLS LOOK DIFFERENT FROM OR THE SAME AS THE REAL EYEBALLS
        if (!decoyEyeballsLookTheSame) foreach (GameObject eyeballDecoy in dreamEyeballsObjectArray) eyeballDecoy.GetComponent<EyeballScript>().ChangeToRandomIris();
        // MAKE DECOY EYEBALLS FOLLOW OR NOT FOLLOW PLAYER
        foreach (GameObject eyeballDecoy in dreamEyeballsObjectArray)
        {
            if ((bool)eyeballDecoy) eyeballDecoy.GetComponent<EyeballScript>().FollowPlayer(decoyEyeballsFollowPlayer);
        }
        // MAKE RINGS SPIN OR NOT SPIN
        if (useInnerRing) foreach (Transform ring in ringsInner.transform)
            {
                FloatAndSpinScript _spin = ring.GetComponent<FloatAndSpinScript>();
                _spin.spinY = ringsSpin;
                _spin.spinSpeed = ringSpinSpeed;
            }
        if (useOuterRing) foreach (Transform ring in ringsOuter.transform)
            {
                FloatAndSpinScript _spin = ring.GetComponent<FloatAndSpinScript>();
                _spin.spinY = ringsSpin;
                _spin.spinSpeed = ringSpinSpeed;
            }
    }
    public void ReplaceRandomEyeWithSerpentEye(GameObject[] dreamEyeballs)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: ReplaceRandomEyeWithSerpentEye()");
        int newEyeIndex = Random.Range(0, dreamEyeballs.Length - 1);
        eyeballOfCthulhuCurrent = Instantiate(Resources.Load<GameObject>("Prefabs/EyeballOfCthulhu"));
        eyeballOfCthulhuCurrent.name = "EyeballOfCthulhu";//string
        eyeballOfCthulhuCurrent.transform.position = dreamEyeballs[newEyeIndex].transform.position;
        eyeballOfCthulhuCurrent.transform.rotation = dreamEyeballs[newEyeIndex].transform.rotation;
        eyeballOfCthulhuCurrent.transform.parent = dreamEyeballs[newEyeIndex].transform.parent;
        eyeballOfCthulhuCurrent.transform.localScale = dreamEyeballs[newEyeIndex].transform.localScale;
        eyeballOfCthulhuCurrent.SetActive(true);
        eyeballOfCthulhuCurrent.transform.Find("IndicatorContainer").gameObject.SetActive(false);//string
        if (!cthulhuEyeballWhispers) eyeballOfCthulhuCurrent.GetComponent<AudioSource>().volume = 0;
        if (!cthulhuEyeballFollowsPlayer) eyeballOfCthulhuCurrent.GetComponent<FaceTowardPlayerScript>().enabled = false;
        Destroy(dreamEyeballs[newEyeIndex]);
        if (_dream.dreamCurrent is Dream.Dream6) eyeballOfCthulhuCurrent.SetActive(false);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool IsDreamCompleted()
    {
        return ((_playerState.hasEyeballOfCthulhu && dreamLocked && !eyeballsExploding));
    }
    public IEnumerator EndDreamSequence()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: EndDreamSequence()");
        _gameState.CanRespawn(false);
        // STOP GOING LOOPY
        _madness.GoingUnloopy(true);
        // UNLOCK DREAM
        UnlockDream();
        // DREAM 5 EXCEPTION
        if (dreamCurrent is Dream.Dream5) EndDreamSequence5();
        // EXPLODE ALL OTHER EYEBALLS
        StartCoroutine(ExplodeDecoyEyeballs());
        yield return new WaitForSeconds(7.5f);
        dreamEyeballsObjectList.Clear();
        // MOVE RINGS OUT OF THE WAY
        if (useOuterRing)
        {
            audioSource.volume = 0.5f;
            RaiseRingContainer(ringsOuter, 10, 360, audioSource);
        }
        else if (dreamCurrent is Dream.Dream6)
        {
            audioSource.volume = 0.5f;
            RaiseRingContainer(ringsOuter, -10, 360, audioSource);
        }
        _gameState.CanRespawn(true);
    }

    public void EndDreamSequence5()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: EndDreamSequence5()");
        // RAISE DREAM EVEN HIGHER
        playerObject.transform.parent = this.transform;
        //_spawn.SpawnDream();
        transform.position += Vector3.up * 50;
        playerObject.transform.parent = null;
        // REMOVE INNER WALL
        dream5StartStuff.SetActive(false);
        dream5EndStuff.SetActive(true);
        // MOVE LADDER
        Transform ladderEndTransform = dream5EndStuff.transform.Find("Ladder");
        ladderEndTransform.position = new Vector3(ladderEndTransform.position.x, 0, ladderEndTransform.position.z);
    }

    public void UnlockDream()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: UnlockDream()");
        if (!shrineLevelObject.activeSelf) _spawn.SpawnLevelShrine(true);
        if (dreamCurrent is not Dream.Dream6) MakeLoopWallClosedMaterialGlow(true, false);
        if (!wallsOpenObject.activeSelf) wallsOpenObject.SetActive(true);
        if (wallsClosedObject.activeSelf) wallsClosedObject.SetActive(false);
        dreamLocked = false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DestroyAllEyeballs()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: DestroyAllEyeballs()");
        DestroyDecoyEyeballs();
        if (eyeballOfCthulhuCurrent != null) DestroyImmediate(eyeballOfCthulhuCurrent);
    }
    public void DestroyDecoyEyeballs()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("CthulhuDreamScript: DestroyDecoyEyeballs()");
        foreach (GameObject dreamEyeball in dreamEyeballsObjectArray) DestroyImmediate(dreamEyeball);
        dreamEyeballsObjectArray = new GameObject[0];
        eyeballCountCurrent = 0;
        eyeballCountTarget = 0;
        dreamEyeballsObjectList.Clear();
    }

    public IEnumerator ExplodeDecoyEyeballs()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: ExplodeDecoyEyeballs()");
        eyeballsExploding = true;
        for (int i = 0; i < dreamEyeballsObjectArray.Length / 2; i++)
        {
            yield return new WaitForEndOfFrame();
            if (dreamEyeballsObjectArray[i] != null)
            {
                EyeballScript _eyeball = dreamEyeballsObjectArray[i].GetComponent<EyeballScript>();
                if (!_eyeball.isCthulhuEyeball) _eyeball.Explode();
            }
            yield return new WaitForEndOfFrame();
            if (dreamEyeballsObjectArray[(dreamEyeballsObjectArray.Length - 1) - i] != null)
            {
                EyeballScript _eyeball = dreamEyeballsObjectArray[(dreamEyeballsObjectArray.Length - 1) - i].GetComponent<EyeballScript>();
                if (!_eyeball.isCthulhuEyeball) _eyeball.Explode();
            }
        }
        eyeballsExploding = false;
    }

    public void BumpEyesOffTheWalls()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: BumpEyesOffTheWalls()");
        _cameraShake.CameraShakeInstantaneous(5, 0.5f);
        AudioSource playerHeadAudioSource = playerHeadObject.GetComponent<AudioSource>();
        playerHeadAudioSource.pitch = 0.5f;
        playerHeadAudioSource.PlayOneShot(jumpScareSound);
        StartCoroutine(BumpEyesOffTheWallsCoroutine());
    }

    public IEnumerator BumpEyesOffTheWallsCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"CthulhuDreamScript: BumpEyesOffTheWallsCoroutine()");
        BumpEyeOffTheWall(eyeballOfCthulhuCurrent);
        for (int i = 0; i < dreamEyeballsObjectArray.Length / 2; i++)
        {
            yield return new WaitForFixedUpdate();
            if (dreamEyeballsObjectArray[i] != null) BumpEyeOffTheWall(dreamEyeballsObjectArray[i]);
            if (dreamEyeballsObjectArray[(dreamEyeballsObjectArray.Length - 1) - i] != null) BumpEyeOffTheWall(dreamEyeballsObjectArray[(dreamEyeballsObjectArray.Length - 1) - i]);
        }
        eyesBumpedOffTheWalls = true;
    }

    public void BumpEyeOffTheWall(GameObject eyeball)
    {
        eyeball.transform.parent = dreamObjectCurrent.transform;
        EyeballScript _eyeball = eyeball.GetComponent<EyeballScript>();
        _eyeball.BumpOffTheWall();
    }

    public void MakeLoopWallClosedMaterialGlow(bool onlyOuterWall, bool value)
    {
        if (value) wallsClosedObject.GetComponent<MeshRenderer>().material = wallGlowMaterial;
        else wallsClosedObject.GetComponent<MeshRenderer>().material = wallDefaultMaterial;
        if (!onlyOuterWall)
        {
            foreach (Transform loopWallOpenTransform in wallsOpenObject.transform)
            {
                if (loopWallOpenTransform.gameObject.name == "LoopWall")
                {
                    if (value) loopWallOpenTransform.gameObject.GetComponent<MeshRenderer>().material = wallGlowMaterial;
                    else loopWallOpenTransform.gameObject.GetComponent<MeshRenderer>().material = wallDefaultMaterial;
                }
            }
        }
    }
}