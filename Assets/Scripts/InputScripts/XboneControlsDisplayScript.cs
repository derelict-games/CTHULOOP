using UnityEngine;
using UnityEngine.UI;

public class XboneControlsDisplayScript : RyanBehaviour
{
    public GameObject A;
    public GameObject B;
    public GameObject X;
    public GameObject Y;
    public GameObject LB;
    public GameObject RB;
    public GameObject View;
    public GameObject Menu;
    public GameObject LS;
    public GameObject RS;
    public GameObject Left;
    public GameObject Right; 
    public GameObject Up;
    public GameObject Down;
    public GameObject LTUnpressed;
    public GameObject LT;
    public GameObject RTUnpressed;
    public GameObject RT;
    public GameObject[] Buttons;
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
        GameObject leftAnalogStick = transform.Find("LeftAnalogStick").gameObject;
        GameObject rightAnalogStick = transform.Find("RightAnalogStick").gameObject;
        A = transform.Find("A").gameObject;
        B = transform.Find("B").gameObject;
        X = transform.Find("X").gameObject;
        Y = transform.Find("Y").gameObject;
        LB = transform.Find("LB").gameObject;
        RB = transform.Find("RB").gameObject;
        View = transform.Find("View").gameObject;
        Menu = transform.Find("Menu").gameObject;
        LS = leftAnalogStick.transform.Find("LS").gameObject;
        RS = rightAnalogStick.transform.Find("RS").gameObject;
        Left = transform.Find("Left").gameObject;
        Right = transform.Find("Right").gameObject;
        Up = transform.Find("Up").gameObject;
        Down = transform.Find("Down").gameObject;
        LTUnpressed = transform.Find("LTUnpressed").gameObject;
        LT = transform.Find("LT").gameObject;
        RTUnpressed = transform.Find("RTUnpressed").gameObject;
        RT = transform.Find("RT").gameObject;
        LeftAnalogStickPosition = leftAnalogStick.transform.Find("LeftAnalogStickPosition").gameObject;
        RightAnalogStickPosition = rightAnalogStick.transform.Find("RightAnalogStickPosition").gameObject;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        Buttons = new GameObject[16];
        Buttons[0]  = A;
        Buttons[1]  = B;
        Buttons[2]  = X;
        Buttons[3]  = Y;
        Buttons[4]  = LB;
        Buttons[5]  = RB;
        Buttons[6]  = View;
        //Buttons[6]  = null;
        Buttons[7]  = Menu;
        Buttons[8]  = LS;
        Buttons[9]  = RS;
        Buttons[10] = Up;
        Buttons[11] = Down;
        Buttons[12] = Left;
        Buttons[13] = Right;
        Buttons[14] = LT;
        Buttons[15] = RT;
        HideAllButtons();
        ShowButton(LTUnpressed);
        ShowButton(RTUnpressed);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //XBONE controller buttons
        ButtonInput(_input.faceButtonSouthInputHeld, A);
        ButtonInput(_input.faceButtonEastInputHeld, B);
        ButtonInput(_input.faceButtonWestInputHeld, X);
        ButtonInput(_input.faceButtonNorthInputHeld, Y);
        ButtonInput(_input.shoulderButtonLeftInputHeld, LB);
        ButtonInput(_input.shoulderButtonRightInputHeld, RB);
        ButtonInput(_input.debugInputHeld, View);
        ButtonInput(_input.pauseInputHeld, Menu);
        ButtonInput(_input.analogStickButtonLeftInputHeld, LS);
        ButtonInput(_input.analogStickButtonRightInputHeld, RS);
        ButtonInput(_input.triggerLeftInputHeld, LT);
        ButtonInput(_input.triggerRightInputHeld, RT);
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
        dotObject.transform.localPosition = position * 10;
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
}