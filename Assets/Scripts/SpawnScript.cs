using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class SpawnScript : RyanBehaviour
{
    #region SPAWN POINTS
    [Header("SPAWN POINTS")]
    public Transform spawnPointCurrent;
    [HideInInspector] public Transform spawnPointTopside;
    [HideInInspector] public Transform spawnPointElevatorBottom;
    [HideInInspector] public Transform spawnPointAtCthulhu;
    [HideInInspector] public Transform spawnPointPortal;
    [HideInInspector] public Transform spawnPointCultistBeforeDream;
    [HideInInspector] public Transform spawnPointCultistAfterDream;
    [HideInInspector] public Transform spawnPointDreamEnd;
    [HideInInspector] public Transform spawnPointLoop6;
    [HideInInspector] public Transform spawnPointDream6Start;
    [HideInInspector] public Transform spawnPointDream6End;
    [HideInInspector] public Transform spawnPointCthulhuDreaming;
    [HideInInspector] public Transform spawnPointCthulhuAwake;
    [HideInInspector] public Transform spawnPointCthulhuFinal;
    [HideInInspector] public Transform spawnPointCultistAfterDream6;
    [HideInInspector] public Transform spawnPointGameEnd;

    public enum Checkpoint
    {   GameStart, ElevatorBottom, 
        Loop0, 
        Loop1, Dream1Start, Dream1End, 
        Loop2, Dream2Start, Dream2End, Loop2End,
        Loop3, Dream3Start, Dream3End, Loop3End,
        Loop4, Dream4Start, Dream4End, Loop4End,
        Loop5, Dream5Start, Dream5End, Loop5End,
        Loop6, Dream6Start, Dream6End, Loop6End,
        LoopFinal, GameEnd }
    [SerializeField] public Checkpoint checkpointCurrent;
    #endregion

    #region STUFF TO SPAWN
    [Header("STUFF TO SPAWN")]
    [HideInInspector] public GameObject shrineEntryPath;
    [HideInInspector] public GameObject loopPlatformKOZInnerPartialContainer;
    [HideInInspector] public GameObject loopPlatformKOZInnerFull;
    [HideInInspector] public GameObject loopPlatformKOZOuterPartialContainer;
    [HideInInspector] public GameObject loopPlatformKOZOuterFull;
    [HideInInspector] public GameObject finalLevelObject;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        FindStuffToSpawn();
        FindSpawnPoints();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _spawn.UpdateCheckpoint(_dev.devCheckpoint);
        _spawn.RespawnAtCheckpoint();
        if (_dev.customSpawnPoint != null) MovePlayer(_dev.customSpawnPoint);
    }

    void FindStuffToSpawn()
    {
        shrineEntryPath = RyanMethod.FindGameObjectWithString("ShrineEntryPath");
        Transform loopPlatformKOZTransform = RyanMethod.FindGameObjectWithString("LoopPlatformKOZs").transform;
        loopPlatformKOZInnerPartialContainer = RyanMethod.FindGameObjectWithString(loopPlatformKOZTransform, "LoopPlatformKOZInnerPartialContainer");
        loopPlatformKOZInnerFull = RyanMethod.FindGameObjectWithString(loopPlatformKOZTransform, "LoopPlatformKOZInnerFull");
        loopPlatformKOZOuterPartialContainer = RyanMethod.FindGameObjectWithString(loopPlatformKOZTransform, "LoopPlatformKOZOuterPartialContainer");
        loopPlatformKOZOuterFull = RyanMethod.FindGameObjectWithString(loopPlatformKOZTransform, "LoopPlatformKOZOuterFull");
        finalLevelObject = RyanMethod.FindGameObjectWithString("Level_Final");
    }

    void FindSpawnPoints()
    {
        spawnPointTopside = RyanMethod.FindGameObjectWithString(transform, "SpawnPosition (Topside)").transform;
        spawnPointElevatorBottom = RyanMethod.FindGameObjectWithString(transform, "SpawnPosition (ElevatorBottom)").transform;
        spawnPointAtCthulhu = RyanMethod.FindGameObjectWithString(transform, "SpawnPosition (Cthulhu)").transform;
        spawnPointPortal = RyanMethod.FindGameObjectWithString(transform, "SpawnPosition (Portal)").transform;
        spawnPointCultistBeforeDream = RyanMethod.FindGameObjectWithString(transform, "CultistTransform (BeforeDream)").transform;
        spawnPointCultistAfterDream = RyanMethod.FindGameObjectWithString(transform, "CultistTransform (AfterDream)").transform;
        spawnPointCultistAfterDream6 = RyanMethod.FindGameObjectWithString(transform, "CultistTransform (AfterDream6)").transform;
        spawnPointDreamEnd = RyanMethod.FindGameObjectWithString("SpawnPosition (DreamEnd)").transform;
        spawnPointLoop6 = RyanMethod.FindGameObjectWithString("SpawnPosition (Loop6Start)").transform;
        spawnPointDream6Start = RyanMethod.FindGameObjectWithString("SpawnPosition (Dream6Start)").transform;
        spawnPointDream6End = RyanMethod.FindGameObjectWithString("SpawnPosition (Dream6End)").transform;
        spawnPointCthulhuAwake = RyanMethod.FindGameObjectWithString(transform, "CthulhuTransform (Awake)").transform;
        spawnPointCthulhuDreaming = RyanMethod.FindGameObjectWithString(transform, "CthulhuTransform (Dreaming)").transform;
        spawnPointCthulhuFinal = RyanMethod.FindGameObjectWithString(transform, "CthulhuTransform (FinalLoop)").transform;
        spawnPointGameEnd = RyanMethod.FindGameObjectWithString(transform, "SpawnPosition (GameEnd)").transform;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_gameState.isGameOver && (_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputHeld())) RespawnAtCheckpoint();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void RespawnAtCheckpoint()
    {
        if (!_gameState.CanRespawn()) return;
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: RespawnAtCheckpoint({checkpointCurrent})");
        StartCoroutine(RespawnAtCheckpointCoroutine());
    }

    IEnumerator RespawnAtCheckpointCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: RespawnAtCheckpointCoroutine({checkpointCurrent})");
        RespawnStart();
        _screenEffects.FadeOut(30);
        while (_screenEffects.isFading) yield return new WaitForEndOfFrame();
        Time.timeScale = 0;
        SpawnLevel();
        yield return new WaitForSecondsRealtime(0.25f);
        RespawnPlayer();
        yield return new WaitForSecondsRealtime(0.25f);
        //yield return new WaitForSeconds(0.25f);
        Time.timeScale = 1;
        _screenEffects.FadeIn(30);
        while (_screenEffects.isFading) yield return new WaitForEndOfFrame();
        RespawnEnd();
    }

    void RespawnStart()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("SpawnScript: RespawnStart()");
        _gameState.IsRespawning(true);
        _gameState.IsGameOver(false);
        if (_dream.dreamCurrent is CthulhuDreamScript.Dream.Dream6) return;
        if (_playerState.hasEyeballOfCthulhu) _dream.DestroyDecoyEyeballs();
        else _dream.DestroyAllEyeballs();
        //_gameState.IsGameOver(false);
    }

    void RespawnEnd()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("SpawnScript: RespawnEnd()");
        if (_madness.goingLoopy || _madness.goneLoopy) _madness.ResetMadness();
        _gameState.IsRespawning(false);
    }

    public void MovePlayer(Transform spawnPoint)
    {
        if ((bool)!spawnPoint) return;
        playerObject.transform.position = spawnPoint.transform.position;
        playerObject.transform.rotation = spawnPoint.transform.rotation;
        playerHeadObject.transform.localRotation = Quaternion.identity;
    }

    public void SpawnTorchInPlayerHand()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnTorchInPlayerHand()");
        EquippableItemScript _torchEquip = RyanMethod.GetComponentFromGameObject<EquippableItemScript>(torchObject);
        _torchEquip._interact = _torchEquip.GetComponent<InteractableItemScript>();
        _torchEquip._equipHand = playerHandLeftObject.GetComponent<PlayerHandScript>();
        _torchEquip.EquipToHandInstantaneous(false);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void SpawnLevel()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevel(): Checkpoint.{checkpointCurrent}");
        if (checkpointCurrent is not Checkpoint.GameStart) _gameController.DeempathizeWeatherNoise();
        SpawnLevelTopside();
        SpawnLevelFinal();
        SpawnLevelShrine();
        SpawnShrineEntryPath();
        SpawnDream();
        SpawnCultist();
        SpawnCthulhu();
        SpawnKOZs();
    }

    public void SpawnLevelTopside()
    {
        bool spawnLevelTopside;
        switch (checkpointCurrent)
        {
            default:
                {
                    spawnLevelTopside = false;
                    break;
                }
            case (Checkpoint.GameStart):
                {
                    spawnLevelTopside = true;
                    break;
                }
        }
        topsideLevelObject.SetActive(spawnLevelTopside);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelTopside({spawnLevelTopside})");
    }
    public void SpawnLevelTopside(bool spawnLevelTopside)
    {
        topsideLevelObject.SetActive(spawnLevelTopside);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelTopside({spawnLevelTopside})");
    }

    public void SpawnCultist()
    {
        // ACTIVE STATE
        bool spawnCultist;
        switch (checkpointCurrent)
        {
            default: spawnCultist = true; break;
            case (Checkpoint.GameStart): spawnCultist = false; break;
            case (Checkpoint.ElevatorBottom): spawnCultist = false; break;
            case (Checkpoint.Loop0): spawnCultist = false; break;
        }
        // POSITION/ROTATION/SCALE
        Transform cultistSpawnTransform;
        switch (checkpointCurrent)
        {
            default: cultistSpawnTransform = spawnPointCultistBeforeDream; break;
            case (Checkpoint.Dream2End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Loop2End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Dream3End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Loop3End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Dream4End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Loop4End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Dream5End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Loop5End): cultistSpawnTransform = spawnPointCultistAfterDream; break;
            case (Checkpoint.Dream6End):
                {
                    cultistSpawnTransform = spawnPointCultistAfterDream6;
                    _cultist.DisableFaceTowardPlayer();
                    break;
                }
            case (Checkpoint.Loop6End):
                {
                    cultistSpawnTransform = spawnPointCultistAfterDream6;
                    _cultist.DisableFaceTowardPlayer();
                    break;
                }
            case (Checkpoint.LoopFinal):
                {
                    cultistSpawnTransform = spawnPointCultistAfterDream6;
                    _cultist.DisableFaceTowardPlayer();
                    break;
                }
                //case (Checkpoint.GameEnd): cultistSpawnTransform = XXXXXXXXXX; break;
        }
        // SPAWN/DESPAWN
        cultistObject.SetActive(spawnCultist);
        // MOVE
        if ((cultistObject.transform.position - cultistSpawnTransform.position).magnitude > 0.1f || checkpointCurrent is Checkpoint.LoopFinal || _dream.dreamCurrent is CthulhuDreamScript.Dream.Dream6) MoveSpawnedObject(cultistObject, cultistSpawnTransform);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnCultist({spawnCultist}, {cultistSpawnTransform}: {cultistSpawnTransform.position}, {cultistSpawnTransform.rotation})");
    }
    public void SpawnCultist(bool spawnCultist)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnCultist({spawnCultist})");
        cultistObject.SetActive(spawnCultist);
    }

    public void SpawnCthulhu()
    {
        // SPAWN/DESPAWN
        bool spawnCthulhu;
        switch (checkpointCurrent)
        {
            default: spawnCthulhu = true; break;
            //case (Checkpoint.GameStart): spawnCthulhu = false; break;
        }
        cthulhuObject.SetActive(spawnCthulhu);
        // POSITION/ROTATION/SCALE
        Transform cthulhuSpawnTransform = spawnPointCthulhuAwake;
        Checkpoint[] checkpointsToDream = new Checkpoint[]
        {
             Checkpoint.Loop2,
             Checkpoint.Dream2Start,
             Checkpoint.Dream2End,
             Checkpoint.Loop3,
             Checkpoint.Dream3Start,
             Checkpoint.Dream3End,
             Checkpoint.Loop4,
             Checkpoint.Dream4Start,
             Checkpoint.Dream4End,
             Checkpoint.Loop5,
             Checkpoint.Dream5Start,
             Checkpoint.Dream5End,
             Checkpoint.Loop6,
             Checkpoint.Dream6Start,
        };
        foreach (Checkpoint checkpointToDream in checkpointsToDream) if (checkpointToDream == checkpointCurrent) cthulhuSpawnTransform = spawnPointCthulhuDreaming;
        if (checkpointCurrent is Checkpoint.LoopFinal || checkpointCurrent is Checkpoint.GameEnd)
        {
            cthulhuObject.transform.parent = finalLevelObject.transform;
            cthulhuSpawnTransform = spawnPointCthulhuFinal;
        }
        MoveSpawnedObject(cthulhuObject, cthulhuSpawnTransform, true);
        _cthulhu.CheckEyes();
        // INTERACT/INDICATOR
        bool allowInteraction = (cthulhuSpawnTransform == spawnPointCthulhuAwake) ? true : false;
        _cthulhu._indicator.CanShowIndicator(allowInteraction);
        _cthulhu._interact.blockInteractionOverride = !allowInteraction;
        // OTHER
        if (checkpointCurrent is not Checkpoint.GameStart) _cthulhu.RemoveCthulhuBlocker();
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnCthulhu({spawnCthulhu}, {cthulhuSpawnTransform.position})");
    }
    public void SpawnCthulhu(bool spawnCultist)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnCthulhu({spawnCultist})");
        cultistObject.SetActive(spawnCultist);
    }
    public void SpawnDream()
    {
        //if (checkpointCurrent is Checkpoint.Dream6Start) return;
        // SPAWN/DESPAWN
        bool spawnDream = false;
        Checkpoint[] checkpointsToSpawn = new Checkpoint[]
        {
            Checkpoint.Loop2,
            Checkpoint.Dream2Start,
            Checkpoint.Dream2End,
            Checkpoint.Loop3,
            Checkpoint.Dream3Start,
            Checkpoint.Dream3End,
            Checkpoint.Loop4,
            Checkpoint.Dream4Start,
            Checkpoint.Dream4End,
            Checkpoint.Loop5,
            Checkpoint.Dream5Start,
            Checkpoint.Dream5End,
            Checkpoint.Loop6,
            Checkpoint.Dream6Start,
            Checkpoint.Dream6End,
        };
        foreach (Checkpoint checkpointToSpawn in checkpointsToSpawn) if (checkpointToSpawn == checkpointCurrent) spawnDream = true;
        dreamLevelObject.SetActive(spawnDream);
        if (spawnDream) _dream.PrepareDream();
        // POSITION/ROTATION/SCALE
        Vector3 dreamSpawnPosition;
        Quaternion dreamSpawnRotation = Quaternion.identity;
        switch (checkpointCurrent)
        {
            default: dreamSpawnPosition = Vector3.zero; break;
            case (Checkpoint.Loop2): dreamSpawnPosition = Vector3.zero; break;
            case (Checkpoint.Loop3): dreamSpawnPosition = new Vector3(0, 5, 0); break;
            case (Checkpoint.Dream3Start): dreamSpawnPosition = new Vector3(0, 5, 0); break;
            case (Checkpoint.Dream3End): dreamSpawnPosition = new Vector3(0, 5, 0); break;
            case (Checkpoint.Loop4): dreamSpawnPosition = new Vector3(0, 15, 0); break;
            case (Checkpoint.Dream4Start): dreamSpawnPosition = new Vector3(0, 15, 0); break;
            case (Checkpoint.Dream4End): dreamSpawnPosition = new Vector3(0, 15, 0); break;
            case (Checkpoint.Loop5): dreamSpawnPosition = new Vector3(0, 50, 0); break;
            case (Checkpoint.Dream5Start): dreamSpawnPosition = new Vector3(0, 50, 0); break;
            case (Checkpoint.Dream5End): dreamSpawnPosition = new Vector3(0, 100, 0); break;
            case (Checkpoint.Loop6):
                {
                    dreamSpawnPosition = new Vector3(0, -49.9f, -150);
                    dreamSpawnRotation = Quaternion.identity * Quaternion.AngleAxis(180, Vector3.up);
                    break;
                }
            case (Checkpoint.Dream6Start):
                {
                    dreamSpawnPosition = new Vector3(0, -49.9f, -150);
                    dreamSpawnRotation = Quaternion.identity * Quaternion.AngleAxis(180, Vector3.up);
                    break;
                }
            case (Checkpoint.Dream6End):
                {
                    dreamSpawnPosition = new Vector3(0, -49.9f, -150);
                    dreamSpawnRotation = Quaternion.identity * Quaternion.AngleAxis(180, Vector3.up);
                    break;
                }
        }
        MoveSpawnedObject(dreamLevelObject, dreamSpawnPosition, dreamSpawnRotation);
        if (
            checkpointCurrent is Checkpoint.Dream2Start ||
            checkpointCurrent is Checkpoint.Dream3Start ||
            checkpointCurrent is Checkpoint.Dream4Start ||
            checkpointCurrent is Checkpoint.Dream5Start ||
            checkpointCurrent is Checkpoint.Dream6Start
            ) _gameController.DreamStart(checkpointCurrent);
        _dream.eyesBumpedOffTheWalls = false;
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnDream({spawnDream}, {dreamSpawnPosition}, {dreamSpawnRotation})");
    }
    public void SpawnDream(bool spawnDream)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnDream({spawnDream})");
        dreamLevelObject.SetActive(spawnDream);
        if (spawnDream) _dream.PrepareDream();
    }

    public void SpawnLevelShrine()
    {
        bool spawnLevelShrine = true;
        switch (checkpointCurrent)
        {
            default:
                {
                    spawnLevelShrine = true;
                    break;
                }
            case (Checkpoint.GameStart):
                {
                    spawnLevelShrine = false;
                    break;
                }
            case (Checkpoint.Loop6):
                {
                    _armillary.SpinRingsToHome(0.125f);
                    break;
                }
        }
        shrineLevelObject.SetActive(spawnLevelShrine);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelShrine({spawnLevelShrine})");
    }
    public void SpawnLevelShrine(bool spawnLevelShrine)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelShrine({spawnLevelShrine})");
        shrineLevelObject.SetActive(spawnLevelShrine);
    }

    public void SpawnShrineEntryPath()
    {
        bool spawnShrineEntryPath;
        Vector3 shrineEntryPathPosition = Vector3.zero;
        bool spawnShrineEntryPathLadder = false;
        bool spawnEntryElevator = true;
        switch (checkpointCurrent)
        {
            default:
                {
                    spawnShrineEntryPath = false;
                    break;
                }
            case (Checkpoint.GameStart):
                {
                    spawnShrineEntryPath = true;
                    break;
                }
            case (Checkpoint.ElevatorBottom):
                {
                    spawnShrineEntryPath = true;
                    break;
                }
            case (Checkpoint.Loop0):
                {
                    spawnShrineEntryPath = true;
                    break;
                }
            case (Checkpoint.Dream6End):
                {
                    spawnShrineEntryPath = true;
                    shrineEntryPathPosition = new Vector3(0, -35, -3);
                    spawnShrineEntryPathLadder = true;
                    spawnEntryElevator = false;
                    break;
                }
        }
        if (spawnShrineEntryPath) MoveSpawnedObject(shrineEntryPath, shrineEntryPathPosition);
        shrineEntryPath.SetActive(spawnShrineEntryPath);
        shrineEntryPath.transform.Find("Ladder").gameObject.SetActive(spawnShrineEntryPathLadder);
        if (!spawnEntryElevator) elevatorEntryObject.gameObject.SetActive(false);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnShrineEntryPath({spawnShrineEntryPath})");
    }
    public void SpawnShrineEntryPath(bool spawnShrineEntryPath)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnShrineEntryPath({spawnShrineEntryPath})");
        shrineEntryPath.SetActive(spawnShrineEntryPath);
    }

    public void SpawnLevelFinal()
    {
        bool spawnLevelFinal;
        switch (checkpointCurrent)
        {
            default:
                {
                    spawnLevelFinal = false;
                    break;
                }
            case (Checkpoint.LoopFinal):
                {
                    spawnLevelFinal = true;
                    break;
                }
            case (Checkpoint.GameEnd):
                {
                    spawnLevelFinal = true;
                    break;
                }
        }
        finalLevelObject.SetActive(spawnLevelFinal);
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelFinal({spawnLevelFinal})");
    }
    public void SpawnLevelFinal(bool spawnLevelFinal)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnLevelFinal({spawnLevelFinal})");
        finalLevelObject.SetActive(spawnLevelFinal);
    }

    public void SpawnKOZs()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnKOZs({checkpointCurrent})");
        bool spawnLoopPlatformKOZInnerPartialContainer = false;
        bool spawnLoopPlatformKOZInnerFull = true;
        bool spawnLoopPlatformKOZOuterPartialContainer = false;
        bool spawnLoopPlatformKOZOuterFull = true;
        switch (checkpointCurrent)
        {
            default: break;
            case (Checkpoint.GameStart): spawnLoopPlatformKOZOuterFull = false; break;
            case (Checkpoint.ElevatorBottom): spawnLoopPlatformKOZOuterFull = false; break;
            case (Checkpoint.Loop0): spawnLoopPlatformKOZOuterFull = false; break;
            case (Checkpoint.Dream2Start): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream2End): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream3Start): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream3End): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Loop4): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream4Start): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream4End): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Loop5): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream5Start): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream5End): spawnLoopPlatformKOZInnerPartialContainer = true; break;
            case (Checkpoint.Dream6Start): spawnLoopPlatformKOZOuterPartialContainer = true; break;
            case (Checkpoint.Dream6End): spawnLoopPlatformKOZOuterFull = false; break;
            case (Checkpoint.Loop6End): spawnLoopPlatformKOZOuterFull = true; break;
            case (Checkpoint.LoopFinal): spawnLoopPlatformKOZInnerPartialContainer = true; break;
        }
        if (spawnLoopPlatformKOZInnerPartialContainer) spawnLoopPlatformKOZInnerFull = false;
        if (spawnLoopPlatformKOZOuterPartialContainer) spawnLoopPlatformKOZOuterFull = false;
        loopPlatformKOZInnerPartialContainer.SetActive(spawnLoopPlatformKOZInnerPartialContainer);
        loopPlatformKOZInnerFull.SetActive(spawnLoopPlatformKOZInnerFull);
        loopPlatformKOZOuterPartialContainer.SetActive(spawnLoopPlatformKOZOuterPartialContainer);
        loopPlatformKOZOuterFull.SetActive(spawnLoopPlatformKOZOuterFull);
    }

    public void MoveSpawnedObject(GameObject objectToMove, Vector3 positionTarget)
    {
        objectToMove.transform.position = positionTarget;
    }
    public void MoveSpawnedObject(GameObject objectToMove, Vector3 positionTarget, Quaternion rotationTarget)
    {
        objectToMove.transform.position = positionTarget;
        objectToMove.transform.rotation = rotationTarget;
    }
    public void MoveSpawnedObject(GameObject objectToMove, Transform transformTarget)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: MoveSpawnedObject({objectToMove}, {transformTarget} [{transformTarget.position}, {transformTarget.rotation}])");
        objectToMove.transform.position = transformTarget.position;
        objectToMove.transform.rotation = transformTarget.rotation;
    }
    public void MoveSpawnedObject(GameObject objectToMove, Transform transformTarget, bool scaleObjectToTargetTransformScale)
    {
        objectToMove.transform.position = transformTarget.position;
        objectToMove.transform.rotation = transformTarget.rotation;
        if (scaleObjectToTargetTransformScale) objectToMove.transform.localScale = transformTarget.localScale;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void SpawnOutOfDream()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: SpawnOutOfDream()");
        SpawnLevelTopside(false);
        SpawnCultist();
        if (_dream.dreamLocked) _dream.EndDreamSequence();
        _dream.RaiseAllRings();
    }

    public void UpdateCheckpoint(Checkpoint checkpointTarget)
    {
        checkpointCurrent = checkpointTarget;
        UpdateSpawnPoint();
    }
    void UpdateSpawnPoint()
    {
        Transform spawnPointBefore = spawnPointCurrent;
        switch (checkpointCurrent)
        {
            default: break;
            case (Checkpoint.GameStart): spawnPointCurrent = spawnPointTopside; break;
            case (Checkpoint.ElevatorBottom): spawnPointCurrent = spawnPointElevatorBottom; break;
            case (Checkpoint.Loop0): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop1): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream1Start): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream1End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop2): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream2Start): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream2End): spawnPointCurrent = spawnPointDreamEnd; break;
            case (Checkpoint.Loop2End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop3): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream3Start): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream3End): spawnPointCurrent = spawnPointDreamEnd; break;
            case (Checkpoint.Loop3End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop4): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream4Start): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream4End): spawnPointCurrent = spawnPointDreamEnd; break;
            case (Checkpoint.Loop4End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop5): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream5Start): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Dream5End): spawnPointCurrent = spawnPointDreamEnd; break;
            case (Checkpoint.Loop5End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.Loop6): spawnPointCurrent = spawnPointLoop6; break;
            case (Checkpoint.Dream6Start): spawnPointCurrent = spawnPointDream6Start; break;
            case (Checkpoint.Dream6End): spawnPointCurrent = spawnPointDream6End; break;
            case (Checkpoint.Loop6End): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.LoopFinal): spawnPointCurrent = spawnPointAtCthulhu; break;
            case (Checkpoint.GameEnd): spawnPointCurrent = spawnPointGameEnd; break;
        }
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"SpawnScript: UpdateSpawnPoint({spawnPointBefore} ---> {spawnPointCurrent})");
    }

    void RespawnPlayer()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("SpawnScript: RespawnPlayer()");
        _playerState.IsInClimbZone(false, null);
        _playerState.IsClimbing(false, null);
        //UpdateSpawnPoint(); ///duplicate?
        //if (spawnPointCurrent == spawnPointAtCthulhu) SpawnInFrontOfCthulhu();
        if (checkpointCurrent is not Checkpoint.GameStart)
        {
            if (_playerHandLeft.equippedItemCurrent == null && checkpointCurrent is not Checkpoint.ElevatorBottom) SpawnTorchInPlayerHand();
        }
        MovePlayer(spawnPointCurrent);
        if (_dev != null) if (_dev.customSpawnPoint != null)
        {
            _spawn.MovePlayer(_dev.customSpawnPoint);
            _dev.customSpawnPoint = null;
        }
    }
}