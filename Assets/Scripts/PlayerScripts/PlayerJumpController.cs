using System;
using System.Collections;
using UnityEngine;

public class PlayerJumpController : RyanBehaviour
{
    #region MODES
    public enum JumpMode { Instantaneous, HoldForHigher }
    [SerializeField] public JumpMode jumpMode;
    #endregion

    #region INPUT
    [Header("INPUT")]
    public bool jumpInputPressed;
    public bool jumpInputHeld;
    public bool jumpInputReleased;
    #endregion

    #region JUMP INSTANTANEOUS
    [Header("JUMP INSTANTANEOUS")]
    [Range(0, 50)] public float jumpVelocityInstantaneous;
    #endregion

    #region JUMP HOLD FOR HIGHER
    [Header("JUMP HOLD FOR HIGHER")]
    [Range(0, 5)] public float jumpHeightMin;
    [Range(0, 10)] public float jumpHeightMax;
    float jumpHeightCurrent;
    float jumpHeightInitial;
    [Range(0, 5)] public float jumpTimeMax;
    public AnimationCurve jumpHeightCurve;
    #endregion

    #region COYOTE TIME
    [Header("COYOTE TIME")]
    [Range(0, 5)] public float coyoteTimeMax;
    float coyoteTimeCurrent;
    #endregion

    #region BUFFER TIME
    [Header("BUFFER TIME")]
    [Range(0, 5)] public float bufferTimeMax;
    float bufferTimeCurrent;
    #endregion

    #region DOUBLE JUMP
    [Header("DOUBLE JUMP")]
    public bool canDoubleJump;
    int jumpsRemaining;
    #endregion

    #region MONITORING
    [Header("MONITORING")]
    [HideInInspector] public bool isJumpingLocal;
    [HideInInspector] public Vector3 movementSpeedBeforeJump;
    //float timeSinceJump;
    //bool canJump;
    #endregion

    #region JUMP TIME
    [Header("JUMP TIME")]
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource playerFeetAudioSource;
    AudioClip jumpAudioClip;
    #endregion


    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //void Start()
    //{
    //    base.FindAllTheThings();
    //    SetDefaultValues();
    //    FindStuff();
    //}

    //void SetDefaultValues()
    //{
    //    if (coyoteTimeMax == 0) coyoteTimeMax = 0.125f;
    //    if (bufferTimeMax == 0) bufferTimeMax = 0.125f;
    //}

