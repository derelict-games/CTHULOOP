using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseScript : RyanBehaviour
{
    #region REFERENCE OBJECTS
    [Header("REFERENCE OBJECTS")]
    //public GameObject targetButtonPanelObject;
    //public GameObject pauseMenuButtonPanel;
    //public GameObject pauseMenuCanvas;
    GameObject pauseTextObject;
    GameObject playButton;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    public AudioSource pauseAudioSource;
    public AudioClip playGameAudioClip;
    AudioHighPassFilter musicAudioHighPassFilter;
    AudioHighPassFilter ambienceAudioHighPassFilter;
    public AudioClip pauseAudioClip;
    public AudioClip unPauseAudioClip;
    public AudioClip mainMenuAudioClip;
    #endregion

    #region VARIABLES
    [Header("VARIABLES")]
    public int framesSincePaused;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        pauseAudioSource = GetComponent<AudioSource>();
        musicAudioHighPassFilter = RyanMethod.GetComponentFromGameObject<AudioHighPassFilter>(RyanMethod.FindGameObjectWithString("MusicPlayer"));
        ambienceAudioHighPassFilter = RyanMethod.GetComponentFromGameObject<AudioHighPassFilter>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        pauseTextObject = RyanMethod.FindGameObjectWithString(_menu.mainMenuPanelObject.transform, "PauseText");
        playButton = RyanMethod.FindGameObjectWithString(_menu.mainMenuButtonPanelObject.transform, "PlayButton");
        pauseTextObject.SetActive(false);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CheckForPauseInput();
        framesSincePaused++;
    }

    void CheckForPauseInput()
    {
        if (_gameState.CanPause() && _input.PauseInputPressed())
        {
            if (!_gameState.isPaused) Pause();
            else UnPause();
        }
    }

    public void Pause()
    {
        // TRACK TIME SINCE PAUSED
        framesSincePaused = 0;
        //Debug.LogError("PAUSE METHOD ENTERED");
        // FREEZE TIME
        //Time.timeScale = 0;
        // PLAY PAUSE SOUND
        PlayPauseSound(pauseAudioClip, 0.5f, 1f);
        // BLUR SCREEN
        _screenEffects.Blur(true);
        // ADD HIGH PASS FILTER TO AUDIO LISTENER
        musicAudioHighPassFilter.enabled = true;
        ambienceAudioHighPassFilter.enabled = true;
        // SHOW PAUSE SCREEN
        _menu.menuContainerPanelObject.SetActive(true);
        pauseTextObject.SetActive(true);
        playButton.transform.Find("ButtonText").GetComponent<TextMeshProUGUI>().text = "Resume";//string
        // AUTO-SELECT FIRST BUTTON IN BUTTON PANEL LIST
        EventSystem.current.SetSelectedGameObject(_menu.targetButtonPanelObject.transform.GetChild(0).gameObject);
        // UNLOCK CURSOR
        _gameState.CursorConfined();
        // CHANGE PAUSE VARIABLE
        _gameState.IsPaused(true);
        // MAKE EACH FRESH PAUSE START ON MAIN PAUSE SCREEN
        if ((bool)_menu.currentPanelObject && (bool)_menu.mainMenuPanelObject) if (_menu.currentPanelObject != _menu.mainMenuPanelObject) _menu.MenuChange(_menu.mainMenuPanelObject);
    }

    public void UnPause()
    {
        // TRACK TIME SINCE PAUSED
        framesSincePaused = 0;
        //Debug.LogError("UNPAUSE METHOD ENTERED");
        if ((bool)_menu.lastHighlightedButton) _menu.lastHighlightedButton.transform.localScale = Vector3.one;
        // UNFREEZE TIME
        //Time.timeScale = 1;
        // PLAY UNPAUSE SOUND
        PlayPauseSound(unPauseAudioClip, 1, 1);
        // UNBLUR SCREEN
        _screenEffects.Blur(false);
        // HIDE PAUSE SCREEN
        pauseTextObject.SetActive(false);
        _menu.menuContainerPanelObject.SetActive(false);
        // CHANGE PAUSE VARIABLE
        _gameState.IsPaused(false);
        // REMOVE HIGH PASS FILTER FROM AUDIO LISTENER
        musicAudioHighPassFilter.enabled = false;
        ambienceAudioHighPassFilter.enabled = false;
    }

    public void PlayPauseSound(AudioClip audioClip, float volume, float pitch)
    {
        pauseAudioSource.pitch = pitch;
        pauseAudioSource.PlayOneShot(audioClip, volume);
    }

    public void QuitToMenu()
    {
        //_menu.ExitMenu();
    }

    //public void QuitToMenu()
    //{
    //    // REMOVE HIGH PASS FILTER FROM AUDIO LISTENER
    //    musicAudioHighPassFilter.enabled = false;
    //    ambienceAudioHighPassFilter.enabled = false;
    //    StartCoroutine(SwitchToMainMenuScreen());
    //}

    //public IEnumerator SwitchToMainMenuScreen()
    //{
    //    _menu.canButtons = false;
    //    _gameControllerLevel.StopAllCoroutines();
    //    _menu.BigBoomSound();
    //    GameObject fadeCanvas = GameObject.FindGameObjectWithTag("FadeCanvasTag");
    //    // SWITCH TIME SCALE BACK TO NORMAL SO FADING CAN HAPPEN
    //    Time.timeScale = 1;
    //    // ACTIVATE FADE SCRIPT
    //    StartCoroutine(fadeCanvas.GetComponent<ScreenEffectsScript>().Fade(1, 0.005f, Color.black));
    //    // MAKE THIS COROUTINE WAIT FOR FADE SCRIPT TO BE DONE
    //    while (fadeCanvas.GetComponent<ScreenEffectsScript>().isFading) yield return null;
    //    _menu.canButtons = true;
    //    // LOAD MAIN MENU SCENE
    //    SceneManager.LoadScene("MainMenuScene", LoadSceneMode.Single);
    //    yield return null;
    //}
}