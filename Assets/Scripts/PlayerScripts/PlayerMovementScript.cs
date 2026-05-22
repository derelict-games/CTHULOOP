using System.Collections;
using UnityEngine;
using static PreferencesManagerScript;

public class PlayerMovementScript : RyanBehaviour
{
    #region MODES
    public enum MoveStyle { Translate, RigidBodyPosition, RigidBodyVelocity, RigidBodyForce };
    [SerializeField] public MoveStyle moveStyle;
    
    #endregion

    #region INPUT
    [Header("INPUT")]
    public Vector2 moveInputRaw;
    public Vector3 inputAlongCameraPlane;
    public Vector3 inputIntoCameraPlane;
    #endregion

    #region MOVEMENT SPEEDS
    [Header("MOVEMENT SPEEDS")]
    public Vector3 movementSpeedDefault;
    public Vector3 movementSpeedCurrent;
    //WALK
    [Range(0f, 10f)] public float defaultWalkSpeedForward;
    [Range(0f, 10f)] public float defaultWalkSpeedSide;
    // CLIMB
    [Range(0f, 10f)] public float climbSpeedUp;
    [Range(0f, 10f)] public float climbSpeedSide;
    #endregion

    #region MOVEMENT SPEED MODIFIERS
    [Header("MOVEMENT SPEED MODIFIERS")]
    [Range(0f, 1f)] public float backwardSpeedModifier;
    //[Range(0f, 1f)] public float crouchSpeedModifier;
    [Range(1f, 2f)] public float sprintSpeedModifier;
    #endregion

    //#region PLAYER VELOCITY
    //[Header("PLAYER VELOCITY")]
    //public Vector3 playerVelocityForward;
    //public Vector3 playerVelocityRight;
    //#endregion

    #region RELATIVE DIRECTIONS
    [Header("RELATIVE DIRECTIONS")]
    Vector3 inputIntoCameraPlaneForward;
    Vector3 inputAlongCameraPlaneRight;
    Vector3 inputAlongCameraPlaneUp;
    #endregion

    #region MOVEMENT DIRECTION (FLAT)
    [Header("MOVEMENT DIRECTION (FLAT)")]
    public Vector3 movementDirectionFlatForward;
    public Vector3 movementDirectionFlatRight;
    public Vector3 movementDirectionFlatUp;
    #endregion

    #region MOVEMENT DIRECTION (INCLINED)
    [Header("MOVEMENT DIRECTION (INCLINED)")]
    public Vector3 movementDirectionInclinedForward;
    public Vector3 movementDirectionInclinedRight;
    public Vector3 movementDirectionInclinedUp;
    #endregion

    #region MOVEMENT DIRECTION
    [Header("MOVEMENT DIRECTION")]
    public Vector3 movementDirectionFlat;
    public Vector3 movementDirectionInclined;
    bool playerMovementIndependentOfCamera;
    #endregion

    #region MOVEMENT VECTOR
    [Header("MOVEMENT VECTOR")]
    public Vector3 targetMovementVector;
    [HideInInspector] public Vector3 targetMovementForward;
    [HideInInspector] public Vector3 targetMovementRight;
    [HideInInspector] public Vector3 targetMovementUp;
    #endregion

