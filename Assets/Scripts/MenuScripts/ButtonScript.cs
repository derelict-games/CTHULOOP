using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static InputCollectorScript;

public class ButtonScript : RyanBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
    public enum ButtonIdentity
    {
        UNKNOWN,
        PlayButton,
        ControlsButton,
        OptionsButton,
        CreditsButton,
        QuitButton,
        BackButton,
        CameraInversionHorizontalToggle,
        CameraInversionVerticalToggle,
        HUDToggle,
        WindowTypeToggle,
        ScreenResolutionToggle,
        GraphicsQualityToggle,
        CrouchInputModeToggle,
        ResumeButton,
        QuitToMenuButton,
        RespawnButton,
        HeadBobModeButton,
        SprintModeButton,
    }
    [SerializeField] public ButtonIdentity buttonIdentity;

    #region BUTTON COMPONENT
    [Header("BUTTON COMPONENT")]
    Button button;
    Slider slider;
    #endregion

    #region BUTTON TYPE
    [Header("BUTTON TYPE")]
    public bool isButton;
    public bool isToggle;
    public bool isSlider;
    public bool isBackButton;
    #endregion

    #region EVENTS
    [Header("EVENTS")]
    public bool isPointerEnter;
    public bool isPointerExit;
    public bool isSelected;
    public bool isDeselected;
    public bool isSubmitted;
    public bool isPointerClick;
    public bool isInteractable;
    public float timeWhenSelected;
    #endregion

    #region BUTTON TEXT
    [Header("BUTTON TEXT")]
    TMP_FontAsset buttonFont;
    TextMeshProUGUI buttonText;
    [HideInInspector] public GameObject valueDisplay;
    #endregion

    #region BUTTON SCALE
    [Header("BUTTON SCALE")]
    [Range(1, 2)] public float buttonScaleMultiplierSelect = 1.25f;
    [Range(1, 2)] public float buttonScaleMultiplierSubmit = 1.5f;
    public Vector2 buttonScaleTarget;
    float buttonRescaleLerpSpeed;
    Vector2 buttonScaleInitial;
    float buttonSwellAmplitude = 0.025f;
    float buttonSwellFrequency = 2;
    #endregion

    #region BUTTON COLOR
    [Header("BUTTON COLOR")]
    public Color textColorSelect = Color.cyan;
    public Color textColorSubmit = Color.blue;
    public Color textColorDisabled = new Color(0.1f, 0.1f, 0.1f, 1);
    Color textColorInitial;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource buttonAudioSource;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        FindButtonIdentity();
        isButton = TryGetComponent<Button>(out button);
        isSlider = TryGetComponent<Slider>(out slider);
        isButton = (!isSlider);
        // FIND VALUE DISPLAY GAMEOBJECT
        if (!isBackButton) valueDisplay = RyanMethod.FindGameObjectWithString(transform, "ValueDisplay");
        CreateButtonAudioSource();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        buttonFont = _menu.buttonFont;
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        // EVERY BUTTON IS INTERACTABLE BY DEFAULT
        isInteractable = true;
        // ADJUST FONT & SCALE
        buttonText.font = buttonFont;
        buttonScaleInitial = transform.localScale;
        textColorInitial = buttonText.color;
        textColorDisabled = new Color(0.1f, 0.1f, 0.1f, 1);
    }

    void FindButtonIdentity()
    {
        switch (this.gameObject.name)
        {
            case ("PlayButton"): buttonIdentity = ButtonIdentity.PlayButton; break;
            case ("ControlsButton"): buttonIdentity = ButtonIdentity.ControlsButton; break;
            case ("OptionsButton"): buttonIdentity = ButtonIdentity.OptionsButton; break;
            case ("CreditsButton"): buttonIdentity = ButtonIdentity.CreditsButton; break;
            case ("QuitButton"): buttonIdentity = ButtonIdentity.QuitButton; break;
            case ("BackButton"): buttonIdentity = ButtonIdentity.BackButton; break;
            case ("CameraInversionHorizontalToggle"): buttonIdentity = ButtonIdentity.CameraInversionHorizontalToggle; break;
            case ("CameraInversionVerticalToggle"): buttonIdentity = ButtonIdentity.CameraInversionVerticalToggle; break;
            case ("HUDToggle"): buttonIdentity = ButtonIdentity.HUDToggle; break;
            case ("WindowTypeToggle"): buttonIdentity = ButtonIdentity.WindowTypeToggle; break;
            case ("ScreenResolutionToggle"): buttonIdentity = ButtonIdentity.ScreenResolutionToggle; break;
            case ("GraphicsQualityToggle"): buttonIdentity = ButtonIdentity.GraphicsQualityToggle; break;
            case ("CrouchInputModeToggle"): buttonIdentity = ButtonIdentity.CrouchInputModeToggle; break;
            case ("ResumeButton"): buttonIdentity = ButtonIdentity.ResumeButton; break;
            case ("QuitToMenuButton"): buttonIdentity = ButtonIdentity.QuitToMenuButton; break;
            case ("RespawnButton"): buttonIdentity = ButtonIdentity.RespawnButton; break;
            case ("HeadBobModeToggle"): buttonIdentity = ButtonIdentity.HeadBobModeButton; break;
            case ("SprintModeToggle"): buttonIdentity = ButtonIdentity.SprintModeButton; break;
            default: buttonIdentity = ButtonIdentity.UNKNOWN; break;
        }
        isBackButton = (buttonIdentity is ButtonIdentity.BackButton);
    }

    void CreateButtonAudioSource()
    {
        buttonAudioSource = gameObject.AddComponent<AudioSource>();
        buttonAudioSource.reverbZoneMix = 0;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (!isSlider) button.enabled = _menu.canButtons;
        if (slider) slider.enabled = _menu.canButtons;
        // CHECK IF INTERACTABLE
        CheckIfInteractable();
        RefreshButtonState();
        if (_input.FaceButtonEastInputPressed() && isBackButton && !_menu.isMovingMenu) ButtonPressed();
        if (((_input.FaceButtonSouthInputPressed() || Input.GetKeyDown(KeyCode.Return))) && isSelected && !_menu.isMovingMenu && isInteractable) ButtonPressed();
    }

    public bool CheckIfInteractable()
    {
        // DISABLE BUTTON IF IT IS SCREEN RESOLUTION TOGGLE BUTTON AND MONITOR DOES NOT SUPPORT 4K
        if (buttonIdentity is ButtonIdentity.ScreenResolutionToggle && !_preferences.CheckIfCan4K()) isInteractable = false;
        if (buttonIdentity is ButtonIdentity.RespawnButton) isInteractable = (_gameState.CanRespawn() && !_gameState.isInMainMenu);
        if (isButton) GetComponent<Button>().interactable = isInteractable;
        // RETURN VALUE
        return isInteractable;
    }
    
    #region BUTTON REFRESH
    public void RefreshButtonState()
    {
        isPointerEnter = false;
        isPointerExit = false;
        if (EventSystem.current.currentSelectedGameObject != this.gameObject) isSelected = false;
        isDeselected = false;
        isSubmitted = false;
        isPointerClick = false;
        UpdateSizeAndColor();
    }
    void UpdateSizeAndColor()
    {
        if (!isSelected && !isSubmitted)
        {
            buttonScaleTarget = buttonScaleInitial;
            buttonText.color = textColorInitial;
        }
        if (!isSubmitted && isSelected)
        {
            buttonScaleTarget = buttonScaleInitial * buttonScaleMultiplierSelect * (1 - buttonSwellAmplitude + buttonSwellAmplitude * Mathf.Cos((Time.time - timeWhenSelected) * buttonSwellFrequency));
            buttonText.color = textColorSelect;
        }
        if (isSubmitted)
        {
            buttonScaleTarget = buttonScaleInitial * buttonScaleMultiplierSubmit;
            buttonText.color = textColorSubmit;
        }
        if (!isInteractable)
        {
            buttonText.color = textColorDisabled;
        }
        buttonRescaleLerpSpeed = (isSubmitted) ? 1 : (transform.localScale.magnitude < buttonScaleTarget.magnitude) ? 0.25f : 0.10f;
        transform.localScale = Vector3.Lerp(transform.localScale, buttonScaleTarget, buttonRescaleLerpSpeed * 60 * Time.deltaTime);
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region BUTTON INTERACTIONS
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        if (!_menu.canButtons || _input.inputDeviceTypeCurrent is not InputDeviceType.PC) return; // NOT PC
        isPointerEnter = true;
        _menu.MakeSelected(this.gameObject);
        ButtonSelectSound();
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        if (_input.inputDeviceTypeCurrent is not InputDeviceType.PC) return; // NOT PC
        isPointerExit = true;
        _menu.DeselectAll();
    }

    public void OnSelect(BaseEventData baseEventData)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"{this.gameObject.name}: OnSelect()");
        if (!(bool)_menu) return;
        if (!_menu.canButtons || !isInteractable) return;
        isSelected = true;
        timeWhenSelected = Time.time;
        ButtonSelectSound();
        //_menu.Select(this.gameObject);
    }

    public void OnDeselect(BaseEventData baseEventData)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"{this.gameObject.name}: OnDeselect()");
        isDeselected = true;
        isSelected = false;
        //button.transform.localScale = Vector3.one;
    }

    public void OnSubmit(BaseEventData baseEventData)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"{this.gameObject.name}: OnSubmit()");
        if (!_menu.canButtons || _input.FaceButtonEastInputHeld() || _input.FaceButtonEastInputPressed()) return;
        if (isSlider) return;
        isSubmitted = true;
        ButtonPressed();
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        if (!_menu.canButtons || !isInteractable || _input.inputDeviceTypeCurrent is not InputDeviceType.PC) return; // NOT PC
        if (isSlider) return;
        if (pointerEventData.button == PointerEventData.InputButton.Left)
        {
            isPointerClick = true;
            ButtonPressed();
        }
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region BUTTON PRESS
    public void ButtonPressed()
    {
        if (!_menu.canButtons) return;
        //Debug.Log(this.gameObject.name + " pressed!");
        // LOG BUTTON PRESS (DEV)
        //_dev.DisplayText(_dev.debugText0, $"buttonPressed = {this.gameObject.name}");
        // DE-SELECT BUTTON IF IT IS NOT A TOGGLE NOR A SLIDER
        if (!(isToggle || isSlider)) _menu.DeselectAll();
        // DO THINGS DEPENDING ON WHICH BUTTON WAS PRESSED
        switch (buttonIdentity)
        {
            case (ButtonIdentity.PlayButton): PlayButtonPressed(); break;
            case (ButtonIdentity.ControlsButton): ControlsButtonPressed(); break;
            case (ButtonIdentity.OptionsButton): OptionsButtonPressed(); break;
            case (ButtonIdentity.CreditsButton): CreditsButtonPressed(); break;
            case (ButtonIdentity.QuitButton): QuitButtonPressed(); break;
            case (ButtonIdentity.BackButton): BackButtonPressed(); break;
            case (ButtonIdentity.CameraInversionHorizontalToggle): _options.CameraInversionHorizontalToggle(); break;
            case (ButtonIdentity.CameraInversionVerticalToggle): _options.CameraInversionVerticalToggle(); break;
            case (ButtonIdentity.HUDToggle): _options.HUDToggle(); break;
            case (ButtonIdentity.WindowTypeToggle): _options.WindowTypeToggle(); break;
            case (ButtonIdentity.ScreenResolutionToggle): _options.ScreenResolutionToggle(); break;
            case (ButtonIdentity.GraphicsQualityToggle): _options.GraphicsQualityToggle(); break;
            case (ButtonIdentity.CrouchInputModeToggle): _options.CrouchInputModeToggle(); break;
            case (ButtonIdentity.ResumeButton): ResumeButtonPressed(); break;
            case (ButtonIdentity.QuitToMenuButton): QuitToMenuButtonPressed(); break;
            case (ButtonIdentity.RespawnButton): RespawnButtonPressed(); break;
            case (ButtonIdentity.HeadBobModeButton): _options.HeadBobModeToggle(); break;
            case (ButtonIdentity.SprintModeButton): _options.SprintModeToggle(); break;
            default: DefaultButtonPressed(); break;
        }
        // AUDIO
        ButtonPressedSoundMiddleMan();
        // RESET TIME SINCE BUTTON PRESS COUNTER
        _menu.ResetTimeSinceButtonPress();
        // STOP BUTTON FROM BEING TOO BIG UPON RETURN TO MENU
        this.gameObject.GetComponent<ButtonScript>().isSubmitted = false;
        if ((bool)_options) _options.DisplayCurrentOptionsOnButtons();
        else _options = RyanMethod.GetComponentFromGameObject<OptionsPanelScript>(RyanMethod.FindGameObjectWithString("OptionsMenuPanel"));
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region BUTTON PRESS OUTCOMES
    public void DefaultButtonPressed()
    {
        //Debug.Log("DefaultButtonPressed()");
    }

    public void PlayButtonPressed()
    {
        if (!_gameState.isPaused) _menu.ExitMenu();
        if (_gameState.isPaused) _pause.UnPause();
    }

    public void ControlsButtonPressed()
    {
        //Debug.Log("ControlsButtonPressed()");
        _menu.MenuChange(_menu.controlsMenuPanelObject);
    }

    public void OptionsButtonPressed()
    {
        //Debug.Log("OptionsButtonPressed()");
        _options.DisplayCurrentOptionsOnButtons();
        _menu.MenuChange(_menu.optionsMenuPanelObject);
    }

    public void CreditsButtonPressed()
    {
        //Debug.Log("CreditsButtonPressed()");
        _menu.MenuChange(_menu.creditsMenuPanelObject);
    }

    public void QuitButtonPressed()
    {
        //Debug.Log("QuitButtonPressed()");
        _menu.canButtons = false;
        //_gameControllerMenu.StopAllCoroutines();
        _screenEffects.StopAllCoroutines();
        StartCoroutine(QuitCoroutine());
    }

    public IEnumerator QuitCoroutine()
    {
        _menu.canButtons = false;
        // TELL FADE CANVAS TO PERFORM FADE METHOD
        _screenEffects.FadeOut(240);
        // LINGER FOR A BIT
        yield return new WaitForSeconds(1);
        // DISALLOW SCENE SWITCHING UNTIL FADE OUT IS COMPLETE
        while (screenEffectsCanvas.GetComponent<ScreenEffectsScript>().isFading || _menu.soundPlayerAudioSource.isPlaying) yield return null;
        // LINGER ON FADED SCREEN
        yield return new WaitForSeconds(1);
        // CLOSE APPLICATION
        Application.Quit();
    }

    public void BackButtonPressed()
    {
        //Debug.Log("BackButtonPressed()");
        _menu.MenuChange(_menu.mainMenuPanelObject);
    }

    public void ResumeButtonPressed()
    {
        //Debug.Log("ResumeButtonPressed()");
        GameObject pauseObject = GameObject.Find("PauseObject");
        PauseScript _pause = pauseObject.GetComponent<PauseScript>();
        _menu.soundPlayerAudioSource.pitch = 1f;
        _menu.soundPlayerAudioSource.PlayOneShot(_menu.backButtonPressAudioClip, 0.5f);
        _pause.UnPause();
    }

    public void QuitToMenuButtonPressed()
    {
        //Debug.Log("ResumeButtonPressed()");
        GameObject pauseObject = GameObject.Find("PauseObject");
        PauseScript _pause = pauseObject.GetComponent<PauseScript>();
        _pause.QuitToMenu();
    }

    public void RespawnButtonPressed()
    {
        if (_gameState.isPaused) _pause.UnPause();
        _spawn.RespawnAtCheckpoint();
    }

    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region BUTTON SOUNDS
    public void ButtonSelectSound()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning("ButtonScript: ButtonSelectSound()");
        if (_menu.timeSinceButtonPress < Time.fixedDeltaTime * 2 || _menu.isMovingMenu || _pause.framesSincePaused < Time.deltaTime * 2) return;
        buttonAudioSource.pitch = 1f;
        buttonAudioSource.PlayOneShot(_menu.buttonSelectAudioClip, 0.25f);
    }
    public void ButtonPressedSoundMiddleMan()
    {
        if (buttonIdentity is ButtonIdentity.PlayButton || buttonIdentity is ButtonIdentity.RespawnButton) return;
        else if (buttonIdentity is ButtonIdentity.BackButton) ButtonPressedSound(_menu.backButtonPressAudioClip, 1f, 0.5f);
        else if (buttonIdentity is ButtonIdentity.QuitButton) ButtonPressedSound(_menu.monsterWailAudioClip, 1f, 0.5f);
        else ButtonPressedSound(_menu.buttonPressAudioClip, 1f, 1);
    }

    public void ButtonPressedSound(AudioClip audioClip, float volume, float pitch)
    {
        //Debug.Log("ButtonPressedSound()");
        _menu.soundPlayerAudioSource.pitch = pitch;
        _menu.soundPlayerAudioSource.PlayOneShot(audioClip, volume);
    }
    #endregion
}