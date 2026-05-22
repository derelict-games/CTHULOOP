using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMadnessScript : RyanBehaviour
{
    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject madnessBarEmptyObject;
    GameObject madnessBarFillObject;
    GameObject madnessBarCoverObject;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource heartbeatAudioSource;
    AudioClip heartbeatSound;
    AudioClip madnessRecoverySound;
    AudioClip monsterWailingSound;
    AudioSource infrasoundAudioSource;
    #endregion

    #region COMPONENTS
    [Header("COMPONENTS")]
    RawImage madnessBarEmptyImage;
    RawImage madnessBarFillImage;
    RectTransform madnessBarFillRectTransform;
    RawImage madnessBarCoverImage;
    RectTransform madnessBarCoverRectTransform;
    TextMeshProUGUI madnessText;
    public TextMeshProUGUI gameOverText1;
    public TextMeshProUGUI gameOverText2;
    public Image gameOverImage1;
    public Image gameOverImage2;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool goingLoopy;
    public bool goingUnloopy;
    public bool goneLoopy;
    public bool heartbeatStale;
    #endregion

    #region MADNESS METRICS
    [Header("MADNESS METRICS")]
    [Range(0, 100)] public float playerMadnessMax = 100;
    [Range(0, 100)] public float playerMadnessCurrent = 0;
    [Range(0, 10)] public float playerMadnessBuildupRate;
    [Range(0, 10)] public float playerMadnessBuilddownRate;
    public float percentMadness;
    public float percentSanity;
    public float secondsSinceMadnessBuildup;
    public float secondsSinceMadnessBuilddown;
    #endregion

    #region OTHER
    [Header("OTHER")]
    float madnessBarAlpha;
    public Color gameOverScreenColor;
    #endregion

    #region MADNESS EFFECTS
    [Header("MADNESS EFFECTS")]
    public float lensDistortionIntensity;
    public float lensDistortionIntensityPreviousFrame;
    public float lensDistortionX;
    public float lensDistortionY;
    public float timeAtLastHeartbeat;
    public float theta;
    [Range(0, 5)] public float heartbeatsPerSecondMin;
    [Range(0, 5)] public float heartbeatsPerSecondMax;
    public float heartbeatsPerSecondCurrent;
    public float madnessFrequency;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        madnessBarEmptyObject = RyanMethod.FindGameObjectWithString("MadnessBarEmpty");
        madnessBarEmptyImage = madnessBarEmptyObject.GetComponent<RawImage>();
        madnessBarFillObject = RyanMethod.FindGameObjectWithString("MadnessBarFill");
        madnessBarFillImage = madnessBarFillObject.GetComponent<RawImage>();
        madnessBarFillRectTransform = madnessBarFillObject.GetComponent<RectTransform>();
        madnessBarCoverObject = RyanMethod.FindGameObjectWithString("MadnessBarCover");
        madnessBarCoverImage = madnessBarCoverObject.GetComponent<RawImage>();
        madnessBarCoverRectTransform = madnessBarCoverObject.GetComponent<RectTransform>();
        madnessText = GetComponentInChildren<TextMeshProUGUI>();
        playerMadnessCurrent = 0;
        UpdateMadnessGauge();
        infrasoundAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(RyanMethod.FindGameObjectWithString("InfrasoundPlayer"));
        heartbeatAudioSource = playerBodyObject.GetComponent<AudioSource>();
        heartbeatSound = Resources.Load<AudioClip>("Sounds/heartbeatSound");
        madnessRecoverySound = Resources.Load<AudioClip>("Sounds/spookySwellSound");
        theta = 0;
        gameOverText1 = GameObject.Find("GameOverText1").GetComponent<TextMeshProUGUI>();
        gameOverText2 = GameObject.Find("GameOverText2").GetComponent<TextMeshProUGUI>();
        gameOverImage1 = GameObject.Find("GameOverImage1").GetComponent<Image>();
        gameOverImage2 = GameObject.Find("GameOverImage2").GetComponent<Image>();
        monsterWailingSound = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterWailingSound");
        FadeOutGameOverScreen(1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        percentMadness = Mathf.Clamp((playerMadnessCurrent / playerMadnessMax), 0, 100);
        percentSanity = (1 - percentMadness);
        madnessBarFillRectTransform.eulerAngles = new Vector3(45 * percentMadness * Mathf.Sin(Time.time * 5 * percentMadness), 0, 0);
        if (goingLoopy)
        {
            secondsSinceMadnessBuildup += Time.deltaTime;
            if (!goneLoopy) BuildupMadness();
            MadnessEffects();
            if (playerMadnessCurrent >= playerMadnessMax && !goneLoopy && !_gameState.isJumpScareOnScreen && !_gameState.isCutscene) GoneLoopy();
        }
        if (goingUnloopy)
        {
            if (secondsSinceMadnessBuilddown == 0) secondsSinceMadnessBuilddown = secondsSinceMadnessBuildup;
            else secondsSinceMadnessBuilddown -= Time.deltaTime;
            if (goingLoopy) BuildDownMadnessInitial();
            BuildDownMadness();
            MadnessEffects();
        }
        if (!goingLoopy && !goingUnloopy) FadeMadnessBar(0, 180);
        if (_gameState.isGameOver) GameOverMadness();
    }

    public void GoingLoopy(bool value)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: GoingLoopy({value})");
        goingLoopy = value;
    }

    public void GoingUnloopy(bool value)
    {
        //Debug.Log($"GoingUnloopy({value})");
        goingUnloopy = value;
    }

    public void GoneLoopy(bool value)
    {
        goneLoopy = value;
    }

    public void BuildupMadness()
    {
        if (goneLoopy) return;
        playerMadnessCurrent += playerMadnessBuildupRate * Time.deltaTime;
        if (!_gameState.isCutscene) UpdateMadnessGauge();
    }

    void BuildDownMadnessInitial()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: BuildDownMadnessInitial()");
        GoneLoopy(false);
        GoingLoopy(false);
        PlayMadnessRecoverySound();
    }

    void BuildDownMadness()
    {
        //if (goneLoopy) return;
        playerMadnessCurrent -= playerMadnessBuilddownRate * Time.deltaTime;
        if (playerMadnessCurrent < 0)
        {
            playerMadnessCurrent = 0;
            GoingUnloopy(false);
            secondsSinceMadnessBuildup = 0;
        }
        UpdateMadnessGauge();
    }

    public void MadnessEffects()
    {
        // ADJUST VIGNETTE
        _screenEffects.MadnessVignette(playerMadnessCurrent / 10, _screenEffects.madnessLerpSpeed);
        float rate = (goingLoopy) ? playerMadnessBuildupRate : playerMadnessBuildupRate * 3;
        // ADJUST HEARTBEAT SPEED BASED ON HOW LOOPY THE PLAYER IS
        heartbeatsPerSecondCurrent = (heartbeatsPerSecondMin + percentMadness * (heartbeatsPerSecondMax - heartbeatsPerSecondMin)) / rate;
        // ADJUST LENS DISTORTION
        theta += Time.deltaTime * heartbeatsPerSecondCurrent * 2;
        float intensityAmplitude = percentMadness * 15;
        lensDistortionIntensity = _screenEffects.lensDistortionIntensityDefault + Mathf.Abs(intensityAmplitude * Mathf.Sin(theta));
        lensDistortionX = _screenEffects.lensDistortionXDefault - Mathf.Abs(percentMadness * Mathf.Sin(theta + Mathf.PI / 2));
        lensDistortionY = _screenEffects.lensDistortionYDefault + Mathf.Abs(percentMadness * Mathf.Sin(theta));
        _screenEffects.LensDistortion(lensDistortionX, lensDistortionY, lensDistortionIntensity);
        // CHECK IF SHUOLD HEARTBEAT SOUND
        float centerCurrent = _screenEffects.lensDistortionIntensityDefault + intensityAmplitude / 2;
        bool greaterThanCenter = (lensDistortionIntensity >= centerCurrent);
        if (heartbeatStale && greaterThanCenter) heartbeatStale = false;
        if (!heartbeatStale && !greaterThanCenter) HeartbeatSound();
    }

    void HeartbeatSound()
    {
        //Debug.LogError("DOKI DOKI");
        float timeAtThisHeartbeat = Time.time;
        float timeSinceLastHeartbeat = timeAtThisHeartbeat - timeAtLastHeartbeat;
        timeAtLastHeartbeat = timeAtThisHeartbeat;
        heartbeatAudioSource.Stop();
        heartbeatAudioSource.PlayOneShot(heartbeatSound);
        heartbeatStale = true;
    }

    public void ResetMadness()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: ResetMadness()");
        BuildDownMadnessInitial();
        playerMadnessCurrent = 0;
        infrasoundAudioSource.volume = 0.25f;
        infrasoundAudioSource.pitch = 1;
        _screenEffects.LensDistortion(_screenEffects.lensDistortionXDefault, _screenEffects.lensDistortionYDefault, _screenEffects.lensDistortionIntensityDefault);
        FadeOutGameOverScreen(60);
        theta = 0;
    }

    public void FadeOutGameOverScreen(int framesForFadeOut)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: FadeOutGameOverScreen({framesForFadeOut})");
        //gameOverText.enabled = false;
        _task.Fade(gameOverText1, 0, framesForFadeOut);
        _task.Fade(gameOverText2, 0, framesForFadeOut);
        _task.Fade(gameOverImage1, 0, framesForFadeOut);
        _task.Fade(gameOverImage2, 0, framesForFadeOut);
    }

    public void FadeMadnessBar(float alphaTarget, int framesForFade)
    {
        madnessText.enabled = true;
        madnessBarEmptyObject.SetActive(true);
        madnessBarAlpha = Mathf.MoveTowards(madnessBarAlpha, alphaTarget, 1 / (float)framesForFade);
        _task.FadeTextInstantaneous(madnessText, madnessBarAlpha);
        _task.FadeImageInstantaneous(madnessBarEmptyImage, madnessBarAlpha);
        _task.FadeImageInstantaneous(madnessBarFillImage, Mathf.Pow(madnessBarAlpha, 5));
        _task.FadeImageInstantaneous(madnessBarCoverImage, madnessBarAlpha);
    }

    public void UpdateMadnessGauge()
    {
        madnessBarCoverRectTransform.localScale = new Vector3(percentSanity, madnessBarCoverRectTransform.localScale.y, madnessBarCoverRectTransform.localScale.z);
        FadeMadnessBar(1, 180);
    }

    public void GoneLoopy()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: GoneLoopy()");
        GoneLoopy(true);
        AudioSource playerHeadAudioSource = playerHeadObject.GetComponent<AudioSource>();
        playerHeadAudioSource.Stop();
        playerHeadAudioSource.pitch = 0.5f;
        playerHeadAudioSource.PlayOneShot(monsterWailingSound);
        gameOverText1.enabled = true;
        gameOverText2.enabled = true;
        StartCoroutine(GoneLoopyCoroutine());
    }

    IEnumerator GoneLoopyCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: GoneLoopyCoroutine()");
        if (_gameState.isPaused) _pause.UnPause();
        float framesForLoopinessSuccumbMax = 500;
        float framesForLoopinessSuccumbCurrent = 0;
        while (framesForLoopinessSuccumbCurrent < framesForLoopinessSuccumbMax)
        {
            yield return new WaitForEndOfFrame();
            _cameraShake.CameraShakeContinuous(framesForLoopinessSuccumbCurrent / 100);
            _screenEffects.BloomInstantaneous(_screenEffects.bloomThreshold, framesForLoopinessSuccumbCurrent / 6);
            //_screenEffects.FadeInstantaneous(framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax, gameOverScreenColor);
            _task.FadeTextInstantaneous(gameOverText1, framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax);
            _task.FadeTextInstantaneous(gameOverText2, framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax);
            _task.FadeImageInstantaneous(gameOverImage1, framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax);
            _task.FadeImageInstantaneous(gameOverImage2, framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax);
            infrasoundAudioSource.volume = framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax;
            infrasoundAudioSource.pitch = framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax * 2;
            framesForLoopinessSuccumbCurrent ++;
        }
        _gameState.IsGameOver(true);
    }

    public void GameOverMadness()
    {
        //_cameraShake.CameraShakeContinuous(framesForLoopinessSuccumbCurrent / 100);
        _screenEffects.BloomInstantaneous(_screenEffects.bloomThreshold, 500 / 6);
        //_screenEffects.FadeInstantaneous(framesForLoopinessSuccumbCurrent / framesForLoopinessSuccumbMax, gameOverScreenColor);
        _task.FadeTextInstantaneous(gameOverText1, 1);
        _task.FadeTextInstantaneous(gameOverText2, 1);
        _task.FadeImageInstantaneous(gameOverImage1, 1);
        _task.FadeImageInstantaneous(gameOverImage2, 1);
        infrasoundAudioSource.volume = 1;
        infrasoundAudioSource.pitch = 2;
    }

    public void PlayMadnessRecoverySound()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: PlayMadnessRecoverySound()");
        _dream.audioSource.pitch = 1;
        _dream.audioSource.PlayOneShot(madnessRecoverySound);
    }

    public void EnableMadnessImages()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMadnessScript: EnableMadnessImages()");
        _task.FadeImageInstantaneous(gameOverImage1, 0);
        _task.FadeImageInstantaneous(gameOverImage2, 0);
        gameOverImage1.enabled = true;
        gameOverImage2.enabled = true;
    }
}