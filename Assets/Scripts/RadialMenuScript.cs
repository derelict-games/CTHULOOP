using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.Windows;
//using UnityEngine.UIElements;

public class RadialMenuScript : RyanBehaviour
{
    [Range(0, 1)] public float selectionThreshold;

    #region RADIAL MENU VISUALIZATION
    [Header("RADIAL MENU VISUALIZATION")]
    GameObject radialMenuObject;
    GameObject radialMenuPointerObject;
    GameObject radialMenuPointerOriginObject;
    GameObject radialMenuPointerDestinationObject;
    #endregion

    #region MENU ITEMS
    [Header("MENU ITEMS")]
    public GameObject[] items;
    public GameObject lightningSpellItem;
    public GameObject rainSpellItem;
    public GameObject snowSpellItem;
    public GameObject fogSpellItem;
    GameObject currentItemSelection;
    #endregion

    #region MONITORING
    [Header("MONITORING")]
    public float angleCurrent;
    public bool isRadialMenu;
    public bool isFreshlyOutOfRadialMenu;
    #endregion

    #region MONITORING
    [Header("MONITORING")]
    public Vector2 inputVectorAnalogStick;
    public Vector2 inputVectorMouse;
    Vector2 inputVectorIrregardless;
    Vector2 latestRadialMenuInput;
    Vector2 pointerTargetPosition;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource audioSource;
    AudioClip warpSound;
    AudioClip rustleSound;
    #endregion

    #region RECT TRANSFORM
    [Header("RECT TRANSFORM")]
    RectTransform radialMenuRectTransform;
    RectTransform pointerObjectRectTransform;
    RectTransform destinationObjectRectTransform;
    #endregion

