using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnalogStickAsCursorScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    //[Header("REFERENCE SCRIPTS")]

    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject cursor;
    #endregion

    #region PARAMETERS
    [Header("PARAMETERS")]
    [Range(0, 500)] public float cursorSensitivityAnalogStick;
    [Range(0, 10000)] public float cursorSensitivityMouse;
    #endregion

    #region STATES
    //[Header("STATES")]

    #endregion

    public int updates;
    public int fixedUpdates;
    public float deltaTime;
    public float fixedDeltaTime;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        cursor = transform.Find("Cursor").gameObject;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        updates++;
        deltaTime = Time.deltaTime;
        if (_input.AnalogStickLeftInput().magnitude > 0)
        {
            cursor.transform.position += new Vector3(_input.AnalogStickLeftInput().x, _input.AnalogStickLeftInput().y, cursor.transform.position.z) * cursorSensitivityAnalogStick;
        }
        if (Input.GetKey(KeyCode.U) && _input.MouseMovementInput().magnitude > 0)
        {
            cursor.transform.position += new Vector3(_input.MouseMovementInput().x, _input.MouseMovementInput().y, cursor.transform.position.z) * cursorSensitivityMouse * Time.deltaTime;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        fixedUpdates++;
        fixedDeltaTime = Time.fixedDeltaTime;
        if (_input.AnalogStickRightInput().magnitude > 0 && _input.MouseMovementInput().magnitude == 0)
        {
            cursor.transform.position += new Vector3(_input.AnalogStickRightInput().x, _input.AnalogStickRightInput().y, cursor.transform.position.z) * cursorSensitivityAnalogStick * Time.fixedDeltaTime / Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.F) && _input.MouseMovementInput().magnitude > 0)
        {
            cursor.transform.position += new Vector3(_input.MouseMovementInput().x, _input.MouseMovementInput().y, cursor.transform.position.z) * cursorSensitivityMouse * Time.fixedDeltaTime;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnDrawGizmos()
    {

    }
}