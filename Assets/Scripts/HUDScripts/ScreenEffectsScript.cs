using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
//using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class ScreenEffectsScript : RyanBehaviour
{
    #region STATES
    [Header("STATES")]
    public bool isFading;
    public bool isBlurred;
    public bool isBlurring;
    public bool isBleeding;
    public bool isLetterboxing;
    public bool isUnletterboxing;
    public bool isLetterboxed;
    public bool isUnletterboxed;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject screenEffectsPanel;
    GameObject letterboxPanel;
    GameObject letterboxBarTop;
    GameObject letterboxBarBottom;
    GameObject madnessMaskOuter;
    GameObject madnessMaskInner;
    #endregion

    #region COMPONENTS
    [Header("COMPONENTS")]
    PostProcessVolume postProcessVolume;
    Image screenFadeImage;
    DepthOfField depthOfFieldComponent;
    Bloom bloomComponent;
    Vignette vignetteComponent;
    Grain filmGrainComponent;
    LensDistortion lensDistortionComponent;
    AmbientOcclusion ambientOcclusionComponent;
    #endregion

    #region FADE PARAMETERS
    [Header("FADE PARAMETERS")]
    public Color screenFadeColorDefault;
    [HideInInspector] public float fadePanelAlphaCurrent;
    #endregion

    #region LETTERBOX PARAMETERS
    [Header("LETTERBOX PARAMETERS")] // LETTERBOX ASPECT RATIO IS 2.35:1 //
    [Range(0, 10)] public float letterboxingSpeed;
    [Range(0, 10)] public float unletterboxingSpeed;
    float letterboxBarPositionCurrent;
    float letterboxBarPositionTarget;
    float letterboxBarThickness = 248.8311f;
    public enum LetterboxTargetCurrent { Unletterboxed, Letterboxed };
    public LetterboxTargetCurrent letterboxTargetCurrent;
    #endregion

    #region BLUR PARAMETERS
    [Header("BLUR PARAMETERS")]
    float depthOfFieldMin;
    float depthOfFieldMax;
    #endregion

    #region MADNESS PARAMETERS
    [Header("MADNESS PARAMETERS")]
    public Color madnessColor;
    public bool useMadnessGraphic;
    public bool useMadnessVignette;
    [Range(0, 10)] public float madnessScreenCoverageMax;
    float madnessCoverageCurrent;
    float madnessScreenCoverageTarget;
    [Range(0, 1)] public float madnessLerpSpeed;
    [Range(0, 1)] public float madnessAlphaMax;
    [Range(0, 1)] public float madnessVignetteIntensityMax;
    [Range(0, 1)] public float madnessVignetteSmoothness;
    #endregion

    #region BLOOM PARAMETERS
    [Header("BLOOM PARAMETERS")]
    public bool useBloom;
    [Range(0, 10)] public float bloomIntensity;
    [Range(0, 5)] public float bloomThreshold;
    #endregion

    #region VIGNETTE PARAMETERS
    [Header("VIGNETTE PARAMETERS")]
    public bool useVignette;
    public Color vignetteColor;
    Color vignetteColorCurrent;
    [Range(0, 1)] public float vignetteIntensity;
    [Range(0, 1)] public float vignetteSmoothness;
    #endregion

    #region FILM GRAIN PARAMETERS
    [Header("FILM GRAIN PARAMETERS")]
    public bool useFilmGrain;
    [Range(0, 1)] public float filmGrainIntensity;
    [Range(0.3f, 3)] public float filmGrainSize;
    #endregion

    #region LENS DISTORTION PARAMETERS
    [Header("LENS DISTORTION PARAMETERS")]
    public bool useLensDistortion;
    public float lensDistortionIntensityDefault = 3840 / 75; //53.7562f before
    [Range(0, 100)] public float lensDistortionIntensityCurrent;
    public float lensDistortionXDefault = 1;
    [Range(0, 1)]  public float lensDistortionXCurrent;
    public float lensDistortionYDefault = 0;
    [Range(0, 1)] public float lensDistortionYCurrent;
    public float lensDistortionLerpSpeedDefault = 0.05f;
    [Range(0, 1)] public float lensDistortionLerpSpeedCurrent;
    #endregion

    #region AMBIENT OCCLUSION PARAMETERS
    [Header("AMBIENT OCCLUSION PARAMETERS")]
    public bool useAmbientOcclusion;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        FindStuff();
        screenFadeImage.color = screenFadeColorDefault;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        SetInitialValues();
    }

    void FindStuff()
    {
        // GENERAL STUFF
        screenEffectsPanel = transform.Find("ScreenEffectsPanel").gameObject;
        postProcessVolume = screenEffectsPanel.GetComponent<PostProcessVolume>();
        // SCREEN FADE STUFF
        screenFadeImage = screenEffectsPanel.GetComponent<Image>();
        // LETTERBOX STUFF
        letterboxPanel = transform.Find("Letterbox").gameObject;
        letterboxBarTop = letterboxPanel.transform.Find("LetterboxBarTop").gameObject;
        letterboxBarBottom = letterboxPanel.transform.Find("LetterboxBarBottom").gameObject;
        // SCREEN BLUR STUFF
        postProcessVolume.profile.TryGetSettings<DepthOfField>(out depthOfFieldComponent);
        // MADNESS STUFF
        madnessMaskOuter = transform.Find("MadnessMaskOuter").gameObject;
        madnessMaskInner = madnessMaskOuter.transform.Find("MadnessMaskInner").gameObject;
        // BLOOM STUFF
        postProcessVolume.profile.TryGetSettings<Bloom>(out bloomComponent);
        // VIGNETTE STUFF
        postProcessVolume.profile.TryGetSettings<Vignette>(out vignetteComponent);
        // FILM GRAIN STUFF
        postProcessVolume.profile.TryGetSettings<Grain>(out filmGrainComponent);
        // LENS DISTORTION STUFF
        postProcessVolume.profile.TryGetSettings<LensDistortion>(out lensDistortionComponent);
        // AMBIENT OCCLUSION STUFF
        postProcessVolume.profile.TryGetSettings<AmbientOcclusion>(out ambientOcclusionComponent);
    }

    void SetInitialValues()
    { 
        // LETTERBOX
        //if (letterboxingSpeed == 0) letterboxingSpeed = 0.005f;
        //if (unletterboxingSpeed == 0) unletterboxingSpeed = 0.005f;
        // BLUR
        depthOfFieldMin = 0;
        depthOfFieldMax = 300;
        // MADNESS
        if (madnessScreenCoverageMax == 0) madnessScreenCoverageMax = 1f;
        if (madnessAlphaMax == 0) madnessAlphaMax = 0.1f;
        madnessLerpSpeed = Mathf.Pow(madnessLerpSpeed, 1) * Application.targetFrameRate;
        // BLOOM
        if (useBloom && !_dev.disableScreenEffects) bloomComponent.enabled.Override(enabled);
        if (bloomThreshold == 0) bloomThreshold = bloomComponent.threshold.value;
        if (bloomIntensity == 0) bloomIntensity = bloomComponent.intensity.value;
        // VIGNETTE
        if (useVignette && !_dev.disableScreenEffects) vignetteComponent.enabled.Override(enabled);
        if (vignetteIntensity == 0) vignetteIntensity = 2f / 3;
        vignetteComponent.color.overrideState = true;
        vignetteComponent.intensity.overrideState = true;
        vignetteComponent.smoothness.overrideState = true;
        // FILM GRAIN
        if (useFilmGrain && !_dev.disableScreenEffects) filmGrainComponent.enabled.Override(enabled);
        filmGrainComponent.intensity.overrideState = true;
        filmGrainComponent.size.overrideState = true;
        // LENS DISTORTION
        if (useLensDistortion && !_dev.disableScreenEffects) lensDistortionComponent.enabled.Override(enabled);
        lensDistortionIntensityCurrent = lensDistortionIntensityDefault;
        lensDistortionXCurrent = lensDistortionXDefault;
        lensDistortionYCurrent = lensDistortionYDefault;
        lensDistortionLerpSpeedCurrent = lensDistortionLerpSpeedDefault;
        // AMBIENT OCCLUSION
        if (useAmbientOcclusion && !_dev.disableScreenEffects) ambientOcclusionComponent.enabled.Override(enabled);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //
        // TRACK FADE IMAGE COLOR
        fadePanelAlphaCurrent = screenFadeImage.color.a;
        //
        // CHECK LETTERBOX POSITION
        CheckLetterboxState();
        AdjustLetterbox();
        //
        // TEST MADNESS CALL
        if (Input.GetKey(KeyCode.B) || _input.FaceButtonWestInputHeld()) MadnessVignette(madnessScreenCoverageMax, madnessLerpSpeed);
        else MadnessVignette(0, madnessLerpSpeed);
        //
        // BLOOM
        Bloom(bloomThreshold, bloomIntensity);
        //
        // VIGNETTE
        if(!(useMadnessVignette && madnessScreenCoverageTarget > 0) && !_madness.goingLoopy) Vignette(vignetteIntensity, vignetteSmoothness, vignetteColor);
        //
        // FILM GRAIN
        filmGrainSize = (_preferences.currentResolutionRenderTexture == _preferences.highResolutionRenderTexture) ? 3 : 0.3f;
        FilmGrain(filmGrainIntensity, filmGrainSize);
        //
        // LENS DISTORTION
        if (!_madness.goingLoopy) LensDistortion(lensDistortionXCurrent, lensDistortionYCurrent, lensDistortionIntensityCurrent);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void FadeExecution(float alpha, Color fadeColor)
    {
        // SET TO VALUE
        screenFadeImage.color = new Color(fadeColor.r, fadeColor.b, fadeColor.g, alpha);
    }

    IEnumerator FadeCoroutine(float alphaTarget, int framesForFade, Color fadeColor)
    {
        // UPDATE STATE
        isFading = true;
        // FIND ALPHA INCREMENT
        float alphaIncrement = Mathf.Abs(alphaTarget - screenFadeImage.color.a) / framesForFade;
        int framesElapsed = 0;
        // MOVE TOWARD VALUE
        while (framesElapsed < framesForFade)
        {
            FadeExecution(Mathf.MoveTowards(screenFadeImage.color.a, alphaTarget, alphaIncrement), fadeColor);
            yield return new WaitForEndOfFrame();
            framesElapsed++;
        }
        // SET TO VALUE
        screenFadeImage.color = new Color(fadeColor.r, fadeColor.b, fadeColor.g, alphaTarget);
        // UPDATE STATE
        isFading = false;
    }

    public void FadeIn(float alpha, int framesForFade)
    {
        StartCoroutine(FadeCoroutine(alpha, framesForFade, screenFadeImage.color));
    }

    public void FadeInstantaneous(float alpha)
    {
        screenFadeImage.color = new Color(screenFadeColorDefault.r, screenFadeColorDefault.b, screenFadeColorDefault.g, alpha);
    }

    public void FadeInstantaneous(float alpha, Color fadeColor)
    {
        screenFadeImage.color = new Color(fadeColor.r, fadeColor.b, fadeColor.g, alpha);
    }

    public void FadeIn(int framesForFade)
    {
        StartCoroutine(FadeCoroutine(0, framesForFade, screenFadeColorDefault));
    }

    public void FadeOut(int framesForFade)
    {
        StartCoroutine(FadeCoroutine(1, framesForFade, screenFadeColorDefault));
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void CheckLetterboxState()
    {
        letterboxBarPositionCurrent = letterboxPanel.transform.localPosition.y;
        isLetterboxed = (letterboxBarPositionCurrent == letterboxBarThickness);
        isUnletterboxed = (letterboxBarPositionCurrent == 0);
        isLetterboxing = (!isLetterboxed && letterboxTargetCurrent is LetterboxTargetCurrent.Letterboxed);
        isUnletterboxing = (!isUnletterboxed && letterboxTargetCurrent is LetterboxTargetCurrent.Unletterboxed);
    }

    void AdjustLetterbox()
    {
        float barMovementSpeed = 0;
        switch (letterboxTargetCurrent)
        {
            case (LetterboxTargetCurrent.Letterboxed):
                {
                    letterboxBarPositionTarget = letterboxBarThickness;
                    barMovementSpeed = letterboxingSpeed;
                    break;
                }
            case (LetterboxTargetCurrent.Unletterboxed):
                {
                    letterboxBarPositionTarget = 0;
                    barMovementSpeed = unletterboxingSpeed;
                    break;
                }
            default: break;
        }
        // SCALE
        letterboxBarTop.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, Mathf.MoveTowards(letterboxBarTop.GetComponent<RectTransform>().anchoredPosition.y, -letterboxBarPositionTarget, barMovementSpeed), 0);
        letterboxBarBottom.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, Mathf.MoveTowards(letterboxBarBottom.GetComponent<RectTransform>().anchoredPosition.y, letterboxBarPositionTarget, barMovementSpeed), 0);
    }

    public void LetterboxToggle(bool letterboxOn)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ScreenEffectsScript: LetterboxToggle({letterboxOn})");
        // TOGGLE LETTERBOX STATUS
        if (letterboxOn) letterboxTargetCurrent = LetterboxTargetCurrent.Letterboxed;
        if (!letterboxOn) letterboxTargetCurrent = LetterboxTargetCurrent.Unletterboxed;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void Blur(bool blurEnabled)
    {
        StopAllCoroutines();
        // START BLUR/UNBLUR COROUTINE
        StartCoroutine(BlurCoroutine(blurEnabled));
    }
    
    private IEnumerator BlurCoroutine(bool blurEnabled)
    {
        // UPDATE STATE
        isBlurring = true;
        // SET BLUR SPEED
        float blurLErpSpeed = (blurEnabled) ? 0.05f : 0.25f;
        // DETERMINE DEPTH OF FIELD TARGET
        float depthOfFieldTarget = (blurEnabled) ? depthOfFieldMax : depthOfFieldMin;
        // TURN ON DEPTH OF FIELD EFFECT
        depthOfFieldComponent.enabled.Override(enabled);
        while (Mathf.Abs(depthOfFieldComponent.focalLength.value - depthOfFieldTarget) > 1)
        {
            // MOVE TOWARD TARGET VALUE
            depthOfFieldComponent.focalLength.value = Mathf.Lerp(depthOfFieldComponent.focalLength.value, depthOfFieldTarget, blurLErpSpeed);
            yield return new WaitForEndOfFrame();
        }
        // SET TO TARGET VALUE
        depthOfFieldComponent.focalLength.value = depthOfFieldTarget;
        // IF THIS COROUTINE HAS JUST UNBLURRED THE SCREEN, TURN THE DEPTH OF FIELD EFFECT OFF
        if (!blurEnabled) depthOfFieldComponent.enabled.Override(!enabled);
        // UPDATE STATE
        isBlurred = blurEnabled;
        isBlurring = false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void MadnessVignette(float madnessScreenCoverage, float lerpSpeed)
    {
        madnessMaskInner.GetComponent<CutoutMaskScript>().color = madnessColor;
        madnessScreenCoverageTarget = madnessScreenCoverage;
        // LERP TO THE TARGET
        madnessCoverageCurrent = Mathf.MoveTowards(madnessCoverageCurrent, madnessScreenCoverageTarget, lerpSpeed * Time.deltaTime);
        // USE MADNESS GRAPHIC
        if (useMadnessGraphic)
        {
            // SCALE THE OUTER MASK
            if (madnessCoverageCurrent != 0) madnessMaskOuter.GetComponent<RectTransform>().localScale = Vector3.one / madnessCoverageCurrent;
            // SCALE THE INNER MASK
            madnessMaskInner.GetComponent<RectTransform>().localScale = Vector3.one * madnessCoverageCurrent;
            // ADJUST THE TRANSPARENCY
            Color color = madnessMaskInner.GetComponent<CutoutMaskScript>().color;
            madnessMaskInner.GetComponent<CutoutMaskScript>().color = new Color(color.r, color.g, color.b, madnessCoverageCurrent / madnessScreenCoverageMax * madnessAlphaMax);
        }
        // USE VIGNETTE
        if (useMadnessVignette && madnessScreenCoverageTarget > 0)
        {
            if (madnessVignetteIntensityMax * Mathf.Sqrt(_madness.percentMadness) > vignetteIntensity) Vignette(madnessVignetteIntensityMax * Mathf.Sqrt(_madness.percentMadness), madnessVignetteSmoothness, madnessColor);
            else
            {
                Color colorTemp = Color.Lerp(vignetteColor, madnessColor, madnessVignetteIntensityMax * Mathf.Sqrt(_madness.percentMadness) / vignetteIntensity);
                Vignette(vignetteIntensity, madnessVignetteSmoothness, colorTemp);
            }
        }
        // UPDATE STATE
        isBleeding = (madnessCoverageCurrent > 0);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Bloom(float threshold, float intensity)
    {
        bloomComponent.threshold.value = Mathf.Lerp(bloomComponent.threshold.value, threshold, 0.125f);
        bloomComponent.intensity.value = Mathf.Lerp(bloomComponent.intensity.value, intensity, 0.125f);
    }

    public void BloomInstantaneous(float threshold, float intensity)
    {
        bloomComponent.threshold.value = threshold;
        bloomComponent.intensity.value = intensity;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Vignette(float intensity, float smoothness)
    {
        ApplyVignette(intensity, smoothness, vignetteColor);
        vignetteColorCurrent = vignetteColor;
    }

    void Vignette(float intensity, float smoothness, Color color)
    {
        ApplyVignette(intensity, smoothness, color);
        vignetteColorCurrent = color;
    }

    void ApplyVignette(float intensity, float smoothness, Color color)
    {
        float lerpSpeed = 0.25f;
        // APPLY VIGNETTE
        vignetteComponent.color.value = Color.Lerp(vignetteComponent.color.value, color, lerpSpeed);
        vignetteComponent.intensity.value = Mathf.Lerp(vignetteComponent.intensity.value, intensity, lerpSpeed);
        vignetteComponent.smoothness.value = Mathf.Lerp(vignetteComponent.smoothness.value, smoothness, lerpSpeed);
        //// UPDATE PARAMETERS
        //vignetteColor = color;
        //vignetteIntensity = intensity;
        //vignetteSmoothness = smoothness;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FilmGrain(float filmGrainIntensity, float filmGrainSize)
    {
        filmGrainComponent.intensity.value = filmGrainIntensity;
        filmGrainComponent.size.value = filmGrainSize;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void LensDistortion(float lensDistortionX, float lensDistortionY, float lensDistortionIntensity)
    {
        lensDistortionComponent.intensityX.value = Mathf.Lerp(lensDistortionComponent.intensityX.value, lensDistortionX, lensDistortionLerpSpeedCurrent);
        lensDistortionComponent.intensityY.value = Mathf.Lerp(lensDistortionComponent.intensityY.value, lensDistortionY, lensDistortionLerpSpeedCurrent);
        lensDistortionComponent.intensity.value = Mathf.Lerp(lensDistortionComponent.intensity.value, lensDistortionIntensity, lensDistortionLerpSpeedCurrent);
    }

    public void ResetLensDistortion()
    {
        lensDistortionIntensityCurrent = lensDistortionIntensityDefault;
        lensDistortionYCurrent = lensDistortionYDefault;
        lensDistortionLerpSpeedCurrent = lensDistortionLerpSpeedDefault;
    }
}