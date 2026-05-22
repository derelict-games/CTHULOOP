using System;
using UnityEngine;

public class HeadBobController : RyanBehaviour
{
    #region COMPONENTS
    [Header("COMPONENTS")]
    [SerializeField] Transform firstPersonCameraTransform;
    [SerializeField] Transform headBobTransform;
    #endregion

    #region HEAD BOB INTENSITY (IDLE)
    [Header("HEAD BOB INTENSITY (IDLE)")]
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeIdleX;
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeIdleY;
    [SerializeField] [Range(0f, 20f)] float headBobFrequencyIdle;
    [HideInInspector] public float headBobAmplitudeIdleXDefault;
    [HideInInspector] public float headBobAmplitudeIdleYDefault;
    [HideInInspector] public float headBobFrequencyIdleDefault;
    #endregion

    #region HEAD BOB INTENSITY (WALK)
    [Header("HEAD BOB INTENSITY (WALK)")]
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeWalkX;
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeWalkY;
    [SerializeField] [Range(0f, 20f)] float headBobFrequencyWalk;
    [HideInInspector] public float headBobAmplitudeWalkXDefault;
    [HideInInspector] public float headBobAmplitudeWalkYDefault;
    [HideInInspector] public float headBobFrequencyWalkDefault;
    float headBobFrequencyWalkCurrent;
    #endregion

    #region HEAD BOB INTENSITY (SPRINT)
    [Header("HEAD BOB INTENSITY (SPRINT)")]
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeSprintX;
    [SerializeField] [Range(0f, 20f)] float headBobAmplitudeSprintY;
    [SerializeField] [Range(0f, 20f)] float headBobFrequencySprint;
    [HideInInspector] public float headBobAmplitudeSprintXDefault;
    [HideInInspector] public float headBobAmplitudeSprintYDefault;
    [HideInInspector] public float headBobFrequencySprintDefault;
    float headBobFrequencySprintCurrent;
    #endregion

    #region HEAD BOB INTENSITY (AIM)
    [Header("HEAD BOB INTENSITY (AIM)")]
    [SerializeField][Range(0f, 1f)] public float headBobAmplitudeAimMultiplier;
    #endregion

    #region HEAD BOB INTENSITY (CURRENT)
    [Header("HEAD BOB INTENSITY (CURRENT)")]
    public Vector2 headBobAmplitude;
    public float headBobFrequency;
    #endregion