    //void FindStuff()
    //{
    //    playerFeetAudioSource = playerFeetObject.GetComponent<AudioSource>();
    //    jumpAudioClip = Resources.Load("Sounds/rustleSound") as AudioClip;
    //}

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //CollectJumpInput();
        //CalculateCoyoteTime();
        //CalculateJumpBufferTime();
        //CheckIfCanJump();
        //CalculateJumpCount();
        //CalculateTimeSinceJump();
        //// INSTANTANEOUS JUMP
        //if (jumpMode is JumpMode.Instantaneous) if (canJump && (jumpInputPressed || bufferTimeCurrent > 0)) JumpInstantaneous();
        //// HOLD FOR HIGHER JUMP
        //if (jumpMode is JumpMode.HoldForHigher) if (canJump && (jumpInputPressed || bufferTimeCurrent > 0)) StartCoroutine(ExecutePlayerJump());
    }

    //void CollectJumpInput()
    //{
    //    jumpInputPressed = _input.FaceButtonSouthInputPressed();
    //    jumpInputHeld = _input.FaceButtonSouthInputHeld();
    //    jumpInputReleased = _input.FaceButtonSouthInputReleased();
    //}

    //void CalculateCoyoteTime() // COYOTE TIME IS VALID WHEN IT IS > 0
    //{
    //    // CONDITIONS TO SET COYOTE TIME TO MAX
    //    if (_playerState.isGrounded) coyoteTimeCurrent = coyoteTimeMax;
    //    // CONDITIONS TO DECREASE COYOTE TIME
    //    if (_playerState.isFalling && coyoteTimeCurrent > 0) coyoteTimeCurrent -= Time.deltaTime;
    //    // CONDITIONS TO SET COYOTE TIME TO 0
    //    if (coyoteTimeCurrent < 0 || _playerState.isJumping) coyoteTimeCurrent = 0;
    //}

    //void CalculateJumpBufferTime() // BUFFER TIME IS VALID WHEN IT IS > 0
    //{
    //    // CONDITIONS TO SET BUFFER TIME TO MAX
    //    if (_playerState.isFalling && jumpInputPressed) bufferTimeCurrent = bufferTimeMax;
    //    // CONDITIONS TO DECREASE BUFFER TIME
    //    if (bufferTimeCurrent > 0) bufferTimeCurrent -= Time.deltaTime;
    //    // CONDITIONS TO SET BUFFER TIME TO 0
    //    if (bufferTimeCurrent < 0 || _playerState.isJumping) bufferTimeCurrent = 0;
    //}

    //void CheckIfCanJump()
    //{
    //    canJump = true;
    //    // ACCOUNT FOR INPUT ALLOWANCE
    //    if (!_gameState.canInput || !_playerState.canMoveSelf) canJump = false;
    //    // ACCOUNT FOR POSTURE
    //    if (_playerState.isCrouched) canJump = false;
    //    // ACCOUNT FOR ALREADY BEING JUMPING
    //    if (_playerState.isJumping || isJumpingLocal) canJump = false;
    //    // ACCOUNT FOR GROUNDING
    //    if (!_playerState.isGrounded && coyoteTimeCurrent < 0) canJump = false;
    //    // ACCOUNT FOR AMOUNT OF JUMPS LEFT
    //    if (jumpsRemaining < 1) canJump = false;
    //}

    //void CalculateJumpCount()
    //{
    //    if (_playerState.isGrounded) jumpsRemaining = (canDoubleJump) ? 2 : 1;
    //}

    //void CalculateTimeSinceJump()
    //{
    //    timeSinceJump += Time.fixedDeltaTime;
    //    if (_playerState.isJumping) timeSinceJump = 0;
    //}

    ////~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //IEnumerator ExecutePlayerJump()
    //{
    //    // UPDATE STATE
    //    isJumpingLocal = true;
    //    // UPDATE GRAVITY
    //    playerRigidBody.useGravity = false;
    //    playerRigidBody.isKinematic = true;
    //    // GET PRE-JUMP VELOCITY FOR MOVE SCRIPT TO USE
    //    CalculateJumpHorizontalVelocity();
    //    // JUMP SOUND
    //    playerFeetAudioSource.PlayOneShot(jumpAudioClip);
    //    // GET INITIAL VARIABLES
    //    jumpHeightInitial = playerObject.transform.position.y;
    //    jumpHeightCurrent = jumpHeightInitial;
    //    float jumpTime = 0;
    //    float jumpHeightPreviousFrame = 0;
    //    float jumpHeightIncrement = 0;
    //    float jumpHeightTarget = 0;
    //    while (jumpTime < jumpTimeMax)
    //    {
    //        if (jumpInputHeld || jumpHeightCurrent - jumpHeightInitial < jumpHeightMin)
    //        {
    //            jumpHeightTarget = jumpHeightMax * jumpHeightCurve.Evaluate(jumpTime / jumpTimeMax);
    //            playerObject.transform.position = new Vector3(playerObject.transform.position.x, jumpHeightInitial + jumpHeightTarget, playerObject.transform.position.z);
    //            jumpHeightCurrent = playerObject.transform.position.y;
    //            jumpHeightIncrement = jumpHeightTarget - jumpHeightPreviousFrame;
    //            jumpHeightPreviousFrame = jumpHeightTarget;
    //        }
    //        else if (jumpHeightIncrement > 0.025f)
    //        {
    //            jumpHeightIncrement *= 0.9f;
    //            playerObject.transform.position += new Vector3(0, jumpHeightIncrement, 0);
    //            jumpHeightTarget = jumpHeightMax * jumpHeightCurve.Evaluate(jumpTime / jumpTimeMax);
    //            jumpHeightCurrent = playerObject.transform.position.y;
    //        }
    //        else break;
    //        yield return new WaitForEndOfFrame();
    //        jumpTime += Time.deltaTime;
    //    }
    //    jumpsRemaining--;
    //    // UPDATE STATE
    //    isJumpingLocal = false;
    //    // UPDATE GRAVITY
    //    playerRigidBody.useGravity = true;
    //    playerRigidBody.isKinematic = false;
    //}

    //void JumpInstantaneous()
    //{
    //    // UPDATE STATE
    //    _playerState.IsFalling(false);
    //    _playerState.IsJumping(true);
    //    jumpsRemaining--;
    //    // GET PRE-JUMP VELOCITY FOR MOVE SCRIPT TO USE
    //    CalculateJumpHorizontalVelocity();
    //    // JUMP SOUND
    //    playerFeetAudioSource.PlayOneShot(jumpAudioClip);
    //    // JUMP
    //    playerRigidBody.velocity = Vector3.up * jumpVelocityInstantaneous;
    //}

    //public void CalculateJumpHorizontalVelocity()
    //{
    //    movementSpeedBeforeJump = _move.movementSpeedCurrent;
    //}
}