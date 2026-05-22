using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputCollectorScript;

public class InputSymbolsScript : RyanBehaviour
{
    public InputDeviceType inputDeviceTypeStale;

    #region INPUTS
    //// MOUSE MOVEMENT
    //[Header("MOUSE MOVEMENT")]
    //public Sprite mouseMovementSprite;
    //[Header("MOUSE SCROLL")]
    //public Sprite mouseScrollSprite;
    // MOUSE CLICK INPUTS
    [Header("MOUSE CLICK LEFT")]
    Sprite mouseClickLeftSprite;
    [Header("MOUSE CLICK RIGHT")]
    Sprite mouseClickRightSprite;
    //[Header("MOUSE CLICK MIDDLE")]
    //public Sprite mouseClickMiddleSprite;
    //// ANALOG STICK MOVEMENT
    //[Header("ANALOG STICK LEFT")]
    //public Sprite analogStickLeftSprite; 
    //[Header("ANALOG STICK RIGHT")]
    //public Sprite analogStickRightSprite;
    //// MIDDLE BUTTON INPUTS
    //[Header("DEBUG")]
    //public Sprite debugSprite; 
    //[Header("PAUSE")]
    //public Sprite pauseSprite;
    // FACE BUTTON INPUTS
    [Header("FACE BUTTON SOUTH")]
    public Sprite faceButtonSouthSprite; Sprite faceButtonSouthSpriteXbone; Sprite faceButtonSouthSpritePlaystation;
    [Header("FACE BUTTON NORTH")]
    public Sprite faceButtonNorthSprite; Sprite faceButtonNorthSpriteXbone; Sprite faceButtonNorthSpritePlaystation;
    [Header("FACE BUTTON WEST")]
    public Sprite faceButtonWestSprite; Sprite faceButtonWestSpriteXbone; Sprite faceButtonWestSpritePlaystation;
    [Header("FACE BUTTON EAST")]
    public Sprite faceButtonEastSprite; Sprite faceButtonEastSpriteXbone; Sprite faceButtonEastSpritePlaystation;
    //// SHOULDER BUTTON INPUTS
    //[Header("SHOULDER BUTTON LEFT")]
    //public Sprite shoulderButtonLeftSprite; 
    //[Header("SHOULDER BUTTON RIGHT")]
    //public Sprite shoulderButtonRightSprite;
    //[Header("LEFT TRIGGER")]
    //public Sprite triggerLeftSprite; 
    //[Header("RIGHT TRIGGER")]
    //public Sprite triggerRightSprite;
    //// ANALOG STICK BUTTON INPUTS
    //[Header("ANALOG STICK BUTTON LEFT")]
    //public Sprite analogStickButtonLeftSprite; 
    //[Header("ANALOG STICK BUTTON RIGHT")]
    //public Sprite analogStickButtonRightSprite;
    //// D PAD BUTTON INPUTS
    //[Header("D PAD BUTTON DOWN")]
    //public Sprite dPadDownSprite; 
    //[Header("D PAD BUTTON UP")]
    //public Sprite dPadUpSprite; 
    //[Header("D PAD BUTTON LEFT")]
    //public Sprite dPadLeftSprite; 
    //[Header("D PAD BUTTON RIGHT")]
    //public Sprite dPadRightSprite;
    #endregion

    public Sprite[] sprites;
    public Sprite[] xboneSprites;
    public Sprite[] playstationSprites;

    public Sprite interactInputSprite;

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
        FindSprites();
        UpdateAllInputSprites();
    }

    void FindSprites()
    {
        // PC
        mouseClickLeftSprite = Resources.Load<Sprite>("Images/MouseImages/LMBClick");
        mouseClickRightSprite = Resources.Load<Sprite>("Images/MouseImages/RMBClick");
        //
        // XBONE
        faceButtonSouthSpriteXbone = Resources.Load<Sprite>("Images/ControllerImages/AButtonImage");
        faceButtonNorthSpriteXbone = Resources.Load<Sprite>("Images/ControllerImages/YButtonImage");
        faceButtonWestSpriteXbone = Resources.Load<Sprite>("Images/ControllerImages/XButtonImage");
        faceButtonEastSpriteXbone = Resources.Load<Sprite>("Images/ControllerImages/BButtonImage");
        /*
        debugSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        pauseSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        shoulderButtonLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        shoulderButtonRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        triggerLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        triggerRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickButtonLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickButtonRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadDownSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadUpSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        */
        xboneSprites = new Sprite[]
        {
        faceButtonSouthSpriteXbone,
        faceButtonNorthSpriteXbone,
        faceButtonWestSpriteXbone,
        faceButtonEastSpriteXbone 
        };
        //
        // PLAYSTATION
        faceButtonSouthSpritePlaystation = Resources.Load<Sprite>("Images/ControllerImages/CrossButtonImage");
        faceButtonNorthSpritePlaystation = Resources.Load<Sprite>("Images/ControllerImages/TriangleButtonImage");
        faceButtonWestSpritePlaystation = Resources.Load<Sprite>("Images/ControllerImages/SquareButtonImage");
        faceButtonEastSpritePlaystation = Resources.Load<Sprite>("Images/ControllerImages/CircleButtonImage");
        /*
        debugSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        pauseSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        shoulderButtonLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        shoulderButtonRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        triggerLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        triggerRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickButtonLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        analogStickButtonRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadDownSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadUpSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadLeftSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        dPadRightSprite = Resources.Load<Sprite>("Images/ControllerImages/XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        */
        playstationSprites = new Sprite[]
        {
        faceButtonSouthSpritePlaystation,
        faceButtonNorthSpritePlaystation,
        faceButtonWestSpritePlaystation,
        faceButtonEastSpritePlaystation
        };
        //
        sprites = new Sprite[xboneSprites.Length];
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (inputDeviceTypeStale != _input.inputDeviceTypeCurrent)
        {
            UpdateAllInputSprites();
        }
    }

    void UpdateAllInputSprites()
    {
        UpdateInputSprites();
        UpdateInteractSprites();
    }

    void UpdateInputSprites()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (_input.inputDeviceTypeCurrent is InputDeviceType.Xbone) sprites[i] = xboneSprites[i];
            if (_input.inputDeviceTypeCurrent is InputDeviceType.Playstation) sprites[i] = playstationSprites[i];
        }
        inputDeviceTypeStale = _input.inputDeviceTypeCurrent;
    }

    void UpdateInteractSprites()
    {
        if (_input.inputDeviceTypeCurrent is InputDeviceType.PC) interactInputSprite = mouseClickLeftSprite;
        if (_input.inputDeviceTypeCurrent is InputDeviceType.Xbone) interactInputSprite = faceButtonSouthSpriteXbone;
        if (_input.inputDeviceTypeCurrent is InputDeviceType.Playstation) interactInputSprite = faceButtonSouthSpritePlaystation;
    }
}