    #region OTHER
    [Header("OTHER")]
    public bool inclinesAffectMoveSpeed;
    public bool useSlopeForce;
    [Range(0, 100)] public float slopeForce;
    [Range(0, 1f)] public float firstPersonLimitedMoveInputThreshold;
    public bool isInMovementCoroutine;
    bool canFirstPersonLimitedMovement;
    GameObject CSYS;
    public PlayerCollisionDetectorScript _collision;
    public float climbHeightAtLastStep;
    public float climbHeightElapsedCurrent;
    public bool sprintModeOn;
    public bool speedIsOverridden;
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
        DefaultValues();
        CSYS = playerObject.transform.Find("CSYS").gameObject;///monitoring only
        _collision = RyanMethod.GetComponentFromGameObject<PlayerCollisionDetectorScript>(RyanMethod.FindGameObjectWithString("PLAYER"));
    }

    void DefaultValues()
    {
        if (defaultWalkSpeedForward == 0) defaultWalkSpeedForward = 6;
        //if (walkSpeedBackwardStanding == 0) walkSpeedBackwardStanding = 4;
        if (backwardSpeedModifier == 0) backwardSpeedModifier = 2 / 3f;
        //if (crouchSpeedModifier == 0) crouchSpeedModifier = 0.5f;
        if (sprintSpeedModifier == 0) sprintSpeedModifier = 1.5f;
        movementSpeedDefault = new Vector3(defaultWalkSpeedSide, 0, defaultWalkSpeedForward);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CheckIfSprinting();
        if (moveStyle == MoveStyle.Translate || moveStyle == MoveStyle.RigidBodyVelocity || (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson && _camera.cameraSubMode is CameraControllerScript.CameraSubMode.Limited))
        {
            UpdateMiddleMan();
        }
    }

    void FixedUpdate()
    {
        if ((moveStyle == MoveStyle.RigidBodyPosition || moveStyle == MoveStyle.RigidBodyForce) && !(_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson && _camera.cameraSubMode is CameraControllerScript.CameraSubMode.Limited))
        {
            UpdateMiddleMan();
        }
    }

    void UpdateMiddleMan()
    {
        moveInputRaw = (_input.gamepadUsed) ? _input.AnalogStickLeftInput() : _input.WASDInput().normalized;
        // PREVENT JITTERING THROUGH OBJECTS
        //if (_collision.innerColliderCollision)
        //{
        //    Debug.Log("slowing player down)");
        //    moveInputRaw *= 0.125f;
        //}
        // MOVE PLAYER WHEN ABLE
        if (_playerState.CanMoveSelf())
        {
            if (_playerState.isClimbing && !_playerState.isMountingOrDismounting) ExecutePlayerClimb();
            else
            {
                if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson)
                {
                    if (_camera.cameraSubMode is CameraControllerScript.CameraSubMode.Omniscient) ExecutePlayerMovement();
                    if (_camera.cameraSubMode is CameraControllerScript.CameraSubMode.Limited) Movement1stPersonLimited();
                }
                if (_camera.cameraMode is CameraControllerScript.CameraMode.ThirdPerson)
                {
                    ExecutePlayerMovement();
                }
                if (_camera.cameraMode is CameraControllerScript.CameraMode.BirdsEye)
                {
                    ExecutePlayerMovement();
                }
            }
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void CheckIfSprinting()
    {
        switch (_preferences.sprintModePreference)
        {
            case (SprintModePreference.HOLD):
                {
                    sprintModeOn = (_playerState.isMoving && _input.analogStickButtonLeftInputHeld);
                    break;
                }
            case (SprintModePreference.TOGGLE):
                {
                    if (_input.analogStickButtonLeftInputPressed || _input.AnalogStickButtonLeftInputPressed()) sprintModeOn = !sprintModeOn;
                    if (!_playerState.isMoving) sprintModeOn = false;
                    break;
                }
            default: break;
        }
        _playerState.IsSprinting(sprintModeOn);
    }

    void CalculateMovementSpeed()
    {
        if (speedIsOverridden) return;
        // IDLE SPEED
        if (_playerState.isIdle) AdjustMovementSpeed(Vector3.zero);
        if (_playerState.isMoving)
        {
            // DEFAULT SPEED
            AdjustMovementSpeed(movementSpeedDefault);
            // MODIFY PER DIRECTION
            if (!_playerState.isMovingForward) AdjustMovementSpeed(new Vector3(movementSpeedCurrent.x, movementSpeedCurrent.y, movementSpeedCurrent.z * backwardSpeedModifier));
            // MODIFY PER CROUCH POSTURE
            //if (_playerState.isCrouched) AdjustMovementSpeed(crouchSpeedModifier);
            // MODIFY FOR SPRINTING
            if (_playerState.isSprinting) AdjustMovementSpeed(sprintSpeedModifier);
        }
        if (_playerState.isJumping || _playerState.isFalling)
        {
            // MAINTAIN SPEED WHILST JUMPING
            AdjustMovementSpeed((_jump.movementSpeedBeforeJump == Vector3.zero) ? movementSpeedDefault : movementSpeedCurrent);
        }
        // CLIMBING SPEED
        if (_playerState.isClimbing) AdjustMovementSpeed(new Vector3(climbSpeedSide, climbSpeedUp, 0));
    }

    void AdjustMovementSpeed(Vector3 movementSpeedNew)
    {
        movementSpeedCurrent = movementSpeedNew;
    }

    void AdjustMovementSpeed(float movementSpeedMultiplier)
    {
        movementSpeedCurrent *= movementSpeedMultiplier;
    }

    public void OverrideMovementSpeed(Vector3 movementSpeedOverride)
    {
        speedIsOverridden = true;
        movementSpeedCurrent = movementSpeedOverride;
    }

    public void OverrideMovementSpeed(bool value)
    {
        speedIsOverridden = value;
    }

    public void CalculateMovementDirection()
    {
        // ESTABLISH IF PLAYER MOVEMENT WILL BE IRRESPECTIVE OF CAMERA ORIENTATION
        playerMovementIndependentOfCamera = (_camera.cameraMode is CameraControllerScript.CameraMode.BirdsEye) || ((_camera.cameraMode is CameraControllerScript.CameraMode.ThirdPerson) && (_camera.cameraSubMode is CameraControllerScript.CameraSubMode.Omniscient) && !_camera.cameraOverridden);
        // FIND INPUT INTO CAMERA PLANE
        inputIntoCameraPlaneForward = moveInputRaw.y * cameraObject.transform.forward;
        if (inputIntoCameraPlaneForward.magnitude > 1) inputIntoCameraPlaneForward = inputIntoCameraPlaneForward.normalized;
        inputIntoCameraPlane = inputIntoCameraPlaneForward;
        // FIND INPUT ALONG CAMERA PLANE
        inputAlongCameraPlaneRight = (moveInputRaw.x * cameraObject.transform.right);
        inputAlongCameraPlaneUp = (moveInputRaw.y * cameraObject.transform.up);////change for 2D???
        inputAlongCameraPlane = inputAlongCameraPlaneRight + inputAlongCameraPlaneUp;
        if (inputAlongCameraPlane.magnitude > 1) inputAlongCameraPlane = inputAlongCameraPlane.normalized;
        // FIND "FLAT" MOVEMENT DIRECTION
        movementDirectionFlatForward = _camera.cameraRotationTargetHorizontal.transform.forward * moveInputRaw.y;
        movementDirectionFlatRight = _camera.cameraRotationTargetHorizontal.transform.right * moveInputRaw.x;
        movementDirectionFlatUp = Vector3.zero;
        movementDirectionFlat = (movementDirectionFlatForward + movementDirectionFlatRight + movementDirectionFlatUp);
        // FIND "INCLINED" MOVEMENT DIRECTION
        //movementDirectionInclinedForward = Vector3.ProjectOnPlane(movementDirectionFlatForward, inclineRepresentationObject.transform.up);
        movementDirectionInclinedForward = Vector3.ProjectOnPlane(movementDirectionFlatForward, inclineRepresentationObject.transform.up).normalized * movementDirectionFlatForward.magnitude;
        movementDirectionInclinedRight = Vector3.ProjectOnPlane(movementDirectionFlatRight, inclineRepresentationObject.transform.up);
        movementDirectionInclinedUp = Vector3.ProjectOnPlane(movementDirectionFlatUp, inclineRepresentationObject.transform.up);
        movementDirectionInclined = (movementDirectionInclinedForward + movementDirectionInclinedRight + movementDirectionInclinedUp);
    }

    void ExecutePlayerMovement()
    {
        if (!_playerState.CanMoveSelf()) return;
        if (moveInputRaw.magnitude < 0.1f) return;
        CalculateMovementSpeed();
        CalculateMovementDirection();
        // MAKE PLAYER FACE THE MOVEMENT DIRECTION
        if (playerMovementIndependentOfCamera)
        {
            if (Vector3.Angle(transform.forward, movementDirectionFlat) == 180) transform.RotateAround(transform.position, transform.up, Mathf.Sign(Random.Range(-1, 1)));
            else transform.forward = Vector3.Lerp(transform.forward, movementDirectionFlat, 0.25f);
        }
        // CALCULATE PLAYER TARGET MOVEMENT
        targetMovementForward = movementDirectionInclinedForward * movementSpeedCurrent.z;
        targetMovementRight = movementDirectionInclinedRight * movementSpeedCurrent.x;
        targetMovementUp = movementDirectionInclinedUp * movementSpeedCurrent.y;
        targetMovementVector = targetMovementForward + targetMovementRight + targetMovementUp;
        // SHOW MOVEMENT DIRECTION ON SCREEN FOR MONITORING PURPOSES
        if (!_dev.build) CSYS.transform.forward = Vector3.Lerp(CSYS.transform.forward, targetMovementVector, 0.25f);//this is for  monitoring only
        // IF MOVEMENT SPEED IS AFFECTED BY INCLINES, APPLY IT HERE
        if (inclinesAffectMoveSpeed)
        {
            if (playerMovementIndependentOfCamera) targetMovementVector *= (1 - Mathf.Sin(_inclineCheckScript.forwardAngle * Mathf.Deg2Rad));
            else
            {
                targetMovementForward *= (1 - Mathf.Sin(_inclineCheckScript.forwardAngle * Mathf.Deg2Rad));
                targetMovementRight *= (1 - Mathf.Sin(_inclineCheckScript.rightAngle * Mathf.Deg2Rad));
                targetMovementVector = targetMovementForward + targetMovementRight + targetMovementUp;
            }
        }
        // PREVENT JITTERING THROUGH OBJECTS
        if (_collision.innerColliderCollision)
        {
            //Debug.Log("slowing player down)");
            targetMovementVector *= 0.1f;
        }
        // MOVE
        if (moveStyle == MoveStyle.Translate) MoveWithTranslate(targetMovementVector);
        if (moveStyle == MoveStyle.RigidBodyPosition) MoveWithRigidBodyPosition(targetMovementVector);
        if (moveStyle == MoveStyle.RigidBodyVelocity) MoveWithRigidBodyVelocity(targetMovementVector);
        if (moveStyle == MoveStyle.RigidBodyForce) MoveWithRigidBodyForce(targetMovementVector);
        if (useSlopeForce) ApplySlopeForce();
    }

    void MoveWithTranslate(Vector3 targetMovementVector) // Update
    {
        transform.position += targetMovementVector * Time.deltaTime;
    }

    void MoveWithRigidBodyPosition(Vector3 targetMovementVector) // FixedUpdate
    {
        if (playerObject.transform.parent == null) playerRigidBody.MovePosition(playerObject.transform.position + targetMovementVector * Time.fixedDeltaTime);
    }

    void MoveWithRigidBodyVelocity(Vector3 targetMovementVector) // Update
    {
        float maxSpeed = movementSpeedCurrent.magnitude;
        //if (new Vector3(playerRigidBody.velocity.x, 0, playerRigidBody.velocity.z).magnitude > maxSpeed)
        //{
        //    playerDisplacementForward = Vector3.zero;
        //    playerDisplacementRight = Vector3.zero;
        //}
        if (moveInputRaw.magnitude > 0)
        {
            playerRigidBody.velocity = Vector3.Lerp(playerRigidBody.velocity, targetMovementVector + new Vector3(0, playerRigidBody.velocity.y, 0), 0.25f);
            //playerRigidBody.velocity += Vector3.Lerp(Vector3.zero, playerDisplacementForward + playerDisplacementRight, 0.25f);
        }
        // MAKE PLAYER SLOW DOWN IMMEDIATELY WHEN STOPPING
        else playerRigidBody.velocity -= new Vector3(playerRigidBody.velocity.x, 0, playerRigidBody.velocity.z);
    }

    void MoveWithRigidBodyForce(Vector3 targetMovementVector) // FixedUpdate
    {
        float maxSpeed = movementSpeedCurrent.magnitude;
        if (new Vector3(playerRigidBody.velocity.x, 0, playerRigidBody.velocity.z).magnitude > maxSpeed) targetMovementVector = Vector3.zero;
        if (moveInputRaw.magnitude > 0)
        {
            // FORCE MODE
            playerRigidBody.AddForce(targetMovementVector * movementSpeedCurrent.magnitude, ForceMode.Force);
            // IMPULSE MODE
            //playerRigidBody.AddForce((playerDisplacementForward + playerDisplacementRight) / 2, ForceMode.Impulse);
        }
        // MAKE PLAYER SLOW DOWN IMMEDIATELY WHEN STOPPING
        else
        {
            // FORCE MODE
            playerRigidBody.AddForce(-(new Vector3(playerRigidBody.velocity.x, 0, playerRigidBody.velocity.z) * 25), ForceMode.Force);
            // IMPULSE MODE
            //playerRigidBody.AddForce(-(new Vector3(playerRigidBody.velocity.x, 0, playerRigidBody.velocity.z)), ForceMode.Impulse);
        }
    }

    public void ManageClimbSounds()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PlayerMovementScript: ManageClimbSounds()");
        if (Mathf.Abs(playerObject.transform.position.y - climbHeightAtLastStep) > 2)
        {
            // MAKE LADDER SOUND
            //StartCoroutine(_footstep.ExecuteFootstep());
            _footstep.ExecuteFootstep();
            // RESET POSITION AT LAST SOUND
            climbHeightAtLastStep = playerObject.transform.position.y;
        }
    }

    void ExecutePlayerClimb()
    {
        CalculateMovementSpeed();
        // UP/DOWN MOVEMENT
        float playerDirectionWithRespectToClimbableSurface = Mathf.Sign(Vector3.Dot(_camera.transform.forward, _playerState.climbObject.transform.forward));
        targetMovementUp = playerObject.transform.up * moveInputRaw.y;
        if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson) targetMovementUp *= playerDirectionWithRespectToClimbableSurface; // controls positive/negative movement according to whether player is facing the climbable surface
        // ALTERNATIVE UP/DOWN MOVEMENT
        //if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson) playerDisplacementUp *= Mathf.Sign(Vector3.Dot(playerHeadObject.transform.forward, Vector3.forward)); // controls positive/negative movement according to head rotation
        // RIGHT/LEFT MOVEMENT
        targetMovementRight = Vector3.zero;
        // ALTERNATIVE RIGHT/LEFT MOVEMENT
        //playerDisplacementRight = playerObject.transform.right * _input.AnalogStickLeftInput().x;
        // MOVE PLAYER
        if (!(_playerState.isGrounded && targetMovementUp.y < 0)) transform.position += (targetMovementUp * movementSpeedCurrent.y + targetMovementRight * movementSpeedCurrent.x) * Time.deltaTime;
        // SOUNDS
        ManageClimbSounds();
    }

    #region 1ST-PERSON LIMITED MOVEMENT
    void Movement1stPersonLimited()
    {
        if (_camera.firstPersonLimitedCameraMoving) return;
        // GET INPUT
        //Vector2 firstPersonLimitedMoveInputVector = moveInputRaw + _input.WASDInput();
        Vector2 firstPersonLimitedMoveInputVector = moveInputRaw;
        // DETERMINE IF MOVEMENT INPUT IS STILL STALE
        if (firstPersonLimitedMoveInputVector.magnitude < firstPersonLimitedMoveInputThreshold && !_camera.firstPersonLimitedCameraMoving && !isInMovementCoroutine) canFirstPersonLimitedMovement = true;
        if (canFirstPersonLimitedMovement && !isInMovementCoroutine && moveInputRaw.magnitude > firstPersonLimitedMoveInputThreshold)
        {
            // ADJUST INPUT VECTOR TO BE IN A SINGLE DIRECTION
            Vector2 moveInputAdjusted = (Mathf.Abs(firstPersonLimitedMoveInputVector.y) > Mathf.Abs(firstPersonLimitedMoveInputVector.x)) ? new Vector2(0, Mathf.Sign(firstPersonLimitedMoveInputVector.y)) : new Vector2(Mathf.Sign(firstPersonLimitedMoveInputVector.x), 0);
            // MAKE IT SO YOU CAN ONLY MOVE FORWARDS & BACKWARDS
            moveInputAdjusted = new Vector2(0, moveInputAdjusted.y);
            StartCoroutine(Movement1stPersonLimitedCoroutine(moveInputAdjusted, 2.5f));
        }
    }
    IEnumerator Movement1stPersonLimitedCoroutine(Vector2 input, float movementDistance)
    {
        // UPDATE STATE
        isInMovementCoroutine = true;
        canFirstPersonLimitedMovement = false;
        // VARIABLES
        Vector3 initialPosition = playerObject.transform.position;
        Vector3 targetPosition = playerObject.transform.position + playerObject.transform.forward * input.y * movementDistance + playerObject.transform.right * input.x * movementDistance;
        float movementDistanceElapsed = 0;
        float moveIncrement = 0.125f;
        // MOVE TOWARDS TARGET POSITION
        while ((targetPosition - playerObject.transform.position).magnitude > 0.1f)
        {
            playerObject.transform.position = Vector3.MoveTowards(playerObject.transform.position, targetPosition, moveIncrement);
            movementDistanceElapsed += moveIncrement;
            yield return new WaitForEndOfFrame();
        }
        // MOVE TO TARGET POSITION
        playerObject.transform.position = targetPosition;
        // UPDATE STATE
        isInMovementCoroutine = false;
    }
    #endregion

    #region UNIMPLEMENTED
    public void ApplySlopeForce()
    {
        if (_playerState.isMoving && _playerState.isOnSlope)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.down * slopeForce * Time.deltaTime);
            //transform.position += Vector3.down * slopeForce * Time.deltaTime;
        }
    }
    #endregion
}