using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputCollectorScript;

public class ControlsPanelScript : RyanBehaviour
{
    #region INPUT NAMES
    [Header("INPUT NAMES")]
    string[] inputNames;
    #endregion

    #region INPUT BINDINGS
    [Header("INPUT BINDINGS")]
    string[] inputBindingsPC;
    string[] inputBindingsXbone;
    string[] inputBindingsPlaystation;
    #endregion

    #region INPUT TYPE DISPLAY
    [Header("INPUT TYPE DISPLAY")]
    TextMeshProUGUI inputTypeText;
    string inputTypePromptIntro;
    #endregion

    public int inputCount = 5;
    public GameObject inputBindingsPanel;
    public List<GameObject> rowBarList;
    public GameObject[] rowBarArray;

    GameObject inputBindings;
    GameObject[] inputBindingsArray;
    TextMeshProUGUI[] inputBindingInputs;
    TextMeshProUGUI[] inputBindingActions;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        FindStuff();
        inputTypePromptIntro = "Detected Input Type: ";
        DefineInputNames();
        DefineInputBindingNames();
    }

    void FindStuff()
    {
        // PANELS
        inputBindingsPanel = RyanMethod.FindGameObjectWithString(transform, "InputBindingsPanel");
        // INPUT TYPE DISPLAY
        inputTypeText = RyanMethod.GetComponentFromGameObject<TextMeshProUGUI>(RyanMethod.FindGameObjectWithString(inputBindingsPanel.transform, "InputTypeText"));
        inputBindings = RyanMethod.FindGameObjectWithString(inputBindingsPanel.transform, "InputBindings");
        inputBindingsArray = new GameObject[inputCount];
        inputBindingInputs = new TextMeshProUGUI[inputCount];
        inputBindingActions = new TextMeshProUGUI[inputCount];
        for (int i = 0; i < inputCount; i++)
        {
            inputBindingsArray[i] = inputBindings.transform.GetChild(i).gameObject;
            inputBindingInputs[i] = inputBindingsArray[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            inputBindingActions[i] = inputBindingsArray[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        }
        RemoveUnneededRowBars();
    }

    void RemoveUnneededRowBars()
    {
        // FIND ALL ROW BARS
        rowBarArray = new GameObject[inputBindings.transform.childCount];
        for (int i = 0; i < rowBarArray.Length; i++)
        {
            // ADD THE CHILD TO THE LIST
            //rowBarList.Add(inputBindings.transform.GetChild(i).gameObject);
            // HIDE UNNEEDED ROW BARS
            //if (rowBarList.Count > inputCount) inputBindingsPanel.transform.GetChild(i).gameObject.SetActive(false);
            if (i > inputCount - 1) inputBindings.transform.GetChild(i).gameObject.SetActive(false);
        }
        // CONVERT THE LIST TO AN ARRAY
        rowBarArray = rowBarList.ToArray();
    }

    void DefineInputNames()
    {
        #region TEMPLATE
        //inputNames = new string[8];
        //inputNames[0] = "Control 0";
        //inputNames[1] = "Control 1";
        //inputNames[2] = "Control 2";
        //inputNames[3] = "Control 3";
        //inputNames[4] = "Control 4";
        //inputNames[5] = "Control 5";
        //inputNames[6] = "Control 6";
        //inputNames[7] = "Control 7";
        #endregion
        inputNames = new string[inputCount];
        inputNames[0] = "Move";
        inputNames[1] = "Camera";
        inputNames[2] = "Interact";
        inputNames[3] = "Sprint";
        inputNames[4] = "Zoom";
        //inputNames[5] = "Crouch";
        //inputNames[6] = "";
        //inputNames[7] = "";
    }

    void DefineInputBindingNames()
    {
        #region TEMPLATE
        ////PC
        //inputBindingNamesPC = new string[8];
        //inputBindingNamesPC[0] = "PC 0";
        //inputBindingNamesPC[1] = "PC 1";
        //inputBindingNamesPC[2] = "PC 2";
        //inputBindingNamesPC[3] = "PC 3";
        //inputBindingNamesPC[4] = "PC 4";
        //inputBindingNamesPC[5] = "PC 5";
        //inputBindingNamesPC[6] = "PC 6";
        //inputBindingNamesPC[7] = "PC 7";
        //// XBONE
        //inputBindingNamesXbone = new string[8];
        //inputBindingNamesPC[0] = "Xbone 0";
        //inputBindingNamesPC[1] = "Xbone 1";
        //inputBindingNamesPC[2] = "Xbone 2";
        //inputBindingNamesPC[3] = "Xbone 3";
        //inputBindingNamesPC[4] = "Xbone 4";
        //inputBindingNamesPC[5] = "Xbone 5";
        //inputBindingNamesPC[6] = "Xbone 6";
        //inputBindingNamesPC[7] = "Xbone 7";
        //// PLAYSTATION
        //inputBindingNamesPlayStation = new string[8];
        //inputBindingNamesPC[0] = "Playstation 0";
        //inputBindingNamesPC[1] = "Playstation 1";
        //inputBindingNamesPC[2] = "Playstation 2";
        //inputBindingNamesPC[3] = "Playstation 3";
        //inputBindingNamesPC[4] = "Playstation 4";
        //inputBindingNamesPC[5] = "Playstation 5";
        //inputBindingNamesPC[6] = "Playstation 6";
        //inputBindingNamesPC[7] = "Playstation 7";
        #endregion
        // PC
        inputBindingsPC = new string[inputCount];
        inputBindingsPC[0] = "WASD";
        inputBindingsPC[1] = "Mouse";
        inputBindingsPC[2] = "LMB";
        inputBindingsPC[3] = "Shift";
        inputBindingsPC[4] = "RMB";
        //inputBindingsPC[5] = "Ctrl";
        //inputBindingsPC[6] = "";
        //inputBindingsPC[7] = "";
        // XBONE
        inputBindingsXbone = new string[inputCount];
        inputBindingsXbone[0] = "L";
        inputBindingsXbone[1] = "R";
        inputBindingsXbone[2] = "A";
        inputBindingsXbone[3] = "LS";
        inputBindingsXbone[4] = "LT";
        //inputBindingsXbone[5] = "B";
        //inputBindingsXbone[6] = "";
        //inputBindingsXbone[7] = "";
        // PLAYSTATION
        inputBindingsPlaystation = new string[inputCount];
        inputBindingsPlaystation[0] = "L";
        inputBindingsPlaystation[1] = "R";
        inputBindingsPlaystation[2] = "X";
        inputBindingsPlaystation[3] = "L3";
        inputBindingsPlaystation[4] = "L2";
        //inputBindingsPlaystation[5] = "Circle";
        //inputBindingsPlaystation[6] = "";
        //inputBindingsPlaystation[7] = "";

    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        UpdateControlsMenu();
    }

    void UpdateControlsMenu()
    {
        UpdateControlBindingDisplay();
        UpdateDetectedInputType();
    }

    void UpdateControlBindingDisplay()
    {
        for (int i = 0; i < inputCount; i++)
        {
            inputBindingInputs[i].text = inputNames[i];
            if (_input.inputDeviceTypeCurrent is InputDeviceType.PC) inputBindingActions[i].text = inputBindingsPC[i];
            else if (_input.inputDeviceTypeCurrent is InputDeviceType.Xbone) inputBindingActions[i].text = inputBindingsXbone[i];
            else if (_input.inputDeviceTypeCurrent is InputDeviceType.Playstation) inputBindingActions[i].text = inputBindingsPlaystation[i];
        }
    }
    void UpdateDetectedInputType()
    {
        inputTypeText.text = $"{inputTypePromptIntro} \n [ {_input.inputDeviceTypeCurrent.ToString()} ]";
    }
}