using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MenuScript : RyanBehaviour
{
    #region AUDIO
    [Header("AUDIO")]
    public AudioSource soundPlayerAudioSource;
    public AudioClip buttonSelectAudioClip;
    public AudioClip buttonPressAudioClip;
    public AudioClip backButtonPressAudioClip;
    public AudioClip playGameAudioClip;
    public AudioClip monsterWailAudioClip;
    public AudioClip respawnAudioClip;
    #endregion

    #region MENU SNAP PARAMETERS
    [Header("MENU SNAP PARAMETERS")]
    [SerializeField] [Range(0, 500f)] private float menuMoveSpeed;
    [SerializeField] [Range(0, 500f)] private float menuSnapBackSpeed;
    [SerializeField] [Range(0, 1)] private float menuSnapOvershoot;
    #endregion

    #region MENU SWAP
    [Header("MENU SWAP")]
    public GameObject currentPanelObject;
    public GameObject targetPanelObject;
    #endregion

    #region MENU PANELS
    [Header("MENU PANELS")]
    [HideInInspector] public GameObject menuContainerPanelObject;
    [HideInInspector] public GameObject mainMenuPanelObject;
    [HideInInspector] public GameObject controlsMenuPanelObject;
    [HideInInspector] public GameObject optionsMenuPanelObject;
    [HideInInspector] public GameObject creditsMenuPanelObject;
    #endregion

    #region MENU BUTTON PANELS
    [Header("MENU BUTTON PANELS")]
    public GameObject targetButtonPanelObject;
    public GameObject mainMenuButtonPanelObject;
    //public GameObject controlsMenuButtonPanelObject;
    //public GameObject optionsMenuButtonPanelObject;
    //public GameObject creditsMenuButtonPanelObject;
    #endregion

    #region BUTTONS
    [Header("BUTTONS")]
    public GameObject defaultHighlightedButton;
    public GameObject lastHighlightedButton;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool isMovingMenu;
    public float timeSinceButtonPress;
    public bool canButtons = true;
    #endregion

    #region FONTS
    [Header("FONTS")]
    public TMP_FontAsset buttonFont;
    public TMP_FontAsset titleFontPrimary;
    public TMP_FontAsset titleFontSecondary;
    public TMP_FontAsset bodyTextFont;
    public TextMeshProUGUI[] allTextComponents;
    #endregion

    public OptionsPanelScript optionsScript;
    public ControlsPanelScript controlsScript;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        // MENU PANEL OBJECTS
        GetMenuPanelObjects();
        MenuPanelObjectsInitialPositions();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        // AUDIO
        soundPlayerAudioSource = GetComponent<AudioSource>();
        timeSinceButtonPress = 0;
        SelectButton(mainMenuButtonPanelObject.transform.Find("PlayButton").gameObject);
        // AUTO-SELECT FIRST BUTTON IN BUTTON PANEL LIST
        if (!_dev.skipMainMenu)
        {
            EventSystem.current.SetSelectedGameObject(RyanMethod.FindChildWithTag(targetButtonPanelObject, "DefaultMenuSelectTag"), new BaseEventData(EventSystem.current));
            //defaultHighlightedButton = RyanMethod.FindGameObjectWithString("PlayButton");
            //EventSystem.current.SetSelectedGameObject(defaultHighlightedButton, new BaseEventData(EventSystem.current));
            EventSystem.current.currentSelectedGameObject.transform.localScale *= 1.05f;
        }
        canButtons = true;
        // START GAME WITH PLAY BUTTON SELECTED
        //if (_gameState.isInMainMenu) GameObject.Find("PlayButton").GetComponent<ButtonScript>().isSelected = true;
        allTextComponents = GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI textComponent in allTextComponents)
        {
            if (textComponent.gameObject.name == "MenuText") ChangeFont(textComponent, titleFontPrimary);
            else if (textComponent.gameObject.name == "ButtonText" || textComponent.gameObject.name == "ValueDisplay") ChangeFont(textComponent, buttonFont);
            else ChangeFont(textComponent, bodyTextFont);
        }
        // START WITH NON-MAIN MENUS DISABLED
        //optionsMenuPanelObject.SetActive(false);
        //controlsMenuPanelObject.SetActive(false);
        //creditsMenuPanelObject.SetActive(false);
    }

    public void DeactivateNonMainMenus()
    {
        optionsMenuPanelObject.SetActive(false);
        controlsMenuPanelObject.SetActive(false);
        creditsMenuPanelObject.SetActive(false);
    }

    void GetMenuPanelObjects()
    {
        menuContainerPanelObject = transform.Find("MenuContainerPanel").gameObject;
        mainMenuPanelObject = menuContainerPanelObject.transform.Find("MainMenuPanel").gameObject;
        optionsMenuPanelObject = menuContainerPanelObject.transform.Find("OptionsMenuPanel").gameObject;
        controlsMenuPanelObject = menuContainerPanelObject.transform.Find("ControlsMenuPanel").gameObject;
        creditsMenuPanelObject = menuContainerPanelObject.transform.Find("CreditsMenuPanel").gameObject;
        mainMenuButtonPanelObject = mainMenuPanelObject.transform.Find("MainMenuButtonPanel").gameObject;
        // SET INITIAL CURRENT AND TARGET MENUS
        currentPanelObject = mainMenuPanelObject;
        targetPanelObject = mainMenuPanelObject;
        targetButtonPanelObject = mainMenuButtonPanelObject;
    }

    void MenuPanelObjectsInitialPositions()
    {
        mainMenuPanelObject.transform.localPosition = Vector2.zero;
        optionsMenuPanelObject.transform.localPosition = new Vector2(Screen.width, 0);
        controlsMenuPanelObject.transform.localPosition = new Vector2(-Screen.width, 0);
        creditsMenuPanelObject.transform.localPosition = new Vector2(0, -Screen.height);
    }

    void ChangeFont(TextMeshProUGUI textComponent, TMP_FontAsset font)
    {
        textComponent.font = font;
    }

    void SelectButton(GameObject buttonObject)
    {
        buttonObject.GetComponent<ButtonScript>().isSelected = true;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        lastHighlightedButton = EventSystem.current.currentSelectedGameObject;
        if ((_gameState.isPaused || _gameState.isInMainMenu) && _input.GamepadUsed() && (lastHighlightedButton == null)) RehighlightMainButtonOnInput();
        DeselectAllOnMouseMove();
    }

    void RehighlightMainButtonOnInput()
    {
        bool anyMouseButtonClicked = (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2));
        bool anyDPadButtonInput = (_input.DPadDownInputPressed() || _input.DPadUpInputPressed() || _input.DPadLeftInputPressed() || _input.DPadRightInputPressed());
        bool anyAnalogStickInput = (_input.AnalogStickLeftInput().magnitude != 0 || _input.AnalogStickRightInput().magnitude != 0);
        if (((Input.anyKeyDown && !anyMouseButtonClicked) || (anyAnalogStickInput && _input.MouseMovementInput().magnitude == 0) || anyDPadButtonInput))
        {
            EventSystem.current.SetSelectedGameObject(RyanMethod.FindChildWithTag(targetButtonPanelObject, "DefaultMenuSelectTag"));//string
        }
    } 

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        TimeSinceButtonPressCounter();
    }

    void TimeSinceButtonPressCounter()
    {
        timeSinceButtonPress += Time.fixedDeltaTime;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region MENU CHANGE
    public void MenuChange(GameObject targetMenu)
    {
        if (lastHighlightedButton != null) lastHighlightedButton.transform.localScale = Vector3.one;
        // DISALLOW MENU SWAPPING IF IT IS ALREADY SWAPPING
        if (isMovingMenu) return;
        // TURN THE TARGET MENU ON
        targetMenu.SetActive(true);
        // GET THE TARGET MENU'S POSITION
        Vector3 targetMenuPositionInitial = targetMenu.transform.localPosition - currentPanelObject.transform.localPosition;
        Vector3 menuContainerPositionTarget = menuContainerPanelObject.transform.localPosition - targetMenuPositionInitial;
        Vector3 overshootPosition = menuContainerPositionTarget - (targetMenuPositionInitial) * menuSnapOvershoot;
        StartCoroutine(MenuChangeCoroutine(targetMenu, menuContainerPositionTarget, overshootPosition));
    }

    public IEnumerator MenuChangeCoroutine(GameObject targetMenuObject, Vector3 targetPosition, Vector3 overshootPosition)
    {
        // UPDATE STATE TO DISABLE BUTTON PRESSING DURING MENU MOVEMENT
        isMovingMenu = true;
        // MOVE TOWARD OVERSHOOT POSITION
        while ((menuContainerPanelObject.transform.localPosition - overshootPosition).magnitude >= menuMoveSpeed)
        {
            //menuContainerPanelObject.transform.localPosition = Vector3.Lerp(menuContainerPanelObject.transform.localPosition, overshootPosition, menuMoveLerpSpeed * 60 * Time.deltaTime);
            menuContainerPanelObject.transform.localPosition = Vector3.MoveTowards(menuContainerPanelObject.transform.localPosition, overshootPosition, menuMoveSpeed * 60 * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        // DISABLE BUTTONS WHICH ARE NOT ON CURRENT SCREEN
        currentPanelObject.SetActive(false);
        // DESIGNATE CURRENT SCREEN'S BUTTONS AS THE CURRENT BUTTONS
        currentPanelObject = targetMenuObject;
        // AUTO-SELECT FIRST BUTTON IN BUTTON PANEL LIST
        targetButtonPanelObject = null;
        foreach(Transform child in currentPanelObject.transform)
        {
            if (child.gameObject.CompareTag("ButtonPanelTag")) targetButtonPanelObject = child.gameObject;//string
        }
        // SELECT THE DEFAULT BUTTON FOR THIS MENU
        //if (_input.GamepadUsed()) MakeSelected(RyanMethod.FindChildWithTag(targetButtonPanelObject, "DefaultMenuSelectTag"));//string
        MakeSelected(RyanMethod.FindChildWithTag(targetButtonPanelObject, "DefaultMenuSelectTag"));//string
        // MOVE TOWARD FINAL POSITION
        while ((menuContainerPanelObject.transform.localPosition - targetPosition).magnitude >= menuSnapBackSpeed)
        {
            //menuContainerPanelObject.transform.localPosition = Vector3.Lerp(menuContainerPanelObject.transform.localPosition, targetPosition, menuSnapBackLerpSpeed * 60 * Time.deltaTime);
            menuContainerPanelObject.transform.localPosition = Vector3.MoveTowards(menuContainerPanelObject.transform.localPosition, targetPosition, menuSnapBackSpeed * 60 * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        // MOVE TO FINAL POSITION
        menuContainerPanelObject.transform.localPosition = targetPosition;
        // RE-ENABLE BUTTON PRESSING NOW THAT MENU MOVEMENT IS FINISHED
        isMovingMenu = false;
    }

    public void ExitMenu()
    {
        menuContainerPanelObject.SetActive(false);
        _gameState.isInMainMenu = false;
    }
    #endregion

    #region SELECTION/DE-SELECTION
    public void MakeSelected(GameObject button)
    {
        if (!canButtons) return;
        EventSystem.current.SetSelectedGameObject(button, new BaseEventData(EventSystem.current));
    }

    public void DeselectAll()
    {
        EventSystem.current.SetSelectedGameObject(null, new BaseEventData(EventSystem.current));
    }

    public void DeselectAllOnMouseMove()
    {
        if (_input.MouseMovementInput().magnitude > 0 && EventSystem.current.currentSelectedGameObject == null) DeselectAll();
    }
    #endregion

    public void ResetTimeSinceButtonPress()
    {
        timeSinceButtonPress = 0;
    }
}