using UnityEngine;
using static InputCollectorScript;

public class RealTimeInputDisplayScript : RyanBehaviour
{
    #region REALTIME INPUTS
    [Header("REALTIME INPUTS")]
    GameObject realTimeInputsPanel;
    GameObject realTimeInputsObjectPC;
    GameObject realTimeInputsObjectGamepad;
    GameObject realTimeInputsObjectXbone;
    //GameObject realTimeInputsObjectDualshock;
    GameObject realTimeInputsObjectDualsense;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
    }

    void FindStuff()
    {
        // REAL TIME INPUTS
        realTimeInputsPanel = RyanMethod.FindGameObjectWithString("RealTimeInputsPanel").gameObject;
        realTimeInputsObjectPC = RyanMethod.FindGameObjectWithString(realTimeInputsPanel.transform, "RealTimeInputsPC");
        realTimeInputsObjectGamepad = RyanMethod.FindGameObjectWithString(realTimeInputsPanel.transform, "RealTimeInputsGamepad").gameObject;
        //realTimeInputsObjectDualshock = RyanMethod.FindGameObjectWithString(realTimeInputsObjectGamepad.transform, "RealTimeInputsDualshock");
        realTimeInputsObjectDualsense = RyanMethod.FindGameObjectWithString(realTimeInputsObjectGamepad.transform, "RealTimeInputsDualsense");
        realTimeInputsObjectXbone = RyanMethod.FindGameObjectWithString(realTimeInputsObjectGamepad.transform, "RealTimeInputsXbone");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        UpdateRealTimeInputsUI();
    }

    void UpdateRealTimeInputsUI()
    {
        realTimeInputsObjectGamepad.SetActive(_input.gamepadUsed);
        realTimeInputsObjectPC.SetActive(!_input.gamepadUsed);
        realTimeInputsObjectXbone.SetActive(_input.inputDeviceTypeCurrent is InputDeviceType.Xbone);
        //realTimeInputsObjectDualshock.SetActive(_input.inputDeviceType is InputDeviceType.Xbone);///turn back on if you want the playstation4 type controller on screen
        realTimeInputsObjectDualsense.SetActive(_input.inputDeviceTypeCurrent is InputDeviceType.Playstation);
    }
}