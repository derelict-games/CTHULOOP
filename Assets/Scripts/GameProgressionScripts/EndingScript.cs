using System.Collections;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EndingScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    InteractableItemScript _interact;
    ArmillarySphereScript _armillarySmol;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource audioSource;
    AudioClip discoBallBreakingAudioClip;
    AudioClip buttonPressAudioClip;
    #endregion

    [Range(1, 50)] public int shatterChunks;
    [Range(0, 25)] public float shatterForce;
    public GameObject shatterChunkObject;
    public Color endGameScreenColor;
    GameObject idolFlames1;
    GameObject idolFlames2;
    Light idolFlamesLight1;
    Light idolFlamesLight2;
    public Transform cameraFinalLocation;
    public GameObject[] eyeballWatchers;
    public GameObject cthulhuSpotlight;
    public GameObject cthulhuFog;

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
        audioSource = GetComponent<AudioSource>();
        buttonPressAudioClip = Resources.Load<AudioClip>("Sounds/buttonPressSound");
        discoBallBreakingAudioClip = Resources.Load<AudioClip>("Sounds/SquelchSound");
        shatterChunkObject = Resources.Load<GameObject>("Prefabs/ShatterChunk");
        _armillarySmol = RyanMethod.GetComponentFromGameObject<ArmillarySphereScript>(RyanMethod.FindGameObjectWithString("ArmillarySphereSmol"));
        idolFlames1 = RyanMethod.FindGameObjectWithString("IdolFlames1");
        idolFlames2 = RyanMethod.FindGameObjectWithString("IdolFlames2");
        idolFlamesLight1 = idolFlames1.GetComponent<Light>();
        idolFlamesLight2 = idolFlames2.GetComponent<Light>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_interact.isInteracted)
        {
            AudioSource ambiencePlayer = RyanMethod.GetComponentFromGameObject<AudioSource>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
            _ambience.ContinuouslyPlayMusic(false);
            ambiencePlayer.Stop();
            RyanMethod.FindGameObjectWithString("EndpositionPanel").SetActive(false);
            //playerHeadAudioSource.PlayOneShot(buttonPressAudioClip);///
            _gameState.isGameEnding = true;
            StartCoroutine(ExtinguishFlamesCoroutine());
            _armillarySmol.SpinRingsToHome(0.75f);
            audioSource.PlayOneShot(discoBallBreakingAudioClip);
            //audioSource.PlayOneShot(discoBallBreakingAudioClip);
            Explode();
            ScarePlayerAndEndGame();
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void Explode()
    {
        shatterChunks = Random.Range(25, 50);
        shatterForce = Random.Range(5, 10);
        _cameraShake.CameraShakeInstantaneous(5, 0.25f);
        for (int i = 0; i < shatterChunks; i++)
        {
            GameObject[] goreChunkObjects = new GameObject[shatterChunks];
            goreChunkObjects[i] = Instantiate(shatterChunkObject, transform.position + Random.insideUnitSphere / 5, Quaternion.identity);
            goreChunkObjects[i].GetComponent<GoreChunkScript>().DoGoreChunkThings();
            goreChunkObjects[i].GetComponent<Rigidbody>().AddForce(shatterForce * Random.insideUnitSphere, ForceMode.Impulse);
        }
        MeshRenderer[] meshes = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes) mesh.enabled = false;
    }

    IEnumerator ExtinguishFlamesCoroutine()
    {
        ParticleSystem particleSystem1 = idolFlames1.GetComponent<ParticleSystem>();
        ParticleSystem particleSystem2 = idolFlames2.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule mainModule1 = particleSystem1.main;
        ParticleSystem.MainModule mainModule2 = particleSystem2.main;
        mainModule1.loop = false;
        mainModule2.loop = false;
        float intensityBefore = idolFlamesLight1.intensity;
        float rangeBefore = idolFlamesLight1.range;
        int framesForExtinguish = 60;
        float intensitySpeed = intensityBefore / framesForExtinguish;
        float rangeSpeed = rangeBefore / framesForExtinguish;
        torchObject.GetComponent<AudioSource>().volume = 0.1f;
        idolFlames1.GetComponent<AudioSource>().volume = 0;
        idolFlames2.GetComponent<AudioSource>().volume = 0;
        _weather.gameObject.SetActive(false);
        while (idolFlamesLight1.intensity > 0)
        {
            yield return new WaitForEndOfFrame();
            float intensity = Mathf.MoveTowards(idolFlamesLight1.intensity, 0, intensitySpeed);
            idolFlamesLight1.intensity = intensity;
            idolFlamesLight2.intensity = intensity;
            float range = Mathf.MoveTowards(idolFlamesLight1.range, 0, rangeSpeed);
            idolFlamesLight1.range = range;
            idolFlamesLight2.range = range;
        }
        idolFlamesLight1.enabled = false;
        idolFlamesLight2.enabled = false;
    }

    public void ScarePlayerAndEndGame()
    {
        //_gameState.isGameEnding = true;
        // DISABLE HEAD BOB
        _headBob.DisableHeadBob();
        _headBob.enabled = false;
        // PREP FOR GOING LOOPY
        _madness.playerMadnessBuildupRate = 3;
        // OTHER
        playerHeadAudioSource.pitch = 0.25f;
        _cthulhu.cthulhuAudioSource.pitch = 0.25f;
        ambiencePlayer.volume = 1;
        elevatorEscapeObject.SetActive(false);
        // BEGIN ENDGAME CUTSCENE
        StartCoroutine(ScarePlayerAndEndGameCoroutine());
    }

    public IEnumerator ScarePlayerAndEndGameCoroutine()
    {
        AudioClip gameEndMusic = Resources.Load<AudioClip>("Music/GameEndMusic/534506__audio_dread__creepy-foreboding-horror-music");
        yield return new WaitForSeconds(5);
        ambiencePlayer.PlayOneShot(gameEndMusic);
        yield return new WaitForSeconds(3);
        StartCoroutine(_camera.CameraLookAtCoroutine(cthulhuHeadObject, 90));
        float fovBefore = _camera.FOVCurrentVertical;
        yield return new WaitForSeconds(1.5f);
        float t = 0;
        float tPow = 0;
        _cameraShake.cameraShakeTransform = cameraObject.transform;
        float localScaleInitial = _cthulhu.transform.localScale.x;
        _madness.GoingLoopy(true);
        _gameState.IsCutscene(true);
        while (_cthulhu.transform.localScale.x < 69)
        {
            yield return new WaitForEndOfFrame();
            // MAKE CTHULHU GROW
            _cthulhu.transform.localScale = Vector3.MoveTowards(_cthulhu.transform.localScale, Vector3.one * 69, 0.045f * 60 * Time.deltaTime);
            _camera.CameraLookAt(cthulhuHeadObject);
            _cthulhu.ScrapeSound();
            // BUILD UP INTENSITY
            t = Mathf.InverseLerp(localScaleInitial, 69, _cthulhu.transform.localScale.x);
            tPow = Mathf.Pow(t, 0.25f);
            _cameraShake.CameraShakeCoroutineContinuous(t);
            _camera.SetFOVOverride(Mathf.Lerp(fovBefore, 50, t), 0.05f);
            _screenEffects.FadeInstantaneous(Mathf.Max(0, Mathf.Pow(t, 2f)), endGameScreenColor);
            if (!playerEarLeftAudioSource.isPlaying)
            {
                _cthulhu.GurgleSound(playerEarLeftAudioSource, t);
                _cthulhu.GurgleSound(playerEarRightAudioSource,t);
                _cthulhu.GurgleSound(playerEarLeftAudioSource, t);
                _cthulhu.GurgleSound(playerEarRightAudioSource,t);
                _cthulhu.GurgleSound(playerEarLeftAudioSource, t);
            }
            if (!playerEarRightAudioSource.isPlaying)
            {
                _cthulhu.GurgleSound(playerEarRightAudioSource, t);
                _cthulhu.GurgleSound(playerEarLeftAudioSource, t);
                _cthulhu.GurgleSound(playerEarRightAudioSource,t);
                _cthulhu.GurgleSound(playerEarLeftAudioSource, t);
                _cthulhu.GurgleSound(playerEarRightAudioSource,t);
            }
            playerHeadAudioSource.volume = Mathf.Pow(t, 0.25f);
            if (!playerHeadAudioSource.isPlaying)
            {
                playerHeadAudioSource.PlayOneShot(_cthulhu.monsterWailingSound);
                playerHeadAudioSource.PlayOneShot(_cthulhu.monsterWailingSound);
                playerHeadAudioSource.PlayOneShot(_cthulhu.monsterWailingSound);
            }
            _cthulhu.cthulhuAudioSource.volume = Mathf.Pow(t, 0.25f);
            if (!_cthulhu.cthulhuAudioSource.isPlaying)
            {
                _cthulhu.cthulhuAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
                _cthulhu.cthulhuAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
                _cthulhu.cthulhuAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
            }
        }
        yield return new WaitForSeconds(0.5f);
        playerHeadAudioSource.volume = 0;
        playerEarLeftAudioSource.volume = 0;
        playerEarRightAudioSource.volume = 0;
        _cthulhu.cthulhuAudioSource.volume = 0;
        playerBodyObject.GetComponent<AudioSource>().volume = 0;
        torchObject.GetComponent<AudioSource>().volume = 0;
        RyanMethod.FindGameObjectWithString("InfrasoundPlayer").GetComponent<AudioSource>().volume = 0;
        _madness.GoingLoopy(false);
        cthulhuFog.transform.localPosition = new Vector3(0, 1.25f, 0);
        foreach (GameObject eyeballWatcher in eyeballWatchers) eyeballWatcher.SetActive(false);
        cthulhuSpotlight.SetActive(false);
        yield return new WaitForSeconds(4.5f);
        _cthulhu.cthulhuAudioSource.volume = 1;
        _cthulhu.cthulhuAudioSource.pitch = 0.4f;
        _cthulhu.cthulhuAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        playerHeadAudioSource.volume = 1;
        playerHeadAudioSource.pitch = 0.4f;
        playerHeadAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        playerEarLeftAudioSource.volume = 1;
        playerEarLeftAudioSource.pitch = 0.4f;
        playerEarLeftAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        playerEarRightAudioSource.volume = 1;
        playerEarRightAudioSource.pitch = 0.4f;
        playerEarRightAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        _cthulhu.cthulhuAudioSource.PlayOneShot(_cthulhu.monsterAlienGrowlSound);
        t = 1;
        playerHeadObject.transform.position = cameraFinalLocation.position;
        playerHeadObject.transform.rotation = cameraFinalLocation.rotation;
        _camera.CameraLookAt(cthulhuHeadObject);
        playerHandLeftObject.SetActive(false);
        while (_cthulhu.cthulhuAudioSource.isPlaying)
        {
            //t = Mathf.MoveTowards(t, 0.5f, 0.0005f);
            t = Mathf.MoveTowards(t, 0, 0.0025f);
            _screenEffects.FadeInstantaneous(t, endGameScreenColor);
            playerHeadObject.transform.position += Vector3.forward * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        // CLOSE APPLICATION
        //_dev.DisplayDebugText("GAME CLOSE");
        Application.Quit();
    }
}