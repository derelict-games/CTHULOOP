using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerStateCollectorScript : RyanBehaviour
{
    #region INPUT ALLOWANCE STATUS
    [Header("INPUT ALLOWANCE STATUS")]
    public bool canMoveSelf;
    public bool canMoveSelfBlock;
    public bool canMoveCamera;
    public bool canMoveCameraBlock;
    #endregion

    #region POSTURE STATUS
    [Header("POSTURE STATUS")]
    public bool isStanding;
    public bool isCrouched;
    public bool isOnSlope;
    #endregion

    #region MOVE STATUS
    [Header("MOVE STATUS")]
    public bool isIdle;
    public bool isMoving;
    public bool isMovingForward;
    public bool isWalking;
    public bool isSprinting;
    public bool justStepped;
    public int stepsTaken;
    float previousHeadBobSign;
    #endregion

    #region JUMP STATUS
    [Header("JUMP STATUS")]
    public bool isGrounded;
    public bool wasGrounded;
    public bool isJumping;
    public bool isFalling;
    //public bool isFallingHard;
    public bool wasFalling;
    //public bool wasFallingHardInPreviousFrame;
    public bool justLanded;
    //public bool justLandedHard;
    public bool isGravitying;
    #endregion

    #region CLIMB STATUS
    [Header("CLIMB STATUS")]
    public bool isInClimbZone;
    public bool isClimbing;
    public bool isMountingOrDismounting;
    public GameObject climbObject;
    #endregion

    #region OTHER STATUS
    [Header("OTHER STATUS")]
    public bool isAiming;
    public bool isLookingAtInteractableObject;
    public GameObject objectBeingLookedAt;
    public bool isReadingMemo;
    public bool isHoldingPhysicsObject;
    public GameObject heldPhysicsObject;
    #endregion

    public bool hasEyeballOfCthulhu;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        // PREVENT GROUND SOUND FROM PLAYING AT THE BEGINNING OF THE GAME
        isGrounded = true;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void LateUpdate()
    {
        //justLandedHard = (isGrounded && wasFallingHardInPreviousFrame);
        //wasFallingHardInPreviousFrame = isFallingHard;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update() //fixedupdate??????
    {
        // INPUT ALLOWANCE
        //CanMoveSelf();
        //CanMoveCamera();
        //
        // POSTURE
        //IsStanding();
        //IsCrouched();
        IsOnSlope(isOnSlope);
        //
        // MOVE
        IsIdle(isIdle);
        IsMoving();
        IsMovingForward();
        IsWalking(isWalking);
        //IsSprinting();
        //JustStepped();
        //
        // JUMP
        //IsGrounded();
        IsJumping(isJumping);
        IsFalling();
        //IsFallingHard();
        IsGravitying();
        //
        // CLIMB STATE
        //IsClimbing();
        //IsInClimbZone();
        //
        // OTHER
        IsAiming();
        //IsReadingMemo();
        //
        if (justStepped) stepsTaken++;
        IsLookingAtInteractableObject();
    }

    #region POSTURE STATUS
    //public bool IsStanding()
    //{
    //    if (playerHeadObject == null) return false;
    //    isStanding = (playerHeadObject.transform.localPosition.y == _crouch.standHeight);
    //    return isStanding;
    //}

    //public bool IsCrouched()
    //{
    //    if (playerHeadObject == null) return false;
    //    isCrouched = (playerHeadObject.transform.localPosition.y == _crouch.crouchHeight);
    //    return isCrouched;
    //}

    public bool IsOnSlope(bool value) // called by SlopeDetectionScript
    {
        isOnSlope = value;
        return isOnSlope;
    }
    #endregion

    #region MOVE STATUS
    public bool IsIdle(bool value)
    {
        isIdle = (!isMoving && !isJumping && !isFalling);
        return isIdle;
    }

    public bool IsMoving()
    {
        if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson && _camera.cameraSubMode is CameraControllerScript.CameraSubMode.Limited) isMoving = (_move.isInMovementCoroutine);
        else isMoving = (_move.moveInputRaw.magnitude != 0 && canMoveSelf && isGrounded);
        return isMoving;
    }

    public bool IsMovingForward()
    {
        if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson) isMovingForward = (_move.moveInputRaw.y > 0 && isMoving);
        else isMovingForward = isMoving; // this allows 3rd person movement
        return isMovingForward;
    }

    public bool IsWalking(bool value)
    {
        //isWalking = (isMoving && !_input.AnalogStickButtonLeftInputHeld());
        isWalking = (isMoving && !_input.AnalogStickButtonLeftInputHeld());
        return isWalking;
    }

    public bool IsSprinting()
    {
        return isSprinting;
    }

    public bool IsSprinting(bool value)
    {
        isSprinting = value;
        return isSprinting;
    }

    public void JustStepped(bool value)
    {
        justStepped = value;
    }

    public bool JustStepped()
    {
        //if (justStepped) Debug.LogWarning("JUST STEPPED");
        return justStepped;
    }
    #endregion

    #region JUMP STATUS
    public bool IsGrounded(bool value)
    {
        wasGrounded = isGrounded;
        isGrounded = (isJumping) ? false : value;
        return isGrounded;
    }
    
    public bool IsJumping(bool value)
    {
        bool wasJumping = isJumping;
        // IF PLAYER IS FALLING OR FRESHLY GROUNDED, THE PLAYER IS NOT JUMPING (EVEN IF THE METHOD CALL CLAIMS THEY ARE)
        if (_jump.jumpMode is PlayerJumpController.JumpMode.Instantaneous) isJumping = ((isGrounded && !wasGrounded) || isFalling || justLanded) ? false : value;
        if (_jump.jumpMode is PlayerJumpController.JumpMode.HoldForHigher) isJumping = _jump.isJumpingLocal;
        //if (isJumping != isJumpingInPreviousFrame) DebugLog("isJumping", isJumping);
        return isJumping;
    }

    public bool IsFalling()
    {
        bool wasFalling = isFalling;
        isFalling = (playerRigidBody.velocity.y < -0.1f && !isGrounded);
        //if (isFalling != wasFalling) DebugLog(" StartedFalling");
        return isFalling;
    }

    public void IsFalling(bool overrideValue)
    {
        isFalling = overrideValue;
    }

    public bool JustLanded()
    {
        if (isGrounded && !wasGrounded) justLanded = true;
        else justLanded = false;
        return justLanded;
    }

    //public bool IsFallingHard()
    //{
    //    isFallingHard = (isFalling && playerRigidBody.velocity.y < -3f);
    //    //DebugLog("isFallingHard", isFallingHard);
    //    return isFallingHard;
    //}

    public bool IsGravitying()
    {
        isGravitying = (!isClimbing && !isMountingOrDismounting && !_jump.isJumpingLocal);
        playerRigidBody.useGravity = isGravitying;
        playerRigidBody.isKinematic = !isGravitying;
        return isGravitying;
    }
    #endregion

    #region INPUT ALLOWANCE STATUS
    public bool CanMoveSelf()
    {
        if (_gameState.isPaused || _gameState.isInMainMenu || _gameState.isRespawning || /*_gameState.isGameEnding ||*/ _madness.goneLoopy || _dialogueDisplay.isShowingDialogue || isMountingOrDismounting || canMoveSelfBlock || isReadingMemo || _gameState.isCutscene) canMoveSelf = false;
        else canMoveSelf = true;
        return canMoveSelf;
    }

    public void CanMoveSelfBlock(bool value)
    {
        canMoveSelfBlock = value;
    }

    public bool CanMoveCamera()
    {
        if (_gameState.isPaused || _gameState.isInMainMenu || _gameState.isRespawning || /*_gameState.isGameEnding ||*/ _madness.goneLoopy || _dialogueDisplay.isShowingDialogue || _gameState.isRadialMenu || isMountingOrDismounting || canMoveCameraBlock || _camera.cameraOverridden || isReadingMemo || _gameState.isCutscene) canMoveCamera = false;
        else canMoveCamera = true;
        return canMoveCamera;
    }

    public void CanMoveCameraBlock(bool value)
    {
        canMoveCameraBlock = value;
    }
    #endregion

    #region CLIMB STATE
    public bool IsClimbing(bool value, GameObject gameObject) // called by LadderScript
    {
        climbObject = gameObject;
        isClimbing = (value);
        return isClimbing;
    }

    public bool IsInClimbZone(bool value, GameObject gameObject)
    {
        isInClimbZone = value;
        //if (!isInClimbZone) IsClimbing(false, null);
        return isInClimbZone;
    }

    public bool IsMountingOrDismounting(bool value)
    {
        isMountingOrDismounting = value;
        return isMountingOrDismounting;
    }
    #endregion

    #region OTHER STATUS
    public bool IsAiming()
    {
        isAiming = ((_input.TriggerLeftInputHeld() || _input.MouseClickRightInputHeld()) && !isSprinting && !_dialogueDisplay.isShowingDialogue && !_gameState.isPaused && !_gameState.isInMainMenu);
        //isAiming = value;
        return isAiming;
    }

    public bool IsReadingMemo(bool value)
    {
        isReadingMemo = value;
        return isReadingMemo; 
    }

    public void IsHoldingPhysicsObject(bool value, GameObject physicsObject)
    {

        heldPhysicsObject = physicsObject;
        isHoldingPhysicsObject = value;
    }

    public bool IsLookingAtInteractableObject()
    {
        if (/*_gameState.isGameEnding ||*/ _dialogueDisplay.isShowingDialogue || _gameState.isCutscene || _gameState.isPaused || _gameState.isInMainMenu) isLookingAtInteractableObject = false;
        return isLookingAtInteractableObject;
    }

    public bool IsLookingAtInteractableObject(bool value)
    {
        if (/*_gameState.isGameEnding ||*/ _dialogueDisplay.isShowingDialogue || _gameState.isCutscene || _gameState.isPaused || _gameState.isInMainMenu) isLookingAtInteractableObject = false;
        else isLookingAtInteractableObject = value;
        return isLookingAtInteractableObject;
    }

    //public bool HasEyeballOfCthulhu()
    //{
    //    if (_playerHandRight == null) return false;
    //    if (_playerHandRight.equippedItemCurrent == null) hasEyeballOfCthulhu = false;
    //    if (RyanMethod.GetComponentFromGameObject<EyeballScript>(_playerHandRight.equippedItemCurrent) != null)
    //    {
    //        if (RyanMethod.GetComponentFromGameObject<EyeballScript>(_playerHandRight.equippedItemCurrent).isCthulhuEyeball) hasEyeballOfCthulhu = true;
    //        else hasEyeballOfCthulhu = false;
    //    }
    //    else hasEyeballOfCthulhu = false;
    //    return hasEyeballOfCthulhu;
    //}
    public bool HasEyeballOfCthulhu(bool value)
    {
        hasEyeballOfCthulhu = value;
        return hasEyeballOfCthulhu;
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent<ClimbZoneScript>(out ClimbZoneScript _climb))
        {
            if (_climb.playerInClimbEnableZone) IsInClimbZone(true, other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent<ClimbZoneScript>(out ClimbZoneScript _climb))
        {
            IsInClimbZone(_climb.playerInClimbEnableZone, null);
        }
    }

    void DebugLog(string s, bool b)
    {
        if (b ==true) Debug.Log($"{s} = {b}");
    }
}