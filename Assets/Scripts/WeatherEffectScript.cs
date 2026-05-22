using System.Collections;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class WeatherEffectScript : RyanBehaviour
{
    #region AUDIO
    [Header("AUDIO")]
    public AudioClip rain1AudioClip;
    public AudioClip[] thunderAudioClipArray;
    AudioSource rainAudioSource;
    AudioSource thunderAudioSource;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool isRaining;
    public bool isSnowing;
    public bool isFogging;
    public bool isFloatiesing;
    public bool isLightninging;
    public bool isThundering;
    #endregion

    #region RAIN PARAMETERS
    [Header("RAIN PARAMETERS")]
    [Range(0, 100)] public int rainIntensity;
    float rainIntensityLerped;
    [Range(0, 100)] public int rainDensity;
    float rainDensityLerped;
    #endregion

    #region SNOW PARAMETERS
    [Header("SNOW PARAMETERS")]
    [Range(0, 100)] public int snowIntensity;
    float snowIntensityLerped;
    [Range(0, 100)] public int snowDensity;
    float snowDensityLerped;
    #endregion

    #region FOG PARAMETERS
    [Header("FOG PARAMETERS")]
    [Range(0, 100)] public float ambientFogDensity;
    public Color ambientFogColor;
    public bool ambientFogIsBeingOverridden;
    [Range(0, 100)] public int fogIntensity;
    float fogIntensityLerped;
    [Range(0, 100)] public int fogDensity;
    float fogDensityLerped;
    public Color fogColor;
    #endregion

    #region FLOATIES PARAMETERS
    [Header("FLOATIES PARAMETERS")]
    [Range(0, 100)] public int floatiesIntensity;
    float floatiesIntensityLerped;
    [Range(0, 100)] public int floatiesDensity;
    float floatiesDensityLerped;
    public Color floatiesColor1;
    public Color floatiesColor2;
    #endregion

    #region THUNDER/LIGHTNING PARAMETERS
    [Header("THUNDER/LIGHTNING PARAMETERS")]
    [Range(0, 100)] public int lightningIntensity;
    //public float lightningBrightnessRampSpeed;
    public float timeUntilNextLightning;
    public float lowPassCutoffFrequencyDefault = 1750;
    public float lowPassCutoffFrequencyTarget;
    #endregion

    #region COMPONENTS
    [Header("COMPONENTS")]
    public AudioLowPassFilter thunderLowPassFilter;
    GameObject rainObject;
    GameObject snowObject;
    GameObject fogObject;
    GameObject floatiesObject;
    GameObject thunderAndLightningObject;
    GameObject cloudsObject;
    //public AudioLowPassFilter thunderLowPassFilter;
    Light lightningLight;
    ParticleSystem rainParticleSystem;
    ParticleSystem snowParticleSystem;
    ParticleSystem fogParticleSystem;
    ParticleSystem floatiesParticleSystem;
    #endregion

    bool hasThunderedAlready;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        //
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
        SetDefaultValues();
        GetThunderAudioClips("Sounds/ThunderSounds/");
    }

    void FindStuff()
    {
        rainObject = transform.Find("Rain").gameObject;
        snowObject = transform.Find("Snow").gameObject;
        fogObject = transform.Find("Fog (FollowPlayer)").gameObject;
        floatiesObject = transform.Find("Floaties").gameObject;
        thunderAndLightningObject = transform.Find("ThunderAndLightning").gameObject;
        cloudsObject = transform.Find("Clouds").gameObject;
        rain1AudioClip = Resources.Load("Sounds/rain1AudioClip") as AudioClip;
        rainAudioSource = rainObject.GetComponent<AudioSource>();
        rainParticleSystem = rainObject.GetComponent<ParticleSystem>();
        rainParticleSystem.Stop();
        snowParticleSystem = snowObject.GetComponent<ParticleSystem>();
        snowParticleSystem.Stop();
        fogParticleSystem = fogObject.GetComponent<ParticleSystem>();
        fogParticleSystem.Stop();
        floatiesParticleSystem = floatiesObject.GetComponent<ParticleSystem>();
        floatiesParticleSystem.Stop();
        lightningLight = thunderAndLightningObject.GetComponent<Light>();
        thunderAudioSource = thunderAndLightningObject.GetComponent<AudioSource>();
        thunderLowPassFilter = thunderAndLightningObject.GetComponent<AudioLowPassFilter>();
    }

    AudioClip[] GetThunderAudioClips(string folderName)
    {
        //thunderAudioClipArray = new AudioClip[RyanMethod.CountFiles(folderName)];
        thunderAudioClipArray = Resources.LoadAll<AudioClip>(folderName);
        return thunderAudioClipArray;
    }

    void SetDefaultValues()
    {
        rainIntensityLerped = 0;
        rainDensityLerped = 0;
        snowIntensityLerped = 0;
        snowDensityLerped = 0;
        fogIntensityLerped = 0;
        fogDensityLerped = 0;
        thunderLowPassFilter.cutoffFrequency = 20000;
        lowPassCutoffFrequencyTarget = thunderLowPassFilter.cutoffFrequency;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        Rain(rainDensity, rainIntensity);
        //Snow(snowDensity, snowIntensity);
        Fog(fogDensity, fogIntensity, fogColor);
        Floaties(floatiesDensity, floatiesIntensity, floatiesColor1, floatiesColor2);
        if (!ambientFogIsBeingOverridden) AmbientFog(ambientFogDensity, ambientFogColor);
        // MAKE RAIN SPAWNER FOLLOW PLAYER
        rainObject.transform.position = new Vector3(playerObject.transform.position.x, rainObject.transform.position.y, playerObject.transform.position.z);
        // MAKE SNOW SPAWNER FOLLOW PLAYER
        snowObject.transform.position = new Vector3(playerObject.transform.position.x, snowObject.transform.position.y, playerObject.transform.position.z);
        // MAKE FOG SPAWNER FOLLOW PLAYER
        fogObject.transform.position = new Vector3(playerObject.transform.position.x, playerObject.transform.position.y, playerObject.transform.position.z);
        // MAKE FLOATIES SPAWNER FOLLOW PLAYER
        floatiesObject.transform.position = new Vector3(playerObject.transform.position.x, playerObject.transform.position.y + 5, playerObject.transform.position.z);
        // CHUCK IF THUNDER HAS STOPPED
        isThundering = thunderAudioSource.isPlaying;
        if (!_gameState.isInMainMenu) ThunderAndLightningRandomly();
    }

    public void AmbientFog(float ambientFogDensity, Color ambientFogColor)
    {
        RenderSettings.fog = !(ambientFogDensity == 0);
        RenderSettings.fogColor = ambientFogColor;
        // EXPONENTIAL
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = ambientFogDensity / 200;
        // LINEAR
        //RenderSettings.fogMode = FogMode.Linear;
        //RenderSettings.fogStartDistance = 0.5f;
        //RenderSettings.fogEndDistance = Mathf.Max(RenderSettings.fogStartDistance + 0.5f, (100 - ambientFogDensity));
    }

    public void AmbientFogOverride(bool beingOverriden)
    {
        ambientFogIsBeingOverridden = beingOverriden;
    }

    public void AmbientFogOverride(float ambientFogDensity)
    {
        ambientFogIsBeingOverridden = true;
        if (ambientFogIsBeingOverridden)
        {
            AmbientFog(ambientFogDensity, ambientFogColor);
        }
    }

    public void Rain(int rainDensity, int rainIntensity)
    {
        if (rainDensity == 0 || rainIntensity == 0)
        {
            rainParticleSystem.Stop();
            rainAudioSource.Stop();
            rainDensityLerped = 0;
            rainIntensityLerped = 0;
            return;
        }
        ParticleSystem.MainModule rainMainModule = rainParticleSystem.main;
        // DENSITY
        rainDensityLerped = Mathf.Lerp(rainDensityLerped, rainDensity, 0.005f);
        rainMainModule.maxParticles = Mathf.RoundToInt(rainDensityLerped * 100);
        ParticleSystem.EmissionModule rainEmissionModule = rainParticleSystem.emission;
        rainEmissionModule.rateOverTime = Mathf.RoundToInt(rainDensityLerped * 100);
        // INTENSITY
        rainIntensityLerped = Mathf.Lerp(rainIntensityLerped, rainIntensity, 0.005f);
        ParticleSystem.MinMaxCurve rainStartSpeedCurve = new ParticleSystem.MinMaxCurve(rainMainModule.startSpeed.constantMin, Mathf.Max(rainMainModule.startSpeed.constantMin * 1.5f, rainIntensityLerped));
        rainMainModule.startSpeed = rainStartSpeedCurve;
        //new
        //rainMainModule.simulationSpeed = 1 + rainIntensityLerped / 100;
        // TRAIL
        ParticleSystem.TrailModule rainTrail = rainParticleSystem.trails;
        rainTrail.lifetimeMultiplier = rainIntensityLerped / 1000;
        // PLAY ANIMATION
        rainParticleSystem.Play();
        // SOUND
        if (!rainAudioSource.isPlaying) rainAudioSource.PlayOneShot(rain1AudioClip);
        rainAudioSource.volume = rainIntensityLerped / 100;
        rainAudioSource.loop = true;
        // UPDATE STATE
        isRaining = true;
    }

    public void Snow(int snowDensity, int snowIntensity)
    {
        if (snowDensity == 0 || snowIntensity == 0)
        {
            snowParticleSystem.Stop();
            snowDensityLerped = 0;
            snowIntensityLerped = 0;
            return;
        }
        ParticleSystem.MainModule snowMainModule = snowParticleSystem.main;
        // DENSITY
        snowDensityLerped = Mathf.Lerp(snowDensityLerped, snowDensity * 500, 0.005f);
        snowMainModule.maxParticles = Mathf.RoundToInt(snowDensityLerped * 500);
        ParticleSystem.EmissionModule snowEmissionModule = snowParticleSystem.emission;
        snowEmissionModule.rateOverTime = Mathf.RoundToInt(snowDensityLerped * 500);
        // INTENSITY
        snowIntensityLerped = Mathf.Lerp(snowIntensityLerped, snowIntensity, 0.005f);
        ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = snowParticleSystem.velocityOverLifetime;
        float snowVelocityIntensity = Mathf.Max(0.5f, snowIntensityLerped / 10);
        velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-snowVelocityIntensity, snowVelocityIntensity);
        velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-snowVelocityIntensity, 0);
        velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(-snowVelocityIntensity, snowVelocityIntensity);
        velocityOverLifetime.orbitalY = new ParticleSystem.MinMaxCurve(-snowIntensityLerped / 1000, snowIntensityLerped / 1000);
        snowMainModule.startSize = new ParticleSystem.MinMaxCurve(0.1f, Mathf.Max(0.05f, snowIntensityLerped / 250));
        // PLAY ANIMATION
        snowParticleSystem.Play();
        // UPDATE STATE
        isSnowing = true;
    }

    public void Fog(int fogDensity, int fogIntensity, Color fogColor)
    {
        if (fogDensity == 0 || fogIntensity == 0)
        {
            fogParticleSystem.Stop();
            fogDensityLerped = 0;
            fogIntensityLerped = 0;
            return;
        }
        ParticleSystem.MainModule fogMainModule = fogParticleSystem.main;
        // DENSITY
        fogDensityLerped = Mathf.Lerp(fogDensityLerped, fogDensity, 0.005f);
        fogMainModule.maxParticles = Mathf.RoundToInt(fogDensityLerped * 2);
        ParticleSystem.EmissionModule fogEmissionModule = fogParticleSystem.emission;
        fogEmissionModule.rateOverTime = Mathf.RoundToInt(fogDensityLerped);
        // INTENSITY
        fogIntensityLerped = Mathf.Lerp(fogIntensityLerped, fogIntensity, 0.005f);
        fogMainModule.startColor = new Color(fogColor.r, fogColor.g, fogColor.b, fogIntensityLerped / 100);
        // PLAY ANIMATION
        fogParticleSystem.Play();
        // UPDATE STATE
        isFogging = true;
    }

    public void Floaties(int floatiesDensity, int floatiesIntensity, Color floatiesColor1, Color floatiesColor2)
    {
        if (floatiesDensity == 0 || floatiesIntensity == 0)
        {
            floatiesParticleSystem.Stop();
            floatiesDensityLerped = 0;
            floatiesIntensityLerped = 0;
            return;
        }
        ParticleSystem.MainModule floatiesMainModule = floatiesParticleSystem.main;
        floatiesMainModule.gravityModifier = 0;
        // DENSITY
        floatiesDensityLerped = Mathf.Lerp(floatiesDensityLerped, floatiesDensity, 0.005f);
        floatiesMainModule.maxParticles = Mathf.RoundToInt(floatiesDensityLerped * 200);
        ParticleSystem.EmissionModule floatiesEmissionModule = floatiesParticleSystem.emission;
        floatiesEmissionModule.rateOverTime = Mathf.RoundToInt(floatiesDensityLerped * 100);
        // INTENSITY
        floatiesIntensityLerped = Mathf.Lerp(floatiesIntensityLerped, floatiesIntensity, 0.005f);
        //floatiesMainModule.startColor = new Color(floatiesColor.r, floatiesColor.g, floatiesColor.b, floatiesIntensityLerped / 100);
        floatiesMainModule.startColor = new ParticleSystem.MinMaxGradient(floatiesColor1, floatiesColor2);
        // PLAY ANIMATION
        floatiesParticleSystem.Play();
        // UPDATE STATE
        isFloatiesing = true;
    }

    public void ThunderAndLightning()
    {
        Lightning();
        Thunder();
    }

    public void Lightning()
    {
        isLightninging = true;
        int lightningBlinksTotal = Random.Range(3, 5);
        StartCoroutine(LightningBlinks(lightningBlinksTotal, lightningIntensity));
    }

    IEnumerator LightningBlinks(int lightningBlinksTotal, float lightningIntensity)
    {
        yield return null;
        lightningLight.intensity = 0;
        lightningLight.enabled = true;
        int lightningBlinksSoFar = 0;
        while (lightningBlinksSoFar < lightningBlinksTotal)
        {
            lightningLight.intensity = lightningIntensity;
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.05f);
            lightningLight.intensity = 0;
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.0125f);
            lightningBlinksSoFar++;
        }
        isLightninging = false;
    }

    public void Thunder()
    {
        int thunderAudioClipIndex = Random.Range(1, thunderAudioClipArray.Length);
        if (!hasThunderedAlready)
        {
            thunderAudioClipIndex = 3;
            hasThunderedAlready = true;
        }
        thunderAudioSource.PlayOneShot(thunderAudioClipArray[thunderAudioClipIndex]);
        //Debug.Log($"THUNDER: {thunderAudioClipArray[thunderAudioClipIndex]}");
    }

    public void ThunderAndLightningRandomly()
    {
        timeUntilNextLightning -= Time.deltaTime;
        if (timeUntilNextLightning <= 0)
        {
            timeUntilNextLightning = Random.Range(10, 25);
            ThunderAndLightning();
        }
        if (Mathf.Abs(thunderLowPassFilter.cutoffFrequency - lowPassCutoffFrequencyTarget) > 1) ApplyThunderLowPassFilter();
    }

    public void ApplyThunderLowPassFilter(bool value)
    {
        thunderLowPassFilter.enabled = value;
    }

    public void ApplyThunderLowPassFilter(bool value, float lowPassCutoffFrequency)
    {
        thunderLowPassFilter.enabled = value;
        lowPassCutoffFrequencyTarget = lowPassCutoffFrequency;
    }

    public void ApplyThunderLowPassFilter()
    {
        thunderLowPassFilter.cutoffFrequency = Mathf.Lerp(thunderLowPassFilter.cutoffFrequency, lowPassCutoffFrequencyTarget, 0.005f);
        if (Mathf.Abs(thunderLowPassFilter.cutoffFrequency - lowPassCutoffFrequencyTarget) <= 1) thunderLowPassFilter.cutoffFrequency = lowPassCutoffFrequencyTarget;
    }

    public void ShowClouds(bool value)
    {
        cloudsObject.SetActive(value);
    }
}