    bool radialInputPressed;
    bool radialInputHeld;
    bool radialInputReleased;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
        RadialMenuVisibility();
        currentItemSelection = null;
    }

    void FindStuff()
    {
        // GAMEOBJECTS
        radialMenuObject = transform.GetChild(0).gameObject;
        radialMenuPointerObject = radialMenuObject.transform.Find("RadialMenuPointer").gameObject;
        radialMenuPointerOriginObject = radialMenuObject.transform.Find("RadialMenuPointerOrigin").gameObject;
        radialMenuPointerDestinationObject = radialMenuObject.transform.Find("RadialMenuPointerDestination").gameObject;
        // COMPONENTS
        radialMenuRectTransform = radialMenuObject.GetComponent<RectTransform>();
        pointerObjectRectTransform = radialMenuPointerObject.GetComponent<RectTransform>();
        destinationObjectRectTransform = radialMenuPointerDestinationObject.GetComponent<RectTransform>();
        // AUDIO
        audioSource = GetComponent<AudioSource>();
        warpSound = Resources.Load("Sounds/warpSound") as AudioClip;
        rustleSound = Resources.Load("Sounds/rustleSound") as AudioClip;
        // SELECTIONS
        //rainSpellItem = radialMenuObject.transform.Find("Rain").gameObject;
        //snowSpellItem = radialMenuObject.transform.Find("Snow").gameObject;
        //lightningSpellItem = radialMenuObject.transform.Find("Lightning").gameObject;
        //fogSpellItem = radialMenuObject.transform.Find("Fog").gameObject;
        //items = new GameObject[] { rainSpellItem, snowSpellItem, lightningSpellItem, fogSpellItem };

    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_gameState.isPaused) return;
        GetInputButtons();
        GetInputVector();
        if (radialInputPressed) RadialMenuInitial();
        // SHOW OR HIDE THE RADIAL MENU EACH TIME A PRESS OR RELEASE OF THE RADIAL MENU BUTTON OCCURS
        if (radialInputHeld) RadialMenuHeld();
        if (radialInputReleased) RadialMenuExit();
        if (isFreshlyOutOfRadialMenu)
        {
            // ALLOW CONTINUED CAMERA MOVEMENT ONLY IF CAMERA INPUT IS SUFFICIENTLY DIFFERENT FROM WHAT IT WAS DURING RADIAL MENU SELECTION
            if (Mathf.Abs((inputVectorIrregardless - latestRadialMenuInput).magnitude) > 0.5f) isFreshlyOutOfRadialMenu = false;
        }
        // UPDATE STATE
        _gameState.IsRadialMenu(isRadialMenu || isFreshlyOutOfRadialMenu);
    }

    void GetInputButtons()
    {
        radialInputPressed = (_input.debugInputPressed || Input.GetKeyDown(KeyCode.Tab));
        radialInputHeld = (_input.debugInputHeld || Input.GetKey(KeyCode.Tab));
        radialInputReleased = (_input.debugInputReleased || Input.GetKeyUp(KeyCode.Tab));
    }

    void RadialMenuInitial()
    {
        currentItemSelection = null;
        inputVectorMouse = Vector2.zero;
        inputVectorAnalogStick = Vector2.zero;
        inputVectorIrregardless = Vector2.zero;
        audioSource.PlayOneShot(warpSound);
        // BLUR SCREEN
        _screenEffects.Blur(true);
    }

    void RadialMenuHeld()
    {
        // UPDATE STATE
        isRadialMenu = true;
        GetInputVector();
        // CONTROL VISIBILITY
        RadialMenuVisibility();
        // GET CURRENT ANGLE
        angleCurrent = RyanMethod.FindArctangent(inputVectorIrregardless);
        // MOVE POINTER
        MoveRadialMenuDestination(radialMenuPointerDestinationObject, inputVectorIrregardless);
        // SELECT AN ITEM
        if (inputVectorIrregardless.magnitude > selectionThreshold) DetermineSelectedItem();
    }

    void RadialMenuExit()
    {
        // UPDATE STATE
        isRadialMenu = false;
        if (_input.gamepadUsed) isFreshlyOutOfRadialMenu = true;
        // TRACK WHAT PLAYER'S INPUT IS AT TIME THEY LAST USED THE RADIAL MENU
        if (_input.gamepadUsed) latestRadialMenuInput = inputVectorIrregardless;
        // RESET ICON SCALE
        foreach (GameObject item in items) item.transform.localScale = Vector3.one;
        // CONTROL VISIBILITY
        RadialMenuVisibility();
        // UNBLUR SCREEN
        _screenEffects.Blur(false);
        // INTERACT
        RadialMenuInteract();
    }

    void GetInputVector()
    {
        // GET MOUSEINPUT VECTOR
        inputVectorMouse += new Vector2(_input.MouseMovementInput().x, _input.MouseMovementInput().y) / 15;
        if (inputVectorMouse.magnitude > 1) inputVectorMouse = inputVectorMouse.normalized;
        // GET ANALOG STICK INPUT VECTOR WHILST STOPING IT FROM FLICKING
        inputVectorAnalogStick = Vector2.Lerp(inputVectorAnalogStick, _input.AnalogStickRightInput(), 0.25f);
        if (inputVectorAnalogStick.magnitude > 1) inputVectorAnalogStick = inputVectorAnalogStick.normalized;
        // USE WHICHEVER VECTOR REPRESENTS THE CURRENT CONTROL SCHEME
        inputVectorIrregardless = (_input.gamepadUsed) ? inputVectorAnalogStick : inputVectorMouse;
    }

    void RadialMenuVisibility()
    {
        radialMenuObject.SetActive(radialInputHeld);
    }

    void DetermineSelectedItem()
    {
        foreach (GameObject item in items)
        {
            float itemAngle = RyanMethod.FindArctangent(item.transform.localPosition);
            float angleDifference = Mathf.Abs(Mathf.DeltaAngle(angleCurrent, itemAngle));
            if (angleDifference < 180 / items.Length) currentItemSelection = item;
            HighlightSelectedItem(item, (item == currentItemSelection));
        }
    }

    void HighlightSelectedItem(GameObject selectedItem, bool currentlySelected)
    {
        selectedItem.transform.localScale = (currentlySelected) ? Vector3.one * 1.5f : Vector3.one;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void MoveRadialMenuDestination(GameObject destinationObject, Vector2 inputVector)
    {
        pointerTargetPosition = _input.gamepadUsed ? inputVector : new Vector3(inputVectorMouse.x, inputVectorMouse.y, 0);
        // STOP POINTER FROM GOING OUTSIDE THE CIRCLE
        if (pointerTargetPosition.magnitude > 1) pointerTargetPosition = pointerTargetPosition.normalized;
        // MOVE DESTINATION OBJECT
        destinationObject.transform.localPosition = pointerTargetPosition * (radialMenuRectTransform.rect.width / 2 - destinationObjectRectTransform.rect.width / 2);
        // MOVE POINTER
        radialMenuPointerObject.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, RyanMethod.FindArctangent(inputVectorIrregardless)));
        pointerObjectRectTransform.localScale = new Vector3 (destinationObject.transform.localPosition.magnitude / (radialMenuRectTransform.rect.width / 2), 1, 1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void RadialMenuInteract()
    {
        //if (currentItemSelection == null) return;
        //if (currentItemSelection == rainSpellItem) _weather.Rain(_weather.rainDensity, _weather.rainIntensity);
        //if (currentItemSelection == snowSpellItem) _weather.Snow(_weather.snowDensity, _weather.snowIntensity);
        //if (currentItemSelection == lightningSpellItem) _weather.ThunderAndLightning();
        //if (currentItemSelection == fogSpellItem)
        //{
        //    _weather.Fog(_weather.fogDensity, _weather.fogIntensity, _weather.fogColor);
        //}
        // PLAY SOUND UPON SELECTION
        //audioSource.PlayOneShot(rustleSound);
    }
}