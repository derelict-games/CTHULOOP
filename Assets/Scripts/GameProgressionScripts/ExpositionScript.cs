using System.Collections;
using TMPro;
using UnityEngine;

public class ExpositionScript : RyanBehaviour
{
    public bool skipExposition;
    //GameObject fadeCanvasObject;
    GameObject[] expositionTexts;
    GameObject expositionText1;
    GameObject expositionText2;
    GameObject expositionText3;
    GameObject skipExpositionText;
    public int skipInputCount;
    //bool expositionSkipped;
    AudioSource ambienceAudioSource;
    bool allExpositionShown;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        //fadeCanvasObject = GameObject.FindGameObjectWithTag("FadeCanvasTag");
        expositionText1 = transform.Find("ExpositionText1").gameObject;
        expositionText2 = transform.Find("ExpositionText2").gameObject;
        expositionText3 = transform.Find("ExpositionText3").gameObject;
        skipExpositionText = transform.Find("SkipExpositionText").gameObject;
        expositionTexts = new GameObject[] { expositionText1, expositionText2, expositionText3 };
        //ambienceAudioSource = GameObject.Find("AmbiencePlayer").GetComponent<AudioSource>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        allExpositionShown = false;
        skipInputCount = 0;
        if (skipExposition)
        {
            gameObject.SetActive(false);
            return;
        }
        // MAKE AMBIENCE START MUTED
        //GameObject.Find("AmbiencePlayer").GetComponent<AudioSource>().volume = 0;
        // MAKE EXPOSITION TEXT BEGIN FADED OUT
        foreach (GameObject expositionText in expositionTexts) StartCoroutine(new PanelFadeScriptableObject().Fade(expositionText, 0, 1));
        StartCoroutine(new PanelFadeScriptableObject().Fade(skipExpositionText, 0, 1));
        // MAKE SCREEN BEGIN FADED OUT
        //StartCoroutine(_screenEffects.Fade(1, 1, Color.black));
        // START OPENING EXPOSITION COROUTINE
        //StartCoroutine(OpeningExposition()); // this is now called with GameController
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        skipExpositionText.GetComponent<TextMeshProUGUI>().text = (_input.gamepadUsed) ? "(Press \"START\" to skip)" : "(Press \"ESC\" to skip)";
        if (_gameState.isGameIntro && _input.PauseInputPressed())
        {
            StartCoroutine(new PanelFadeScriptableObject().Fade(skipExpositionText, 0.75f, 0.025f));
            skipInputCount++;
        }
        //if ((skipInputCount > 1 && !expositionSkipped && _gameState.isGameIntro)) SkipExposition(0.01f);
        if (_gameState.isGameIntro && allExpositionShown && (_input.FaceButtonSouthInputPressed() || _input.PauseInputPressed())) SkipExposition(0.0025f);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public IEnumerator OpeningExposition()
    {
        // UPDATE STATE
        _gameState.isGameIntro = true;
        // RAMP UP AMBIENCE AUDIO
        //StartCoroutine(RampUpAmbienceVolume());
        // LINGER FOR AWHILE
        yield return new WaitForSeconds(8);
        // FADE IN TEXT
        for (int i = 0; i < expositionTexts.Length; i++)
        {
            StartCoroutine(new PanelFadeScriptableObject().Fade(expositionTexts[i], 1, 0.0025f));
            expositionTexts[i].GetComponent<TextMeshProUGUI>().enabled = true;
            yield return new WaitForSeconds(9);
        }
        allExpositionShown = true;
        yield return new WaitForSeconds(1);
        // FADE OUT TEXT
        foreach (GameObject expositionText in expositionTexts) StartCoroutine(new PanelFadeScriptableObject().Fade(expositionText, 0, 0.0025f));
        while (expositionTexts[0].GetComponent<TextMeshProUGUI>().color.a > 0.01f) yield return null;
        //yield return new WaitForSeconds(7.5f);
        yield return new WaitForSeconds(0.5f);
        // FADE IN SCREEN
        StartCoroutine(FadeInScreen(0.0025f));
    }

    public IEnumerator FadeInScreen(float fadeSpeed)
    {
        _gameState.isGameIntro = false;
        _gameState.isInMainMenu = false;/////
        // FADE OUT TEXT
        foreach (GameObject expositionText in expositionTexts) StartCoroutine(new PanelFadeScriptableObject().Fade(expositionText, 0, fadeSpeed * 3f));
        StartCoroutine(new PanelFadeScriptableObject().Fade(skipExpositionText, 0, fadeSpeed * 3f));
        //if (expositionSkipped) StartCoroutine(_screenEffects.Fade(0, fadeSpeed, Color.black));
        //if (!expositionSkipped) StartCoroutine(_screenEffects.Fade(0, fadeSpeed, Color.black));
        //while (_screenEffects.fadePanelAlphaCurrent > 0.1f) yield return null;
        yield return null;
        // UPDATE STATE
        skipInputCount = 0;
        //expositionSkipped = false;
        //GetComponent<Canvas>().enabled = false;
    }

    public IEnumerator RampUpAmbienceVolume()
    {
        float ambienceVolume = 0;
        while (ambienceVolume < 0.95f)
        {
            ambienceVolume = Mathf.Lerp(ambienceVolume, 1, 0.01f);
            ambienceAudioSource.volume = ambienceVolume;
            yield return new WaitForEndOfFrame();
        }
        ambienceVolume = 1;
        ambienceAudioSource.volume = ambienceVolume;
    }

    public void SkipExposition(float fadeSpeed)
    {
        //expositionSkipped = true;
        StopAllCoroutines();
        //fadeCanvasObject.GetComponent<ScreenEffectsScript>().StopAllCoroutines();
        StartCoroutine(FadeInScreen(fadeSpeed));
    }
}