    public Vector3 headBobAngle;
    [Range(0f, 1f)] public float headBobLerpSpeed;
    public float timeSpentHeadBobbing;
    public bool allowIdleHeadBob;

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
        headBobTransform = cameraObject.transform;
        DefaultValues();
    }

    void DefaultValues()
    {
        if (headBobAmplitudeIdleY == 0) headBobAmplitudeIdleY = 0.01f;
        if (headBobFrequencyIdle == 0) headBobFrequencyIdle = 2.5f;
        if (headBobAmplitudeWalkX == 0) headBobAmplitudeWalkX = 0.5f;
        if (headBobAmplitudeWalkY == 0) headBobAmplitudeWalkY = 0.5f;
        if (headBobFrequencyWalk == 0) headBobFrequencyWalk = 10;
        if (headBobAmplitudeSprintX == 0) headBobAmplitudeSprintX = 1;
        if (headBobAmplitudeSprintY == 0) headBobAmplitudeSprintY = 1;
        headBobFrequencySprint = headBobFrequencyWalk * _move.sprintSpeedModifier;
        if (headBobAmplitudeAimMultiplier == 0) headBobAmplitudeAimMultiplier = 0.5f;
        if (headBobLerpSpeed == 0) headBobLerpSpeed = 0.25f;
        allowIdleHeadBob = true;
        // SET DEFAULTS
        headBobAmplitudeSprintX = headBobAmplitudeWalkX * _move.sprintSpeedModifier;
        headBobAmplitudeSprintY = headBobAmplitudeWalkY * _move.sprintSpeedModifier;
        headBobFrequencySprint = headBobFrequencyWalk * _move.sprintSpeedModifier;
        headBobAmplitudeIdleXDefault = headBobAmplitudeIdleX;
        headBobAmplitudeIdleYDefault = headBobAmplitudeIdleY;
        headBobFrequencyIdleDefault = headBobFrequencyIdle;
        headBobAmplitudeWalkXDefault = headBobAmplitudeWalkX;
        headBobAmplitudeWalkYDefault = headBobAmplitudeWalkY;
        headBobFrequencyWalkDefault = headBobFrequencyWalk;
        headBobAmplitudeSprintXDefault = headBobAmplitudeSprintX;
        headBobAmplitudeSprintYDefault = headBobAmplitudeSprintY;
        headBobFrequencySprintDefault = headBobFrequencySprint;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        // ONLY DO HEAD BOB IF PLAYER IS GROUNDED
        if (!_playerState.isGrounded) return;
        if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson && _camera.cameraSubMode is CameraControllerScript.CameraSubMode.Omniscient && !_camera.cameraOverridden)
        {
            // DETERMINE VALUES FOR HEAD BOB INTENSITY BASED ON IF PLAYER IS STANDING STILL, WALKING, RUNNING, ETC.
            AdjustHeadBobIntensityToPlayerState();
            // IDENTIFY WHERE HEAD ANGLE IS LOCATED AT ANY GIVEN TIME
            //CalculateHeadBobAngle();
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void AdjustHeadBobIntensityToPlayerState()
    {
        float analogMovementMultiplier = _move.targetMovementVector.magnitude / _move.defaultWalkSpeedForward;
        Vector2 headBobAmplitudeTarget = Vector2.zero;
        float headBobFrequencyTarget = 0;
        if (_playerState.isIdle)
        {
            headBobAmplitudeTarget = new Vector2 (headBobAmplitudeIdleX, headBobAmplitudeIdleY);
            headBobFrequencyTarget = headBobFrequencyIdle;
        }
        if (_playerState.isWalking)
        {
            headBobFrequencyTarget = headBobFrequencyWalk * _move.moveInputRaw.magnitude;
            headBobAmplitudeTarget = new Vector2(headBobAmplitudeWalkX, headBobAmplitudeWalkY) * analogMovementMultiplier;
        }
        if (_playerState.isSprinting)
        {
            headBobFrequencyTarget = headBobFrequencySprint * _move.moveInputRaw.magnitude;
            headBobAmplitudeTarget = new Vector2 (headBobAmplitudeSprintX, headBobAmplitudeSprintY) * analogMovementMultiplier;
        }
        // REDUCE AMPLITUDE IF AIMING
        if (_playerState.isAiming)
        {
            headBobAmplitudeTarget *= headBobAmplitudeAimMultiplier;
        }
        headBobFrequency = Mathf.Lerp(headBobFrequency, headBobFrequencyTarget, headBobLerpSpeed);
        headBobAmplitude = Vector2.Lerp(headBobAmplitude, headBobAmplitudeTarget, 1);
        CalculateHeadBobAngle();
    }

    public void CalculateHeadBobAngle()
    {
        if (_playerState.isIdle)
        {
            if (allowIdleHeadBob) timeSpentHeadBobbing += Time.deltaTime;
            else if (headBobAngle.magnitude < 0.01f) AllowIdleHeadBob(true);
            // PREVENT HEAD BOB ANGLE Y FROM GETTING STUCK AT NOT ZERO
            else headBobAngle.y = Mathf.Lerp(headBobAngle.y, 0, headBobLerpSpeed);
        }
        if (_playerState.isMoving)
        {
            if (allowIdleHeadBob) AllowIdleHeadBob(false);
            timeSpentHeadBobbing += Time.deltaTime;
        }
        // APPLY HEAD BOB ANGLES
        //headBobAngle = Vector3.zero;
        headBobAngle.y = Mathf.Lerp(headBobAngle.y, headBobAmplitude.y * Mathf.Cos(timeSpentHeadBobbing * headBobFrequency), headBobLerpSpeed);
        headBobAngle.x = Mathf.Lerp(headBobAngle.x, headBobAmplitude.x * Mathf.Sin(timeSpentHeadBobbing * headBobFrequency / 2), headBobLerpSpeed) * _move.moveInputRaw.y;
        //MAKE HEAD MOVEMENT HAPPEN
        ExecuteHeadBob(headBobAngle);
    }

    void AllowIdleHeadBob(bool value)
    {
        timeSpentHeadBobbing = 0;
        allowIdleHeadBob = value;
    }

    void ExecuteHeadBob(Vector3 headBobAngleTarget)
    {
        // READJUST VECTOR COMPONENTWISE SO IT WORKS WITH THE NEXT FUNCTION
        headBobAngleTarget = new Vector3(headBobAngleTarget.y, headBobAngleTarget.x, headBobAngleTarget.z);
        // FIRST-PERSON
        //headBobTransform.localRotation = Quaternion.Lerp(headBobTransform.localRotation, Quaternion.Euler(headBobAngleTarget), headBobLerpSpeed);
        headBobTransform.localRotation = Quaternion.Lerp(headBobTransform.localRotation, Quaternion.Euler(headBobAngleTarget), 1);
        // THIRD-PERSON
        //playerHeadObject.transform.localRotation = Quaternion.Lerp(playerHeadObject.transform.localRotation, Quaternion.Euler(headBobAngleCurrent), headBobLerpSpeed);
    }

    public void SetHeadBobValuesToDefault()
    {
        headBobAmplitudeIdleX = headBobAmplitudeIdleXDefault;
        headBobAmplitudeIdleY = headBobAmplitudeIdleYDefault;
        headBobFrequencyIdle = headBobFrequencyIdleDefault;
        headBobAmplitudeWalkX = headBobAmplitudeWalkXDefault;
        headBobAmplitudeWalkY = headBobAmplitudeWalkYDefault;
        headBobFrequencyWalk = headBobFrequencyWalkDefault;
        headBobAmplitudeSprintX = headBobAmplitudeSprintXDefault;
        headBobAmplitudeSprintY = headBobAmplitudeSprintYDefault;
        headBobFrequencySprint = headBobFrequencySprintDefault;
    }

    public void DisableHeadBob()
    {
        headBobAmplitudeIdleX = 0;
        headBobAmplitudeIdleY = 0;
        headBobFrequencyIdle = 0;
        headBobAmplitudeWalkX = 0;
        headBobAmplitudeWalkY = 0.1f;
        headBobFrequencyWalk = headBobFrequencyWalkDefault;
        headBobAmplitudeSprintX = 0;
        headBobAmplitudeSprintY = 0.1f;
        headBobFrequencySprint = headBobFrequencySprintDefault;
    }
}