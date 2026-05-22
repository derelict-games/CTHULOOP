//using System;
using System.Collections;
using UnityEngine;
using static SpawnScript;

public class LoopRoomScript : RyanBehaviour
{
    GameObject[] loopRoomLoops;
    GameObject loop6Path;
    AudioSource loopRoomAudioSource;
    AudioSource[] loopRoomLoopAudioSources;
    AudioClip planetImpactSound;
    bool loopPlatformCoroutineRunning;
    GameObject loopPlatform;
    Transform loopRoomTransform;
    GameObject portal;
    GameObject loopRoomLight;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        FindStuff();
    }

    void FindStuff()
    {
        // AUDIO
        loopRoomAudioSource = GetComponent<AudioSource>();
        planetImpactSound = Resources.Load<AudioClip>("Sounds/planetImpactSound");
        // GAMEOBJECTS
        loop6Path = _gameController.loop6Path;
        loopRoomLoops = new GameObject[6];
        loopRoomLoopAudioSources = new AudioSource[6];
        for (int i = 0; i < loopRoomLoops.Length; i++)
        {
            loopRoomLoops[i] = transform.GetChild(i).gameObject;
            loopRoomLoopAudioSources[i] = loopRoomLoops[i].GetComponent<AudioSource>();
        }
        loopPlatform = RyanMethod.FindGameObjectWithString(transform, "LoopPlatform");
        loopRoomTransform = RyanMethod.FindGameObjectWithString("LoopRoomSpawnPoint").transform;
        portal = RyanMethod.FindGameObjectWithString(transform, "Portal");
        loopRoomLight = RyanMethod.FindGameObjectWithString(transform, "LoopRoomLight");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void HandleProgression()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("LoopRoomScript: HandleProgression()");
        if (_spawn.checkpointCurrent is Checkpoint.Loop0 || _spawn.checkpointCurrent is Checkpoint.ElevatorBottom) _gameController.CurrentLoopComplete(true);
        if (!_gameController.currentLoopComplete) return;
        switch (_spawn.checkpointCurrent)
        {
            default: break;
            case (Checkpoint.Loop0):  _gameController.LoopStart(Checkpoint.Loop1); break;
            case (Checkpoint.ElevatorBottom):  _gameController.LoopStart(Checkpoint.Loop1); break; 
            case (Checkpoint.Dream1End): _gameController.LoopStart(Checkpoint.Loop2); break;
            case (Checkpoint.Loop2End): _gameController.LoopStart(Checkpoint.Loop3); break;
            case (Checkpoint.Loop3End): _gameController.LoopStart(Checkpoint.Loop4); break;
            case (Checkpoint.Loop4End): _gameController.LoopStart(Checkpoint.Loop5); break;
            case (Checkpoint.Loop5End): _gameController.LoopStart(Checkpoint.Loop6); break;
            case (Checkpoint.Loop6End): _gameController.LoopStart(Checkpoint.LoopFinal); break;
        }
        _gameController.CurrentLoopComplete(false);
        if (_spawn.checkpointCurrent is not Checkpoint.Loop6) _spawn.SpawnLevel();
    }

    public IEnumerator ManageLoopRoomLockCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("LoopRoomScript: ManageLoopRoomLockCoroutine()");
        _move.OverrideMovementSpeed(new Vector3(2, 0, 2));
        _gameState.CanPauseBlock(true);
        StartCoroutine(RescaleLoopRoomCoroutine(60));
        StartCoroutine(RescaleLoopRoomFloorCoroutine(loopPlatform));
        for (int i = 0; i < loopRoomLoops.Length; i++)
        {
            StartCoroutine(ManageLoopRoomLoopsCoroutine(loopRoomLoops[i], 30, i));
            yield return new WaitForSeconds(0.25f);
        }
        while (loopPlatformCoroutineRunning) yield return new WaitForEndOfFrame();
        _playerState.CanMoveSelfBlock(false);
        yield return new WaitForSeconds(5);
        //loopRoomAudioSource.enabled = false;
        _dream.RaiseRingContainer(this.gameObject, 10, 240, loopRoomAudioSource);
        //_gameController.LoopStart(Checkpoint.Loop6);
        _gameState.CanPauseBlock(false);
    }

    public IEnumerator ManageLoopRoomLoopsCoroutine(GameObject loopRoomLoop, int framesForMovement, int loopRoomLoopSiblingIndex)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("LoopRoomScript: ManageLoopRoomLoopsCoroutine()");
        float degreesToRotate = Quaternion.Angle(loopRoomLoop.transform.rotation, Quaternion.Euler(Vector3.zero));
        float degreesPerFrame = degreesToRotate / (float)framesForMovement;
        FloatAndSpinScript _float = loopRoomLoop.GetComponent<FloatAndSpinScript>();
        while (loopRoomLoop.transform.rotation.eulerAngles.z > 0)
        {
            _float.floatXAmplitude = Mathf.Lerp(_float.floatXAmplitude, 0, 0.125f);
            _float.floatYAmplitude = Mathf.Lerp(_float.floatYAmplitude, 0, 0.125f);
            loopRoomLoop.transform.rotation = Quaternion.RotateTowards(loopRoomLoop.transform.rotation, Quaternion.Euler(Vector3.zero), degreesPerFrame);
            yield return new WaitForEndOfFrame();
        }
        _float.enabled = false;
        AudioSource audioSource = loopRoomLoopAudioSources[loopRoomLoopSiblingIndex];
        if (loopRoomLoop.transform.GetSiblingIndex() == 5)
        {
            TeleportToLoop6();
            loopRoomAudioSource.loop = false;
            loopRoomAudioSource.spatialBlend = 0;
            loopRoomAudioSource.volume = 0.15f;
        }
        if (loopRoomLoopSiblingIndex > 0) loopRoomLoopAudioSources[loopRoomLoopSiblingIndex - 1].Stop();
        audioSource.Stop();
        audioSource.volume = 1;
        audioSource.pitch = 1.25f + Random.value / 10;
        audioSource.PlayOneShot(planetImpactSound);
    }

    public IEnumerator RescaleLoopRoomCoroutine(int framesForMovement)
    {
        float scaleTarget = 2.5f;
        float scalesToScale = Mathf.Abs(transform.localScale.x - scaleTarget);
        float scalesPerFrame = scalesToScale / (float)framesForMovement;
        while (Mathf.Abs(transform.localScale.x - scaleTarget) >= scalesPerFrame)
        {
            float newScale = Mathf.MoveTowards(transform.localScale.x, scaleTarget, scalesPerFrame);
            transform.localScale = new Vector3(newScale, transform.localScale.y, newScale);
            yield return new WaitForEndOfFrame();
        }
        transform.localScale = new Vector3(scaleTarget, transform.localScale.y, scaleTarget);
    }

    public IEnumerator RescaleLoopRoomFloorCoroutine(GameObject loop6Platform)
    {
        loopPlatformCoroutineRunning = true;
        loop6Platform.transform.localPosition = new Vector3(0, -1.2499f, 0);
        loop6Platform.transform.parent = null;
        while (Mathf.Abs(loop6Platform.transform.localScale.x - 25) > 0.01f)
        {
            yield return new WaitForEndOfFrame();
            loop6Platform.transform.localScale = Vector3.MoveTowards(loop6Platform.transform.localScale, new Vector3(25, loop6Platform.transform.localScale.y, 25), 0.25f * 60 * Time.deltaTime);
        }
        yield return new WaitForSeconds(1);
        loopPlatformCoroutineRunning = false;
    }

    void TeleportToLoop6()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("LoopRoomScript: TeleportToLoop6()");
        _spawn.UpdateCheckpoint(Checkpoint.Loop6);
        loop6Path.SetActive(true);
        playerObject.transform.parent = transform;
        transform.parent = loop6Path.transform;
        transform.localPosition = new Vector3(0, 2, 0);
        playerObject.transform.parent = null;
        loopPlatform.SetActive(false);
        _armillary.SpinRingsToHome(0.1f);
        _gameController.CurrentLoopComplete(false);
        _move.OverrideMovementSpeed(false);
    }

    public void ResetLoopRoom()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"LoopRoomScript: ResetLoopRoom()");
        loopRoomObject.transform.parent = shrineLevelObject.transform;
        foreach (GameObject ring in loopRoomLoops)
        {
            ring.transform.RotateAround(ring.transform.position, ring.transform.forward, 90);
            ring.transform.localPosition = Vector3.zero;
        }
        portal.transform.localPosition = Vector3.zero;
        loopRoomLight.transform.localPosition = Vector3.zero;
        // ROTATE LOOP ROOM
        transform.localPosition = new Vector3(0, 1, 33);
        transform.localRotation = new Quaternion(0.27257347106933596f, 0.036755528301000598f, -0.12395507097244263f, 0.9534085988998413f);
    }
}