using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;
using static CthulhuDreamScript;
using static SpawnScript;

public class GameControllerLevelScript : RyanBehaviour
{
    #region PROGRESSION
    [Header("PROGRESSION")]
    public bool elevatorStart;
    public bool currentLoopComplete;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    public GameObject level_Topside;
    public GameObject level_Shrine;
    public GameObject level_Dream;
    public GameObject object_Cthulhu;
    public GameObject directionalLightTopsideObject;
    GameObject nonEuclideanGeometry;
    public DetectionZoneScript _detection1;
    public DetectionZoneScript _detection2;
    public GameObject loop6Path;
    GameObject eyeball1Tentacle;
    #endregion

    #region OTHER
    [Header("OTHER")]
    public AudioSource ambiencePlayerAudioSource;
    public Vector3 cthulhuSleepingPosition;
    public Vector3 cthulhuAwakePosition;
    public Vector3 cthulhuFinalPosition;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        // TARGET 60FPS
        Application.targetFrameRate = 60;
        FindStuff();
    }

    void FindStuff()
    {
        ambiencePlayerAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
        loop6Path = RyanMethod.FindGameObjectWithString("Loop6Path");
        _detection1 = RyanMethod.GetComponentFromGameObject<DetectionZoneScript>(RyanMethod.FindGameObjectWithString("DetectionZone1"));
        _detection2 = RyanMethod.GetComponentFromGameObject<DetectionZoneScript>(RyanMethod.FindGameObjectWithString("DetectionZone2"));
        nonEuclideanGeometry = RyanMethod.FindGameObjectWithString("NonEuclideanGeometry");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        loop6Path.SetActive(false);/////////////
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //
        if (_dream.dreamCurrent is CthulhuDreamScript.Dream.Dream6)
        {
            if (_detection1.playerInDetectionZone)
            {
                _detection1.playerInDetectionZone = false;
                _detection1.enabled = false;
                _armillary.armillarySphereLight.range = 100;//string
                _armillary.MakeRingsResumeSpinning();
            }
            if (_detection2.playerInDetectionZone)
            {
                _detection2.playerInDetectionZone = false;
                _detection2.enabled = false;
                loop6Path.SetActive(false);
                DreamStart(Checkpoint.Dream6Start);
            }
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region  0th LOOP
    public void ElevatorStart()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: ElevatorStart()");
        elevatorStart = true;
        //Debug.Log("PLAYER HAS DESCENDED ELEVATOR");
        _gameState.CanRespawn(false);
        DeempathizeWeatherNoise();
        RyanMethod.FindGameObjectWithString("TerrainTopside").GetComponent<TerrainCollider>().enabled = false;
        StartCoroutine(_exposition.OpeningExposition());
        StartCoroutine(FadeDirectionalLight());
        //_weather.ambientFogDensity = 0; //is this helpful??
        _spawn.SpawnLevelShrine(true);
        //GameObject.Find("Elevator").transform.Find("ElevatorControls").Find("ElevatorButtonDown").GetComponent<InteractTriggerScript>().blockInteractionOverride = true;
    }

    public void DeempathizeWeatherNoise()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: DeempathizeWeatherNoise()");
        _weather.rainDensity = 1;
        _weather.rainIntensity = 1;
        _weather.lightningIntensity = Mathf.RoundToInt(_weather.lightningIntensity / 2);
        _weather.ApplyThunderLowPassFilter(true, 1000);
    }

    IEnumerator FadeDirectionalLight()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: FadeDirectionalLight()");
        directionalLightTopsideObject = RyanMethod.FindGameObjectWithString("DirectionalLightTopside");
        Light directionalLightTopsideLight = directionalLightTopsideObject.GetComponent<Light>();
        float lerpSpeed = 0.05f;
        float T = 0;///////////////////////////////
        while (directionalLightTopsideLight.intensity >= lerpSpeed)
        {
            T += Time.deltaTime;//////////////////////
            if (T > 25) yield break;////////////////////////////
            directionalLightTopsideLight.intensity = Mathf.Lerp(directionalLightTopsideLight.intensity, 0, lerpSpeed * 60 * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        directionalLightTopsideLight.intensity = 0;
    }
    public void ElevatorEnd()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: ElevatorEnd()");
        _spawn.UpdateCheckpoint(Checkpoint.ElevatorBottom);
        elevatorEntryObject.transform.parent = _spawn.shrineEntryPath.transform;
        _spawn.SpawnLevelTopside(false);///should we destroy it instead???
        _armillary.armillarySphereLight.gameObject.SetActive(true);
        _gameState.CanRespawn(true);
        if (_cthulhu.cthulhuBlocker.activeSelf) _cthulhu.RemoveCthulhuBlocker();
        _gameController.CurrentLoopComplete(true);
    }

    public void DestroyDream()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: DestroyDream()");
        _dream.DestroyDecoyEyeballs();
        _spawn.SpawnDream(false);
    }

    public void LoopStart(Checkpoint loopCheckpointTarget)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"GameControllerLevelScript: LoopStart({loopCheckpointTarget})");
        _spawn.UpdateCheckpoint(loopCheckpointTarget);
        _spawn.SpawnLevel();
        switch (loopCheckpointTarget)
        {
            default: break;
            case (Checkpoint.Loop2): eyeball1Tentacle.SetActive(false); break;
            case (Checkpoint.Loop6):
                {
                    RyanMethod.FindGameObjectWithString(dreamLevelObject.transform, "EntryKOZs").SetActive(false);
                    StartCoroutine(_loopRoom.ManageLoopRoomLockCoroutine());
                    _armillary.armillarySphereLight.range = 20;
                    _armillary._strobe.intensityMin = 5;
                    _armillary._strobe.intensityMax = 25;
                break;
                }
        }
    }
    #endregion
    public void DreamStart(Checkpoint loopCheckpointTarget)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"GameControllerLevelScript: DreamStart({loopCheckpointTarget})");
        _spawn.UpdateCheckpoint(loopCheckpointTarget);
        switch (loopCheckpointTarget)
        {
            default: break;
            case (Checkpoint.Dream1Start):
                {
                    // SPAWN EYEBALL BEHIND PLAYER
                    eyeball1Tentacle = Instantiate(Resources.Load<GameObject>("Prefabs/EyeballTentacle"));
                    eyeball1Tentacle.transform.position = playerObject.transform.position - (playerObject.transform.forward * 2.5f) + Vector3.up * 0.25f;
                    break;
                }
            case (Checkpoint.Dream2Start):
                {
                    _dream.AllowAccessToDreamAndSpawnEyeballs();
                    break;
                }
            case (Checkpoint.Dream3Start):
                {
                    _dream.AllowAccessToDreamAndSpawnEyeballs();
                    break;
                }
            case (Checkpoint.Dream4Start):
                {
                    _dream.AllowAccessToDreamAndSpawnEyeballs();
                    break;
                }
            case (Checkpoint.Dream5Start):
                {
                    _dream.AllowAccessToDreamAndSpawnEyeballs();
                    break;
                }
            case (Checkpoint.Dream6Start):
                {
                    //_dream.AllowAccessToDreamAndSpawnEyeballs();
                    _weather.ShowClouds(false);
                    _dream.MakeLoopWallClosedMaterialGlow(false, true);
                    if (!_dream.wallsClosedObject.activeSelf) _dream.wallsClosedObject.SetActive(true);
                    if (!_dream.dream6AlreadyStarted) _dream.LowerOuterRingsImmediate();
                    break;
                }
        }
    }

    public void DreamEnd(Checkpoint loopCheckpointTarget)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"GameControllerLevelScript: DreamEnd({loopCheckpointTarget})");
        _spawn.UpdateCheckpoint(loopCheckpointTarget);
        switch (loopCheckpointTarget)
        {
            default: break;
            case (Checkpoint.Dream1End):
                {
                    RyanMethod.FindGameObjectWithString("Spotlight (Cthulhu)").GetComponent<Light>().enabled = true;
                    break;
                }
            case (Checkpoint.Dream2End):
                {
                    break;
                }
            case (Checkpoint.Dream3End):
                {
                    break;
                }
            case (Checkpoint.Dream4End):
                {
                    break;
                }
            case (Checkpoint.Dream5End):
                {
                    break;
                }
            case (Checkpoint.Dream6End):
                {
                    _spawn.SpawnShrineEntryPath();
                    loopRoomObject.SetActive(true);
                    _loopRoom.ResetLoopRoom();
                    _spawn.SpawnCthulhu();
                    _weather.ambientFogDensity = 5;
                    break;
                }
        }
    }

    public void DestroyDream6()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("GameControllerLevelScript: DestroyDream6()");
        DestroyDream();
        _spawn.SpawnShrineEntryPath(false);
        _spawn.SpawnKOZs();
        _weather.ShowClouds(true);
        _spawn.spawnPointCurrent = _spawn.spawnPointAtCthulhu;
    }

    #region  ENDING
    public void UnlockFinalBoss()
    {

    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void CurrentLoopComplete(bool value)
    {
        currentLoopComplete = value;
    }
}