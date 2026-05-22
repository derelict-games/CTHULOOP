using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
//using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.Windows;

public class InputCollectorScript : MonoBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    DevScript _dev;
    PreferencesManagerScript _preferences;
    GameStateCollectorScript _gameState;
    PlayerInputActions playerinputActions;
    #endregion

    #region INPUT DEVICE
    [Header("INPUT DEVICE")]
    public bool gamepadUsed;
    public InputDevice inputDevicePrevious;
    public InputDevice inputDeviceCurrent;
    public enum InputDeviceType { PC, Xbone, Playstation, Gamepad }
    public InputDeviceType inputDeviceTypePrevious;
    public InputDeviceType inputDeviceTypeCurrent;
    [HideInInspector] public bool inputDeviceJustChanged;
    #endregion

    #region ARRAYS
    [Header("ARRAYS")]
    string[] boolInputNameArray;
    string[] vectorInputNameArray;
    bool[] inputBoolMethodArray;
    Vector2[] inputVectorMethodArray;
    bool[] inputBoolsCurrentArray;
    Vector2[] inputVectorsCurrentArray;
    #endregion

    #region INPUTS
    [Header("INPUTS")]
    //public bool isInputting;
    // ANALOG STICK MOVEMENT
    [Header("ANALOG STICK LEFT")]
    public Vector2 analogStickLeft; public float analogStickLeftMagnitude; public bool analogStickLeftInputActive; InputAction analogStickLeftInputAction;
    [Header("ANALOG STICK RIGHT")]
    public Vector2 analogStickRight; public float analogStickRightMagnitude; public bool analogStickRightInputActive; InputAction analogStickRightInputAction;
    // MOUSE MOVEMENT
    [Header("MOUSE MOVEMENT")]
    public Vector2 mouseMovement; public float mouseMovementMagnitude; public bool mouseMovementInputActive; InputAction mouseMovementInputAction;
    [Header("MOUSE SCROLL")]
    public bool mouseScrollActive; public float mouseScrollValue; InputAction mouseScrollInputAction;
    // MOUSE CLICK INPUTS
    [Header("MOUSE CLICK LEFT")]
    public bool mouseClickLeftInputPressed; public bool mouseClickLeftInputHeld; public bool mouseClickLeftInputReleased; InputAction mouseClickLeftInputAction;
    [Header("MOUSE CLICK RIGHT")]
    public bool mouseClickRightInputPressed; public bool mouseClickRightInputHeld; public bool mouseClickRightInputReleased; InputAction mouseClickRightInputAction;
    [Header("MOUSE CLICK MIDDLE")]
    public bool mouseClickMiddleInputPressed; public bool mouseClickMiddleInputHeld; public bool mouseClickMiddleInputReleased; InputAction mouseClickMiddleInputAction;
    // MIDDLE BUTTON INPUTS
    [Header("DEBUG")]
    public bool debugInputPressed; public bool debugInputHeld; public bool debugInputReleased; InputAction debugInputAction;
    [Header("PAUSE")]
    public bool pauseInputPressed; public bool pauseInputHeld; public bool pauseInputReleased; InputAction pauseInputAction;
    // FACE BUTTON INPUTS
    [Header("FACE BUTTON SOUTH")]
    public bool faceButtonSouthInputPressed; public bool faceButtonSouthInputHeld; public bool faceButtonSouthInputReleased; InputAction faceButtonSouthInputAction;
    [Header("FACE BUTTON NORTH")]
    public bool faceButtonNorthInputPressed; public bool faceButtonNorthInputHeld; public bool faceButtonNorthInputReleased; InputAction faceButtonNorthInputAction;
    [Header("FACE BUTTON WEST")]
    public bool faceButtonWestInputPressed; public bool faceButtonWestInputHeld; public bool faceButtonWestInputReleased; InputAction faceButtonWestInputAction;
    [Header("FACE BUTTON EAST")]
    InputAction faceButtonEastInputAction; public bool faceButtonEastInputPressed; public bool faceButtonEastInputHeld; public bool faceButtonEastInputReleased;
    // SHOULDER BUTTON INPUTS
    [Header("SHOULDER BUTTON LEFT")]
    public bool shoulderButtonLeftInputPressed; public bool shoulderButtonLeftInputHeld; public bool shoulderButtonLeftInputReleased; InputAction shoulderButtonLeftInputAction;
    [Header("SHOULDER BUTTON RIGHT")]
    public bool shoulderButtonRightInputPressed; public bool shoulderButtonRightInputHeld; public bool shoulderButtonRightInputReleased; InputAction shoulderButtonRightInputAction;
    [Header("LEFT TRIGGER")]
    public bool triggerLeftInputPressed; public bool triggerLeftInputHeld; public bool triggerLeftInputReleased; InputAction triggerLeftInputAction;
    [Header("RIGHT TRIGGER")]
    public bool triggerRightInputPressed; public bool triggerRightInputHeld; public bool triggerRightInputReleased; InputAction triggerRightInputAction;
    // ANALOG STICK BUTTON INPUTS
    [Header("ANALOG STICK BUTTON LEFT")]
    public bool analogStickButtonLeftInputPressed; public bool analogStickButtonLeftInputHeld; public bool analogStickButtonLeftInputReleased; InputAction analogStickButtonLeftInputAction;
    [Header("ANALOG STICK BUTTON RIGHT")]
    public bool analogStickButtonRightInputPressed; public bool analogStickButtonRightInputHeld; public bool analogStickButtonRightInputReleased; InputAction analogStickButtonRightInputAction;
    // D PAD BUTTON INPUTS
    [Header("D PAD BUTTON DOWN")]
    public bool dPadDownInputPressed; public bool dPadDownInputHeld; public bool dPadDownInputReleased; InputAction dPadDownInputAction;
    [Header("D PAD BUTTON UP")]
    public bool dPadUpInputPressed; public bool dPadUpInputHeld; public bool dPadUpInputReleased; InputAction dPadUpInputAction;
    [Header("D PAD BUTTON LEFT")]
    public bool dPadLeftInputPressed; public bool dPadLeftInputHeld; public bool dPadLeftInputReleased; InputAction dPadLeftInputAction;
    [Header("D PAD BUTTON RIGHT")]
    public bool dPadRightInputPressed; public bool dPadRightInputHeld; public bool dPadRightInputReleased; InputAction dPadRightInputAction;
    [Header("WASD INPUT")]
    public Vector2 WASDInputVector; public bool WASDInputActive; InputAction WASDInputAction;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        _dev = RyanMethod.GetComponentFromGameObject<DevScript>(RyanMethod.FindGameObjectWithString("DEV"));
        _gameState = RyanMethod.GetComponentFromGameObject<GameStateCollectorScript>(RyanMethod.FindGameObjectWithString("GAME"));
        _preferences = RyanMethod.GetComponentFromGameObject<PreferencesManagerScript>(RyanMethod.FindGameObjectWithString("PREFERENCES"));
        // ASSIGN playerControls AS A NEW PlayerControls
        playerinputActions = new PlayerInputActions();
        playerinputActions.Enable(); //this can be used to switch between action maps???
        SetInputActions();
    }

    void SetInputActions()
    {
        var inputAction = playerinputActions.FirstPersonDefaultActionMap;
        debugInputAction = inputAction.DebugInputAction;
        pauseInputAction = inputAction.PauseInputAction;
        analogStickLeftInputAction = inputAction.AnalogStickLeftInputAction;
        analogStickRightInputAction = inputAction.AnalogStickRightInputAction;
        mouseMovementInputAction = inputAction.MouseMovementInputAction;
        mouseClickLeftInputAction = inputAction.MouseClickLeftInputAction;
        mouseClickRightInputAction = inputAction.MouseClickRightInputAction;
        mouseClickMiddleInputAction = inputAction.MouseClickMiddleInputAction;
        mouseScrollInputAction = inputAction.MouseScrollInputAction;
        faceButtonSouthInputAction = inputAction.FaceButtonSouthInputAction;
        faceButtonNorthInputAction = inputAction.FaceButtonNorthInputAction;
        faceButtonWestInputAction = inputAction.FaceButtonWestInputAction;
        faceButtonEastInputAction = inputAction.FaceButtonEastInputAction;
        shoulderButtonLeftInputAction = inputAction.ShoulderButtonLeftInputAction;
        shoulderButtonRightInputAction = inputAction.ShoulderButtonRightInputAction;
        triggerLeftInputAction = inputAction.TriggerLeftInputAction;
        triggerRightInputAction = inputAction.TriggerRightInputAction;
        analogStickButtonLeftInputAction = inputAction.AnalogStickButtonLeftInputAction;
        analogStickButtonRightInputAction = inputAction.AnalogStickButtonRightInputAction;
        dPadDownInputAction = inputAction.DPadDownInputAction;
        dPadUpInputAction = inputAction.DPadUpInputAction;
        dPadLeftInputAction = inputAction.DPadLeftInputAction;
        dPadRightInputAction = inputAction.DPadRightInputAction;
        WASDInputAction = inputAction.WASDInputAction;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        MakeInputNamesArrays();
        MakeInputValuesArrays();
    }

    void MakeInputNamesArrays()
    {
        boolInputNameArray = new string[57]
        {
            "mouseClickLeftInputPressed", "mouseClickLeftInputReleased", "mouseClickLeftInputHeld",
            "mouseClickRightInputPressed", "mouseClickRightInputReleased", "mouseClickRightInputHeld",
            "mouseClickMiddleInputPressed", "mouseClickMiddleInputReleased", "mouseClickMiddleInputHeld",
            //
            "debugInputPressed", "debugInputReleased", "debugInputHeld",
            "pauseInputPressed", "pauseInputReleased", "pauseInputHeld",
            //
            "faceButtonSouthInputPressed", "faceButtonSouthInputReleased", "faceButtonSouthInputHeld",
            "faceButtonNorthInputPressed", "faceButtonNorthInputReleased", "faceButtonNorthInputHeld",
            "faceButtonWestInputPressed", "faceButtonWestInputReleased", "faceButtonWestInputHeld",
            "faceButtonEastInputPressed", "faceButtonEastInputReleased", "faceButtonEastInputHeld",
            //
            "shoulderButtonLeftInputPressed", "shoulderButtonLeftInputReleased", "shoulderButtonLeftInputHeld",
            "shoulderButtonRightInputPressed", "shoulderButtonRightInputReleased", "shoulderButtonRightInputHeld",
            //
            "triggerLeftInputPressed", "triggerLeftInputReleased", "triggerLeftInputHeld",
            "triggerRightInputPressed", "triggerRightInputReleased", "triggerRightInputHeld",
            //
            "analogStickButtonLeftInputPressed", "analogStickButtonLeftInputReleased", "analogStickButtonLeftInputHeld",
            "analogStickButtonRightInputPressed", "analogStickButtonRightInputReleased", "analogStickButtonRightInputHeld",
            //
            "dPadButtonDownInputPressed", "dPadButtonDownInputReleased", "dPadButtonDownInputHeld",
            "dPadButtonUpInputPressed", "dPadButtonUpInputReleased", "dPadButtonUpInputHeld",
            "dPadButtonLeftInputPressed", "dPadButtonLeftInputReleased", "dPadButtonLeftInputHeld",
            "dPadButtonRightInputPressed", "dPadButtonRightInputReleased", "dPadButtonRightInputHeld",
        };

        vectorInputNameArray = new string[4]
        {
            "analogStickLeft", "analogStickRight",
            "mouseMovement", "WASDInputVector",
        };
    }

    void MakeInputValuesArrays()
    {
        inputBoolsCurrentArray = new bool[57]
        {
            mouseClickLeftInputPressed, mouseClickLeftInputReleased, mouseClickLeftInputHeld,
            mouseClickRightInputPressed, mouseClickRightInputReleased, mouseClickRightInputHeld,
            mouseClickMiddleInputPressed, mouseClickMiddleInputReleased, mouseClickMiddleInputHeld,
            //
            debugInputPressed, debugInputReleased, debugInputHeld,
            pauseInputPressed, pauseInputReleased, pauseInputHeld,
            //
            faceButtonSouthInputPressed, faceButtonSouthInputReleased, faceButtonSouthInputHeld,
            faceButtonNorthInputPressed, faceButtonNorthInputReleased, faceButtonNorthInputHeld,
            faceButtonWestInputPressed, faceButtonWestInputReleased, faceButtonWestInputHeld,
            faceButtonEastInputPressed, faceButtonEastInputReleased, faceButtonEastInputHeld,
            //
            shoulderButtonLeftInputPressed, shoulderButtonLeftInputReleased, shoulderButtonLeftInputHeld,
            shoulderButtonRightInputPressed, shoulderButtonRightInputReleased, shoulderButtonRightInputHeld,
            //
            triggerLeftInputPressed, triggerLeftInputReleased, triggerLeftInputHeld,
            triggerRightInputPressed, triggerRightInputReleased, triggerRightInputHeld,
            //
            analogStickButtonLeftInputPressed, analogStickButtonLeftInputReleased, analogStickButtonLeftInputHeld,
            analogStickButtonRightInputPressed, analogStickButtonRightInputReleased, analogStickButtonRightInputHeld,
            //
            dPadLeftInputPressed, dPadLeftInputReleased, dPadLeftInputHeld,
            dPadRightInputPressed, dPadRightInputReleased, dPadRightInputHeld,
            dPadDownInputPressed, dPadDownInputReleased, dPadDownInputHeld,
            dPadUpInputPressed, dPadUpInputReleased, dPadUpInputHeld
        };

        inputVectorsCurrentArray = new Vector2[]
        {
            analogStickLeft, analogStickRight,
            mouseMovement, WASDInputVector,
        };
    }


    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //GamepadUsed();
        //isInputting = false;
        MakeInputMethodsArrays();
        CheckForInputs();
        /*if (isInputting)*/ GamepadUsed();
        //DisplayDebugLog(); // uncomment if you want all your inputs to show up on Console
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        //GamepadUsed();
        //MakeInputMethodsArrays();
        //CheckForInputs();
        //DisplayDebugLog(); // uncomment if you want all your inputs to show up on Console
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool CanInput()
    {
        return _gameState.canInput;
    }

    void MakeInputMethodsArrays()
    {
        inputBoolMethodArray = new bool[57]
        {
            MouseClickLeftInputPressed(), MouseClickLeftInputReleased(), MouseClickLeftInputHeld(),
            MouseClickRightInputPressed(), MouseClickRightInputReleased(), MouseClickRightInputHeld(),
            MouseClickMiddleInputPressed(), MouseClickMiddleInputReleased(), MouseClickMiddleInputHeld(),
            //
            DebugInputPressed(), DebugInputReleased(), DebugInputHeld(),
            PauseInputPressed(), PauseInputReleased(), PauseInputHeld(),
            //
            FaceButtonSouthInputPressed(), FaceButtonSouthInputReleased(), FaceButtonSouthInputHeld(),
            FaceButtonNorthInputPressed(), FaceButtonNorthInputReleased(), FaceButtonNorthInputHeld(),
            FaceButtonWestInputPressed(), FaceButtonWestInputReleased(), FaceButtonWestInputHeld(),
            FaceButtonEastInputPressed(), FaceButtonEastInputReleased(), FaceButtonEastInputHeld(), 
            //
            ShoulderButtonLeftInputPressed(), ShoulderButtonLeftInputReleased(), ShoulderButtonLeftInputHeld(),
            ShoulderButtonRightInputPressed(), ShoulderButtonRightInputReleased(), ShoulderButtonRightInputHeld(), 
            //
            TriggerLeftInputPressed(), TriggerLeftInputReleased(), TriggerLeftInputHeld(),
            TriggerRightInputPressed(), TriggerRightInputReleased(), TriggerRightInputHeld(), 
            //
            AnalogStickButtonLeftInputPressed(), AnalogStickButtonLeftInputReleased(), AnalogStickButtonLeftInputHeld(),
            AnalogStickButtonRightInputPressed(), AnalogStickButtonRightInputReleased(), AnalogStickButtonRightInputHeld(), 
            //
            DPadLeftInputPressed(), DPadLeftInputReleased(), DPadLeftInputHeld(),
            DPadRightInputPressed(), DPadRightInputReleased(), DPadRightInputHeld(),
            DPadDownInputPressed(), DPadDownInputReleased(), DPadDownInputHeld(),
            DPadUpInputPressed(), DPadUpInputReleased(), DPadUpInputHeld()
        };

        inputVectorMethodArray = new Vector2[3]
        {
            AnalogStickLeftInput(), AnalogStickRightInput(),
            MouseMovementInput(),
        };
    }

    void CheckForInputs()
    {
        foreach (bool arrayItem in inputBoolsCurrentArray)
        {
            int i = Array.IndexOf(inputBoolsCurrentArray, arrayItem);
            inputBoolsCurrentArray[i] = inputBoolMethodArray[i];
            //if (inputBoolsCurrentArray[i]) isInputting = true;
        }
        foreach (Vector2 arrayItem in inputVectorsCurrentArray)
        {
            int i = Array.IndexOf(inputVectorsCurrentArray, arrayItem);
            inputVectorsCurrentArray[i] = inputVectorMethodArray[i];
            //if (inputVectorsCurrentArray[i].magnitude > 0) isInputting = true;
        }
        mouseScrollValue = MouseScrollInput();
    }

    public void DisplayDebugLog()
    {
        foreach (string s in boolInputNameArray)
        {
            int i = Array.IndexOf(boolInputNameArray, s);
            bool b = inputBoolMethodArray[i];
            if (b) Debug.LogWarning(s + ": TRUE @ frame #" + Time.frameCount);
        }
        foreach (string s in vectorInputNameArray)
        {
            int i = Array.IndexOf(vectorInputNameArray, s);
            Vector2 v = inputVectorMethodArray[i];
            if (v.magnitude > 0.25f) Debug.LogWarning(s + ": " + v + " @ frame #" + Time.frameCount);
        }
        float f = MouseScrollInput();
        if (Mathf.Abs(f) > 0) Debug.LogWarning("mouseScroll" + ": " + f);
    }

    #region ANALOG STICK INPUT
    public Vector2 AnalogStickLeftInput()
    {
        //playerinputActions.FirstPersonMovementUnlatched.AnalogStickLeftInputAction.performed += AnalogStickLeftInputActive;
        analogStickLeft = analogStickLeftInputAction.ReadValue<Vector2>();
        if (analogStickLeft.magnitude > 1) analogStickLeft.Normalize();
        analogStickLeftMagnitude = analogStickLeft.magnitude;
        analogStickLeftInputActive = (analogStickLeftMagnitude > 0);
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (analogStickLeftInputActive) GetInputDeviceCurrentName(analogStickLeftInputAction);
        return analogStickLeft;
    }
    //public void AnalogStickLeftInputActive(InputAction.CallbackContext context)
    //{
    //GetInputDevice(context);
    //}
    public Vector2 AnalogStickRightInput()
    {
        //playerinputActions.FirstPersonMovementUnlatched.AnalogStickRightInputAction.performed += AnalogStickRightInputActive;
        analogStickRight = analogStickRightInputAction.ReadValue<Vector2>();
        // NORMALIZE, IF NECESSARY
        if (analogStickRight.magnitude > 1) analogStickRight.Normalize();
        // ACCOUNT FOR INVERSION
        if (_preferences != null) if(_preferences.cameraInversionHorizontalPreference is PreferencesManagerScript.CameraInversionPreference.INVERTED) analogStickRight *= new Vector2(-1, 1);
        if (_preferences != null) if (_preferences.cameraInversionVerticalPreference is PreferencesManagerScript.CameraInversionPreference.INVERTED) analogStickRight *= new Vector2(1, -1);
        // ACCOUNT FOR PLAYER PREFERRED SENSITIVITY
        analogStickRight = new Vector2(analogStickRight.x * _preferences.cameraSensitivityHorizontalPreference, analogStickRight.y * _preferences.cameraSensitivityVerticalPreference) / 100; // 100 is default amount
        analogStickRightMagnitude = analogStickRight.magnitude;
        analogStickRightInputActive = (analogStickRightMagnitude > 0);
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (analogStickRightInputActive) GetInputDeviceCurrentName(analogStickRightInputAction);
        return analogStickRight;
    }
    //public void AnalogStickRightInputActive(InputAction.CallbackContext context)
    //{
    //GetInputDevice(context);
    //}
    #endregion

    #region MOUSE INPUT
    public Vector2 MouseMovementInput()
    {
        if (_dev != null) if (_dev.disableMouseInput) return Vector2.zero;
        mouseMovement = mouseMovementInputAction.ReadValue<Vector2>();
        // ACCOUNT FOR INVERSION
        if (_preferences.cameraInversionHorizontalPreference is PreferencesManagerScript.CameraInversionPreference.INVERTED) mouseMovement *= new Vector2(-1, 1);
        if (_preferences.cameraInversionVerticalPreference is PreferencesManagerScript.CameraInversionPreference.INVERTED) mouseMovement *= new Vector2(1, -1);
        // ACCOUNT FOR DEFAULT SENSITIVITY
        mouseMovement /= 10;
        // ACCOUNT FOR PLAYER PREFERRED SENSITIVITY
        mouseMovement = new Vector2(mouseMovement.x * _preferences.cameraSensitivityHorizontalPreference, mouseMovement.y * _preferences.cameraSensitivityVerticalPreference) / 100; // 100 is default amount
        mouseMovementMagnitude = mouseMovement.magnitude;
        mouseMovementInputActive = (mouseMovementMagnitude > 0);
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (mouseMovementInputActive) GetInputDeviceCurrentName(mouseMovementInputAction);
        return mouseMovement;
    }
    public float MouseScrollInput()
    {
        if (_dev != null) if (_dev.disableMouseInput) return 0;
        mouseScrollInputAction.ReadValue<float>();
        mouseScrollActive = (Mathf.Abs(mouseScrollValue) > 0);
        //mouseScrollValue = Mouse.current.scroll.ReadValue().y;
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (mouseScrollActive) GetInputDeviceCurrentName(mouseScrollInputAction);
        return mouseScrollValue;
    }
    #endregion

    #region WASD INPUT
    public Vector2 WASDInput()
    {
        WASDInputVector = WASDInputAction.ReadValue<Vector2>();
        WASDInputActive = (WASDInputVector.magnitude > 0);
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (WASDInputActive)
        {
            //isInputting = true;
            GetInputDeviceCurrentName(WASDInputAction);
        }
        return WASDInputVector;
    }   
    #endregion

    #region "PRESSED" INPUT
    bool CheckIfButtonPressed(InputAction inputActionToCheck, ref bool inputPressed, ref bool inputHeld)
    {
        inputPressed = (inputActionToCheck.inProgress && !inputHeld);
        //if (inputPressed) isInputting = true;
        return inputPressed;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool DebugInputPressed()
    {
        return CheckIfButtonPressed(debugInputAction, ref debugInputPressed, ref debugInputHeld);
    }
    public bool PauseInputPressed()
    {
        return CheckIfButtonPressed(pauseInputAction, ref pauseInputPressed, ref pauseInputHeld);
    }
    public bool MouseClickLeftInputPressed()
    {
        if (_dev != null) if(_dev.disableMouseInput) return false;
        return CheckIfButtonPressed(mouseClickLeftInputAction, ref mouseClickLeftInputPressed, ref mouseClickLeftInputHeld);
    }
    public bool MouseClickRightInputPressed()
    {
        if (_dev != null) if (_dev.disableMouseInput) return false;
        return CheckIfButtonPressed(mouseClickRightInputAction, ref mouseClickRightInputPressed, ref mouseClickRightInputHeld);
    }
    public bool MouseClickMiddleInputPressed()
    {
        if (_dev != null) if (_dev.disableMouseInput) return false;
        return CheckIfButtonPressed(mouseClickMiddleInputAction, ref mouseClickMiddleInputPressed, ref mouseClickMiddleInputHeld);
    }
    public bool FaceButtonSouthInputPressed()
    {
        return CheckIfButtonPressed(faceButtonSouthInputAction, ref faceButtonSouthInputPressed, ref faceButtonSouthInputHeld);
    }
    public bool FaceButtonNorthInputPressed()
    {
        return CheckIfButtonPressed(faceButtonNorthInputAction, ref faceButtonNorthInputPressed, ref faceButtonNorthInputHeld);
    }
    public bool FaceButtonWestInputPressed()
    {
        return CheckIfButtonPressed(faceButtonWestInputAction, ref faceButtonWestInputPressed, ref faceButtonWestInputHeld);
    }
    public bool FaceButtonEastInputPressed()
    {
        return CheckIfButtonPressed(faceButtonEastInputAction, ref faceButtonEastInputPressed, ref faceButtonEastInputHeld);
    }
    public bool DPadUpInputPressed()
    {
        return CheckIfButtonPressed(dPadUpInputAction, ref dPadUpInputPressed, ref dPadUpInputHeld);
    }
    public bool DPadDownInputPressed()
    {
        return CheckIfButtonPressed(dPadDownInputAction, ref dPadDownInputPressed, ref dPadDownInputHeld);
    }
    public bool DPadLeftInputPressed()
    {
        return CheckIfButtonPressed(dPadLeftInputAction, ref dPadLeftInputPressed, ref dPadLeftInputHeld);
    }
    public bool DPadRightInputPressed()
    {
        return CheckIfButtonPressed(dPadRightInputAction, ref dPadRightInputPressed, ref dPadRightInputHeld);
    }
    public bool ShoulderButtonLeftInputPressed()
    {
        return CheckIfButtonPressed(shoulderButtonLeftInputAction, ref shoulderButtonLeftInputPressed, ref shoulderButtonLeftInputHeld);
    }
    public bool ShoulderButtonRightInputPressed()
    {
        return CheckIfButtonPressed(shoulderButtonRightInputAction, ref shoulderButtonRightInputPressed, ref shoulderButtonRightInputHeld);
    }
    public bool TriggerLeftInputPressed()
    {
        return CheckIfButtonPressed(triggerLeftInputAction, ref triggerLeftInputPressed, ref triggerLeftInputHeld);
    }
    public bool TriggerRightInputPressed()
    {
        return CheckIfButtonPressed(triggerRightInputAction, ref triggerRightInputPressed, ref triggerRightInputHeld);
    }
    public bool AnalogStickButtonLeftInputPressed()
    {
        return CheckIfButtonPressed(analogStickButtonLeftInputAction, ref analogStickButtonLeftInputPressed, ref analogStickButtonLeftInputHeld);
    }
    public bool AnalogStickButtonRightInputPressed()
    {
        return CheckIfButtonPressed(analogStickButtonRightInputAction, ref analogStickButtonRightInputPressed, ref analogStickButtonRightInputHeld);
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region "HELD" INPUT
    bool CheckIfButtonHeld(InputAction inputActionToCheck, out bool inputHeld)
    {
        inputHeld = inputActionToCheck.IsPressed();
        // ALLOW GET INPUT DEVICE METHOD TO INTERPRET INPUT DEVICE TYPE
        if (inputHeld)
        {
            GetInputDeviceCurrentName(inputActionToCheck);
            //isInputting = true;
        }
        return inputHeld;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool DebugInputHeld()
    {
        return CheckIfButtonHeld(debugInputAction, out debugInputHeld);
    }
    public bool PauseInputHeld()
    {
        return CheckIfButtonHeld(pauseInputAction, out pauseInputHeld);
    }
    public bool FaceButtonSouthInputHeld()
    {
        return CheckIfButtonHeld(faceButtonSouthInputAction, out faceButtonSouthInputHeld);
    }
    public bool FaceButtonNorthInputHeld()
    {
        return CheckIfButtonHeld(faceButtonNorthInputAction, out faceButtonNorthInputHeld);
    }
    public bool FaceButtonWestInputHeld()
    {
        return CheckIfButtonHeld(faceButtonWestInputAction, out faceButtonWestInputHeld);
    }
    public bool FaceButtonEastInputHeld()
    {
        return CheckIfButtonHeld(faceButtonEastInputAction, out faceButtonEastInputHeld);
    }
    public bool ShoulderButtonLeftInputHeld()
    {
        return CheckIfButtonHeld(shoulderButtonLeftInputAction, out shoulderButtonLeftInputHeld);
    }
    public bool ShoulderButtonRightInputHeld()
    {
        return CheckIfButtonHeld(shoulderButtonRightInputAction, out shoulderButtonRightInputHeld);
    }
    public bool TriggerLeftInputHeld()
    {
        return CheckIfButtonHeld(triggerLeftInputAction, out triggerLeftInputHeld);
    }
    public bool TriggerRightInputHeld()
    {
        return CheckIfButtonHeld(triggerRightInputAction, out triggerRightInputHeld);
    }
    public bool AnalogStickButtonLeftInputHeld()
    {
        return CheckIfButtonHeld(analogStickButtonLeftInputAction, out analogStickButtonLeftInputHeld);
    }
    public bool AnalogStickButtonRightInputHeld()
    {
        return CheckIfButtonHeld(analogStickButtonRightInputAction, out analogStickButtonRightInputHeld);
    }
    public bool DPadLeftInputHeld()
    {
        return CheckIfButtonHeld(dPadLeftInputAction, out dPadLeftInputHeld);
    }
    public bool DPadRightInputHeld()
    {
        return CheckIfButtonHeld(dPadRightInputAction, out dPadRightInputHeld);
    }
    public bool DPadDownInputHeld()
    {
        return CheckIfButtonHeld(dPadDownInputAction, out dPadDownInputHeld);
    }
    public bool DPadUpInputHeld()
    {
        return CheckIfButtonHeld(dPadUpInputAction, out dPadUpInputHeld);
    }
    public bool MouseClickLeftInputHeld()
    {
        return CheckIfButtonHeld(mouseClickLeftInputAction, out mouseClickLeftInputHeld);
    }
    public bool MouseClickRightInputHeld()
    {
        return CheckIfButtonHeld(mouseClickRightInputAction, out mouseClickRightInputHeld);
    }
    public bool MouseClickMiddleInputHeld()
    {
        return CheckIfButtonHeld(mouseClickMiddleInputAction, out mouseClickMiddleInputHeld);
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region "RELEASED" INPUT

    bool CheckIfButtonReleased(InputAction inputActionToCheck, ref bool inputReleased, ref bool inputHeld)
    {
        inputReleased = (!inputActionToCheck.inProgress && inputHeld);
        //if (inputReleased) isInputting = true;
        return inputReleased;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool DebugInputReleased()
    {
        return CheckIfButtonReleased(debugInputAction, ref debugInputReleased, ref debugInputHeld);
    }
    public bool PauseInputReleased()
    {
        return CheckIfButtonReleased(pauseInputAction, ref pauseInputReleased, ref pauseInputHeld);
    }
    public bool MouseClickLeftInputReleased()
    {
        return CheckIfButtonReleased(mouseClickLeftInputAction, ref mouseClickLeftInputReleased, ref mouseClickLeftInputHeld);
    }
    public bool MouseClickRightInputReleased()
    {
        return CheckIfButtonReleased(mouseClickRightInputAction, ref mouseClickRightInputReleased, ref mouseClickRightInputHeld);
    }
    public bool MouseClickMiddleInputReleased()
    {
        return CheckIfButtonReleased(mouseClickMiddleInputAction, ref mouseClickMiddleInputReleased, ref mouseClickMiddleInputHeld);
    }
    public bool FaceButtonSouthInputReleased()
    {
        return CheckIfButtonReleased(faceButtonSouthInputAction, ref faceButtonSouthInputReleased, ref faceButtonSouthInputHeld);
    }
    public bool FaceButtonNorthInputReleased()
    {
        return CheckIfButtonReleased(faceButtonNorthInputAction, ref faceButtonNorthInputReleased, ref faceButtonNorthInputHeld);
    }
    public bool FaceButtonWestInputReleased()
    {
        return CheckIfButtonReleased(faceButtonWestInputAction, ref faceButtonWestInputReleased, ref faceButtonWestInputHeld);
    }
    public bool FaceButtonEastInputReleased()
    {
        return CheckIfButtonReleased(faceButtonEastInputAction, ref faceButtonEastInputReleased, ref faceButtonEastInputHeld);
    }
    public bool DPadUpInputReleased()
    {
        return CheckIfButtonReleased(dPadUpInputAction, ref dPadUpInputReleased, ref dPadUpInputHeld);
    }
    public bool DPadDownInputReleased()
    {
        return CheckIfButtonReleased(dPadDownInputAction, ref dPadDownInputReleased, ref dPadDownInputHeld);
    }
    public bool DPadLeftInputReleased()
    {
        return CheckIfButtonReleased(dPadLeftInputAction, ref dPadLeftInputReleased, ref dPadLeftInputHeld);
    }
    public bool DPadRightInputReleased()
    {
        return CheckIfButtonReleased(dPadRightInputAction, ref dPadRightInputReleased, ref dPadRightInputHeld);
    }
    public bool ShoulderButtonLeftInputReleased()
    {
        return CheckIfButtonReleased(shoulderButtonLeftInputAction, ref shoulderButtonLeftInputReleased, ref shoulderButtonLeftInputHeld);
    }
    public bool ShoulderButtonRightInputReleased()
    {
        return CheckIfButtonReleased(shoulderButtonRightInputAction, ref shoulderButtonRightInputReleased, ref shoulderButtonRightInputHeld);
    }
    public bool TriggerLeftInputReleased()
    {
        return CheckIfButtonReleased(triggerLeftInputAction, ref triggerLeftInputReleased, ref triggerLeftInputHeld);
    }
    public bool TriggerRightInputReleased()
    {
        return CheckIfButtonReleased(triggerRightInputAction, ref triggerRightInputReleased, ref triggerRightInputHeld);
    }
    public bool AnalogStickButtonLeftInputReleased()
    {
        return CheckIfButtonReleased(analogStickButtonLeftInputAction, ref analogStickButtonLeftInputReleased, ref analogStickButtonLeftInputHeld);
    }
    public bool AnalogStickButtonRightInputReleased()
    {
        return CheckIfButtonReleased(analogStickButtonRightInputAction, ref analogStickButtonRightInputReleased, ref analogStickButtonRightInputHeld);
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region CHECK INPUT SCHEME
    public bool GamepadUsed()
    {
        gamepadUsed = (inputDeviceTypeCurrent is not InputDeviceType.PC);
        return gamepadUsed;
    }

    void GetInputDeviceCurrentName(InputAction.CallbackContext context)
    {
        inputDeviceTypePrevious = inputDeviceTypeCurrent;
        inputDeviceTypeCurrent = GetCurrentInputDeviceType(context.action.activeControl.device);
        inputDeviceJustChanged = (inputDeviceTypePrevious != inputDeviceTypeCurrent);
    }

    void GetInputDeviceCurrentName(InputAction inputActionToCheck)
    {
        //Debug.Log($"GetInputDeviceCurrentName({inputActionToCheck})");
        inputDeviceTypePrevious = inputDeviceTypeCurrent;
        inputDeviceTypeCurrent = GetCurrentInputDeviceType(inputActionToCheck.activeControl.device);
        inputDeviceJustChanged = (inputDeviceTypePrevious != inputDeviceTypeCurrent);
    }

    InputDeviceType GetCurrentInputDeviceType(InputDevice inputDeviceCurrent)
    {
        //Debug.Log($"GetCurrentInputDeviceType({inputDeviceCurrent})");
        if (inputDeviceCurrent is XInputController /*|| inputDeviceCurrent is XInputControllerWindows*/) return InputDeviceType.Xbone;
        else if (/*inputDeviceCurrent is Dualshock ||*/ inputDeviceCurrent is DualShockGamepad) return InputDeviceType.Playstation;
        else if (/*inputDeviceCurrent is Dualshock ||*/ inputDeviceCurrent is DualSenseGamepadHID) return InputDeviceType.Playstation;
        else if (inputDeviceCurrent is Gamepad /*|| inputDeviceCurrent is DualSenseGamepadHID*/) return InputDeviceType.Gamepad;
        else return InputDeviceType.PC;
    }
    #endregion
}