using UnityEngine;
using UnityEngine.UI;

public class MouseControlsDisplayScript : RyanBehaviour
{
    public GameObject LMB;
    public GameObject RMB;
    public GameObject ScrollWheelPress;
    public GameObject ScrollWheelUp;
    public GameObject ScrollWheelDown;
    public GameObject MouseMoveLeft;
    public GameObject MouseMoveRight;
    public GameObject MouseMoveUp;
    public GameObject MouseMoveDown;
    private GameObject[] Buttons;
    public Vector2 MouseMovementInputVector;
    public float mouseMoveLeftAlpha;
    public float mouseMoveRightAlpha;
    public float mouseMoveUpAlpha;
    public float mouseMoveDownAlpha;
    [Range(0, 0.1f)] public float fadeInSpeed; // 0.035f
    [Range(0, 0.1f)] public float fadeOutSpeed; // 0.025f

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        LMB = transform.Find("LMB").gameObject;
        RMB = transform.Find("RMB").gameObject;
        ScrollWheelPress = transform.Find("ScrollWheelPress").gameObject;
        ScrollWheelUp = transform.Find("ScrollWheelUp").gameObject;
        ScrollWheelDown = transform.Find("ScrollWheelDown").gameObject;
        MouseMoveLeft = transform.Find("MouseMoveLeft").gameObject;
        MouseMoveRight = transform.Find("MouseMoveRight").gameObject;
        MouseMoveUp = transform.Find("MouseMoveUp").gameObject;
        MouseMoveDown = transform.Find("MouseMoveDown").gameObject;
    }

    void Start()
    {
        FindAllTheThings();
        Buttons = new GameObject[9];
        Buttons[0] = RMB;
        Buttons[1] = LMB;
        Buttons[2] = ScrollWheelUp;
        Buttons[3] = ScrollWheelPress;
        Buttons[4] = ScrollWheelDown;
        Buttons[5] = MouseMoveLeft;
        Buttons[6] = MouseMoveRight;
        Buttons[7] = MouseMoveUp;
        Buttons[8] = MouseMoveDown;
        HideAllButtons();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        ButtonInput(Input.GetMouseButton(0), LMB);
        ButtonInput(Input.GetMouseButton(1), RMB);
        ButtonInput(Input.GetMouseButton(2), ScrollWheelPress);
        ButtonInput(Input.mouseScrollDelta.y > 0, ScrollWheelUp);
        ButtonInput(Input.mouseScrollDelta.y < 0, ScrollWheelDown);
        MouseMoveInput(_input.MouseMovementInput().x, MouseMoveLeft, -1);
        MouseMoveInput(_input.MouseMovementInput().x, MouseMoveRight, 1);
        MouseMoveInput(_input.MouseMovementInput().y, MouseMoveUp, 1);
        MouseMoveInput(_input.MouseMovementInput().y, MouseMoveDown, -1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void ButtonInput(bool b, GameObject button)
    {
        if (b) ShowButton(button);
        else HideButton(button);
    }

    void MouseMoveInput(float axisValue, GameObject button, float onValue)
    {
        if (Mathf.Sign(axisValue) == Mathf.Sign(onValue) && Mathf.Abs(axisValue) > 0) MouseMoveFade(button, CalculateNewAlpha(button, fadeInSpeed));
        else MouseMoveFade(button, CalculateNewAlpha(button, -fadeOutSpeed));
    }

    void ShowButton(GameObject buttonObject)
    {
        buttonObject.SetActive(true);
    }

    void HideButton(GameObject buttonObject)
    {
        buttonObject.SetActive(false);
    }

    float CalculateNewAlpha(GameObject buttonObject, float alphaDelta)
    {
        float newAlpha;
        Color currentColor = buttonObject.GetComponent<Image>().color;
        newAlpha = Mathf.Clamp(currentColor.a + alphaDelta, 0, 0.75f);
        return newAlpha;
    }

    void MouseMoveFade(GameObject buttonObject, float newAlpha)
    {
        Color currentColor = buttonObject.GetComponent<Image>().color;
        buttonObject.GetComponent<Image>().color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
        if (currentColor.a > 0) ShowButton(buttonObject);
        else HideButton(buttonObject);
    }

    void HideAllButtons()
    {
        foreach (GameObject button in Buttons)
        {
            HideButton(button);
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void DebugLog(string s)
    {
        Debug.Log("'" + s + "' is pressed");
    }
}