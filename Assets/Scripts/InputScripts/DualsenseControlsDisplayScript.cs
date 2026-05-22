using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class DualsenseControlsDisplayScript : RyanBehaviour
{
    public GameObject Square;
    public GameObject X;
    public GameObject Circle;
    public GameObject Triangle;
    public GameObject L1;
    public GameObject R1;
    public GameObject L2;
    public GameObject R2;
    public GameObject R3;
    public GameObject L3;
    public GameObject Share;
    public GameObject Options;
    public GameObject Touchpad;
    public GameObject Up;
    public GameObject Down;
    public GameObject Left;
    public GameObject Right;
    public GameObject Home;
    public GameObject L2Unpressed;
    public GameObject R2Unpressed;
    private GameObject[] Buttons;
    public Vector2 AnalogStickLeftInputVector;
    public Vector2 AnalogStickRightInputVector;
    public GameObject LeftAnalogStickPosition;
    public GameObject RightAnalogStickPosition;
    public AnimationCurve transparencyCurve;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        GameObject leftAnalogStick = transform.Find("LeftAnalogStick").gameObject;
        GameObject rightAnalogStick = transform.Find("RightAnalogStick").gameObject;
        Square = transform.Find("Square").gameObject;
        X = transform.Find("X").gameObject;
        Circle = transform.Find("Circle").gameObject;
        Triangle = transform.Find("Triangle").gameObject;
        L1 = transform.Find("L1").gameObject;
        R1 = transform.Find("R1").gameObject;
        L2 = transform.Find("L2").gameObject;
        R2 = transform.Find("R2").gameObject;
        R3 = rightAnalogStick.transform.Find("R3").gameObject;
        L3 = leftAnalogStick.transform.Find("L3").gameObject;
        Share = transform.Find("Share").gameObject;
        Options = transform.Find("Options").gameObject;
        Touchpad = transform.Find("Touchpad").gameObject;
        Up = transform.Find("Up").gameObject;
        Down = transform.Find("Down").gameObject;
        Left = transform.Find("Left").gameObject;
        Right = transform.Find("Right").gameObject;
        Home = transform.Find("Home").gameObject;
        L2Unpressed = transform.Find("L2Unpressed").gameObject;
        R2Unpressed = transform.Find("R2Unpressed").gameObject;
        LeftAnalogStickPosition = leftAnalogStick.transform.Find("LeftAnalogStickPosition").gameObject;
        RightAnalogStickPosition = rightAnalogStick.transform.Find("RightAnalogStickPosition").gameObject;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        Buttons = new GameObject[18];
        Buttons[1] = Square;
        Buttons[0] = X;
        Buttons[3] = Circle;
        Buttons[2] = Triangle;
        Buttons[4] = L1;
        Buttons[5] = R1;
        Buttons[6] = L2;
        Buttons[7] = R2;
        Buttons[8] = Share;
        Buttons[9] = Options;
        Buttons[10] = L3;
        Buttons[11] = R3;
        Buttons[12] = Home;
        Buttons[13] = Touchpad;
        Buttons[14] = Up;
        Buttons[15] = Down;
        Buttons[16] = Left;
        Buttons[17] = Right;
        HideAllButtons();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //PS5 controller buttons
        ButtonInput(_input.faceButtonWestInputHeld, Square);
        ButtonInput(_input.faceButtonSouthInputHeld, X);
        ButtonInput(_input.faceButtonEastInputHeld, Circle);
        ButtonInput(_input.faceButtonNorthInputHeld, Triangle);
        ButtonInput(_input.shoulderButtonLeftInputHeld, L1);
        ButtonInput(_input.shoulderButtonRightInputHeld, R1);
        ButtonInput(_input.triggerLeftInputHeld, L2);
        ButtonInput(_input.triggerRightInputHeld, R2);
        ButtonInput(_input.debugInputHeld, Share);
        ButtonInput(_input.pauseInputHeld, Options);
        ButtonInput(_input.analogStickButtonLeftInputHeld, L3);
        ButtonInput(_input.analogStickButtonRightInputHeld, R3);
        //ButtonInput(_input., Home);
        //ButtonInput(_input., Touchpad);
        ButtonInput(_input.triggerLeftInputHeld, L2);
        ButtonInput(_input.triggerRightInputHeld, R2);
        ButtonInput(_input.dPadLeftInputHeld, Left);
        ButtonInput(_input.dPadRightInputHeld, Right);
        ButtonInput(_input.dPadUpInputHeld, Up);
        ButtonInput(_input.dPadDownInputHeld, Down);
        MoveJoystickDot(LeftAnalogStickPosition, _input.analogStickLeft);
        MoveJoystickDot(RightAnalogStickPosition, _input.analogStickRight);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void MoveJoystickDot(GameObject dotObject, Vector2 position)
    {
        if (position.magnitude != 0) ShowButton(dotObject);
        else HideButton(dotObject);
        dotObject.transform.localPosition = position * 5;
    }

    void ButtonInput(bool b, GameObject button)
    {
        if (b) ShowButton(button);
        else HideButton(button);
    }

    void AxisInput(float axisValue, GameObject button, float onValue)
    {
        if (axisValue == onValue) ShowButton(button);
        else HideButton(button);
    }

    void TriggerInput(float axisValue, GameObject button, float onValue)
    {
        if (axisValue >= onValue)
        {
            ShowButton(button);
            float transparency = transparencyCurve.Evaluate(axisValue);
            Color color = button.GetComponent<Image>().color;
            button.GetComponent<Image>().color = new Color(color.r, color.g, color.b, transparency);
        }
        else HideButton(button);
    }

    void ShowButton(GameObject buttonObject)
    {
        buttonObject.SetActive(true);
    }

    void HideButton(GameObject buttonObject)
    {
        buttonObject.SetActive(false);
    }

    void HideAllButtons()
    {
        foreach (GameObject button in Buttons) HideButton(button);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void DebugLog(string s)
    {
        Debug.Log("'" + s + "' is pressed");
    }
}