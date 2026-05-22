using System;
using System.Collections;
using UnityEngine;

public class PlayerCrouchScript : RyanBehaviour
{
    #region COMPONENTS
    [Header("COMPONENTS")]
    Transform playerTorsoTransform;
    Transform playerBodyTransform;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool isCrouchingOrUncrouching;
    #endregion
    
    #region CROUCH PARAMETERS
    [Header("CROUCH PARAMETERS")]
    [Range(0f, 1f)] public float crouchScale;
    [HideInInspector] public float crouchHeight;
    [HideInInspector] public float standHeight;
    [Range(0f, 1f)] public float crouchSpeed;
    #endregion

    #region OTHER
    [Header("OTHER")]
    float targetHeight;
    #endregion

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
        standHeight = playerHeadObject.transform.localPosition.y;
        crouchHeight = standHeight * crouchScale;
        // START THE GAME STANDING
        targetHeight = standHeight;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (!_playerState.canMoveSelf || _playerState.isReadingMemo) return;
        // IF PLAYER IS ON THE GROUND AND PRESSES THE CROUCH INPUT, CROUCH
        if (_playerState.isGrounded && _input.FaceButtonEastInputPressed()) Crouch();
        // IF PLAYER IS CROUCHED AND TRIES TO JUMP OR RUN, STAND UP
        if (_playerState.isCrouched && (_jump.jumpInputPressed || _playerState.isSprinting)) Crouch();
        // IF THE CROUCH PREFERENCES ARE TO HOLD THE CROUCH INPUT AND THE CROUCH INPUT IS NOT HELD WHILE THE PLAYER IS NOT STANDING/UNCROUCHING, STAND UP
        if ((_preferences.crouchInputModePreference is PreferencesManagerScript.CrouchInputModePreference .HOLD) && !_input.FaceButtonEastInputHeld() && targetHeight != standHeight) Crouch();
    }

    void Crouch()
    {
        StopAllCoroutines();
        StartCoroutine(CrouchToggle());
    }

    IEnumerator CrouchToggle()
    {
        // UPDATE STATE
        isCrouchingOrUncrouching = true;
        // TOGGLE THE TARGET HEIGHT
        targetHeight = (targetHeight == crouchHeight) ? standHeight : crouchHeight;
        Vector3 targetHeadPosition = new Vector3(playerHeadObject.transform.localPosition.x, targetHeight, playerHeadObject.transform.localPosition.z);
        Vector3 targetBodyScale = new Vector3(playerBodyObject.transform.localScale.x, targetHeight / 2, playerBodyObject.transform.localScale.z);
        Vector3 targetBodyPosition = new Vector3(playerBodyObject.transform.localPosition.x, targetHeight / 2, playerBodyObject.transform.localPosition.z);
        // MOVE VALUES TOWARD TARGET VALUES
        while (Mathf.Abs(playerHeadObject.transform.localPosition.y - targetHeadPosition.y) > crouchSpeed)
        {
            yield return new WaitForEndOfFrame();
            playerHeadObject.transform.localPosition = Vector3.MoveTowards(playerHeadObject.transform.localPosition, targetHeadPosition, crouchSpeed);
            playerBodyObject.transform.localScale = Vector3.MoveTowards(playerBodyObject.transform.localScale, targetBodyScale, crouchSpeed / 2);
            playerBodyObject.transform.localPosition = Vector3.MoveTowards(playerBodyObject.transform.localPosition, targetBodyPosition, crouchSpeed / 2);
        }
        // MOVE VALUES TO TARGET VALUES
        playerHeadObject.transform.localPosition = targetHeadPosition;
        playerBodyObject.transform.localScale = targetBodyScale;
        playerBodyObject.transform.localPosition = targetBodyPosition;
        // UPDATE STATE
        isCrouchingOrUncrouching = false;
    }
}