using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LadderScript : RyanBehaviour
{
    #region PARAMETERS
    [Header("PARAMETERS")]
    float ladderHeight;
    float ladderHeightRounded;
    float ladderWidth;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject ladderMaker;
    GameObject sideRails;
    GameObject sideRailLeft;
    GameObject sideRailRight;
    GameObject rung;
    GameObject ladderClimbZone;
    GameObject ladderTopPlatform;
    GameObject ladderTopSensor;
    GameObject ladderNoClimbZone;
    Transform climbTransform;
    Transform dismountTransformBottom;
    Transform dismountTransformTop;
    GameObject ladderDustObject;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    ClimbZoneScript _ladderInteractEnableMain;
    ClimbZoneScript _ladderInteractEnableTop;
    ClimbZoneScript _ladderInteractDisable;
    #endregion

    #region ZONE STATES
    [Header("ZONE STATES")]
    public bool playerInClimbZone;
    public bool playerInNoClimbZone;
    public bool playerAtTopOfLadder;
    public bool playerAtBottomOfLadder;
    #endregion

    #region CLIMB STATES
    [Header("CLIMB STATES")]
    public bool playerMountingLadder;
    public bool playerOnLadder;
    public bool playerDismountingLadder;
    #endregion

    public AudioSource audioSource;
    public AudioClip slamWithReverbSound;
    public bool ladderLowering;
    public bool ladderLowered;
    public bool ladderLoweredStale;
    float timeSinceMountOrDismount;
    public bool startRaised = true;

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
        FindStuff();
        DefaultValues();
        InterpretLadderMaker();
        GenerateLadder();
        if (startRaised) RaiseLadder();
    }

    void DefaultValues()
    {
        if (ladderHeight == 0) ladderHeight = 1;
        if (climbTransform.localPosition == Vector3.zero) climbTransform.localPosition = new Vector3(0, 0, -1f);//0.075f
        if (dismountTransformBottom.localPosition == Vector3.zero) dismountTransformBottom.localPosition = new Vector3(0, 0, -1.75f);
        if (dismountTransformTop.localPosition == Vector3.zero) dismountTransformTop.localPosition = new Vector3(0, 0, 0.75f);
    }

    void FindStuff()
    {
        ladderMaker = transform.Find("LadderMaker").gameObject;
        sideRails = transform.Find("SideRails").gameObject;
        sideRailLeft = sideRails.transform.Find("SideRailLeft").gameObject;
        sideRailRight = sideRails.transform.Find("SideRailRight").gameObject;
        rung = transform.Find("Rung").gameObject;
        ladderClimbZone = transform.Find("LadderClimbZone").gameObject;
        _ladderInteractEnableMain = ladderClimbZone.GetComponent<ClimbZoneScript>();
        ladderTopPlatform = transform.Find("LadderTopPlatform").gameObject;
        ladderTopSensor = transform.Find("LadderTopSensor").gameObject;
        _ladderInteractEnableTop = ladderTopSensor.GetComponent<ClimbZoneScript>();
        ladderNoClimbZone = transform.Find("LadderNoClimbZone").gameObject;
        _ladderInteractDisable = ladderNoClimbZone.GetComponent<ClimbZoneScript>();
        climbTransform = transform.Find("ClimbTransform");
        dismountTransformBottom = transform.Find("DismountTransformBottom");
        dismountTransformTop = transform.Find("DismountTransformTop");
        audioSource = GetComponent<AudioSource>();
        slamWithReverbSound = Resources.Load<AudioClip>("Sounds/slamWithReverbSound");
        ladderDustObject = RyanMethod.FindGameObjectWithString(transform, "LadderDust");
    }

    void InterpretLadderMaker()
    {
        ladderWidth = ladderMaker.transform.localScale.x;
        ladderHeight = ladderMaker.transform.localScale.y;
        ladderHeightRounded = Mathf.Round(ladderHeight);
        Destroy(ladderMaker);
    }

    void GenerateLadder()
    {
        // ADJUST LADDER WIDTH
        sideRailLeft.transform.localPosition = new Vector3(-ladderWidth / 2, 0.5f, 0);
        sideRailRight.transform.localPosition = new Vector3(ladderWidth / 2, 0.5f, 0);
        rung.transform.localScale = new Vector3(rung.transform.localScale.x, ladderWidth / 2, rung.transform.localScale.z);
        ladderClimbZone.transform.localScale = new Vector3(ladderWidth, ladderClimbZone.transform.localScale.y, ladderClimbZone.transform.localScale.z);
        ladderTopPlatform.transform.localScale = new Vector3(ladderTopPlatform.transform.localScale.x, ladderWidth / 2, ladderTopPlatform.transform.localScale.z);
        ladderTopSensor.transform.localScale = new Vector3(ladderTopSensor.transform.localScale.x, ladderWidth / 2, ladderTopSensor.transform.localScale.z);
        ladderNoClimbZone.transform.localScale = new Vector3(ladderNoClimbZone.transform.localScale.x, ladderWidth / 2, ladderNoClimbZone.transform.localScale.z);
        // ADJUST LADDER HEIGHT
        sideRails.transform.localScale = new Vector3(sideRails.transform.localScale.x, ladderHeightRounded + 0.5f, sideRails.transform.localScale.z);
        ladderClimbZone.transform.localScale = new Vector3(ladderClimbZone.transform.localScale.x, ladderHeightRounded + 1, ladderClimbZone.transform.localScale.z);
        ladderClimbZone.transform.localPosition = new Vector3(0, ladderHeightRounded / 2, ladderClimbZone.transform.localPosition.z);
        ladderTopPlatform.transform.localPosition += new Vector3(0, ladderHeightRounded, 0);
        ladderTopSensor.transform.localPosition += new Vector3(0, ladderHeightRounded, 0);
        ladderNoClimbZone.transform.localPosition += new Vector3(0, ladderHeightRounded, 0);
        dismountTransformTop.localPosition += new Vector3(0, ladderHeightRounded, 0);
        for (int i = 0; i < ladderHeightRounded - 1; i++)
        {
            // ASSIGN RUNG POSITION
            Vector3 rungPosition = new Vector3(transform.position.x, rung.transform.position.y + 1 + i, transform.position.z);
            Instantiate(rung, rungPosition, rung.transform.rotation, transform);
            Material ladderMaterialDefault = rung.GetComponent<MeshRenderer>().material;
            Material ladderMaterialNew = new Material(ladderMaterialDefault);
            rung.GetComponent<MeshRenderer>().material = ladderMaterialNew;
            rung.GetComponent<MeshRenderer>().material.mainTextureOffset += new Vector2(RyanMethod.RandomSign() * Random.value, RyanMethod.RandomSign() * Random.value);
        }
        // NUDGE LADDER AWAY FROM WALL A BIT
        transform.position += sideRailLeft.transform.localScale.z / 2 * -transform.forward;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (timeSinceMountOrDismount < 0.5f) timeSinceMountOrDismount += Time.deltaTime;
        DoLadderThings();
        if (!ladderLowered && ladderLowering) CheckIfLadderIsLowered();
        if (ladderLowering && ladderLowered && !ladderLoweredStale) LadderIsLoweredEffects();
    }

    void DoLadderThings()
    {
        // DETECT IF PLAYER IS AT TOP OR BOTTOM OF LADDER
        playerAtTopOfLadder = (playerObject.transform.position.y >= transform.position.y + ladderHeightRounded);
        playerAtBottomOfLadder = (playerObject.transform.position.y <= transform.position.y + 0.5f);
        // DETECT IF PLAYER IS IN LADDER ENABLE / LADDER DISABLE ZONES
        playerInClimbZone = (_ladderInteractEnableMain.playerInClimbEnableZone || _ladderInteractEnableTop.playerInClimbEnableZone);
        playerInNoClimbZone = _ladderInteractDisable.playerInClimbDisableZone;
        // TRACK STATES
        if (playerInClimbZone && !playerInNoClimbZone && !playerMountingLadder && !playerDismountingLadder && !playerOnLadder && timeSinceMountOrDismount > 0.5f)
        {
            playerMountingLadder = true;
            StartCoroutine(MountOrDismountLadder(true, climbTransform));
        }
        if (playerOnLadder && !playerMountingLadder && timeSinceMountOrDismount > 0.5f)
        {
            // DISMOUNTING AT BOTTOM
            if (_playerState.isGrounded && !playerDismountingLadder && playerAtBottomOfLadder && _move.targetMovementUp.y < 0)
            {
                playerDismountingLadder = true;
                StartCoroutine(MountOrDismountLadder(false, dismountTransformBottom));
            }
            // DISMOUNTING AT TOP
            if (playerAtTopOfLadder && _move.targetMovementUp.y > 0 && _playerState.isClimbing)
            {
                _playerState.IsClimbing(false, null);
                StartCoroutine(MountOrDismountLadder(false, dismountTransformTop));
            }
        }
        if (!playerInClimbZone) playerOnLadder = false;
        ladderTopPlatform.SetActive(!_playerState.isClimbing);
    }

    IEnumerator MountOrDismountLadder(bool mounting, Transform targetTransform)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"LadderScript: MountOrDismountLadder({mounting}, {targetTransform})");
        // UPDATE STATE
        _playerState.IsMountingOrDismounting(true);
        _move.ManageClimbSounds();
        // SET TARGET POSITION
        float targetX = targetTransform.position.x;
        float targetY = (mounting) ? playerObject.transform.position.y : targetTransform.position.y;
        float targetZ = targetTransform.position.z;
        Vector3 targetPosition = new Vector3(targetX, targetY, targetZ);
        float angleToTurnPlayer = Quaternion.Angle(playerObject.transform.rotation, targetTransform.rotation);
        float distanceToMovePlayer = (playerObject.transform.position - targetPosition).magnitude;
        float framesForMount = Mathf.Min(30, Mathf.Max(5, angleToTurnPlayer));
        // MOVE TOWARD TARGET POSITION
        //while (Mathf.Abs((playerObject.transform.position.z - targetZ)) >= angleToTurnPlayer / 30 || Mathf.Abs((playerObject.transform.position.x - targetX)) >= angleToTurnPlayer / 30 || Mathf.Abs(Quaternion.Dot(playerObject.transform.rotation, targetTransform.rotation)) <= angleToTurnPlayer / 30)
        while ((playerObject.transform.position - targetPosition).magnitude > distanceToMovePlayer / framesForMount || Quaternion.Angle(playerObject.transform.rotation, targetTransform.rotation) > angleToTurnPlayer / framesForMount)
        {
            yield return new WaitForEndOfFrame();
            playerObject.transform.position = Vector3.MoveTowards(playerObject.transform.position, targetPosition, distanceToMovePlayer / framesForMount);
            playerObject.transform.rotation = Quaternion.RotateTowards(playerObject.transform.rotation, targetTransform.rotation, angleToTurnPlayer / framesForMount);
        }
        // MOVE TO TARGET POSITION
        playerObject.transform.position = new Vector3(targetX, targetY, targetZ);
        playerObject.transform.rotation = targetTransform.rotation;
        // UPDATE STATE
        if (mounting) _playerState.IsClimbing(true, this.gameObject);
        else _playerState.IsClimbing(false, null);
        playerMountingLadder = false;
        playerDismountingLadder = false;
        playerOnLadder = mounting;
        // UPDATE STATE
        _playerState.IsMountingOrDismounting(false);
        timeSinceMountOrDismount = 0;
    }

    public void LowerLadder()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning("LadderScript: LowerLadder()");
        ladderLowering = true;
        audioSource.pitch = 0.375f;
        if (_dream.dreamCurrent is CthulhuDreamScript.Dream.Dream4) _task.MoveObjectToPosition(this.gameObject, new Vector3(transform.position.x, 0, transform.position.z), 30);
        else _task.MoveObjectToPosition(this.gameObject, new Vector3(transform.position.x, 0, transform.position.z), 60);
    }

    public void RaiseLadder()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning("LadderScript: RaiseLadder()");
        _task.MoveObjectToPosition(this.gameObject, new Vector3(transform.position.x, transform.parent.position.y, transform.position.z), 1);
        LadderLowered(false);
    }

    public void CheckIfLadderIsLowered()
    {
        if (transform.position.y <= 0) LadderLowered(true);
    }

    public void LadderLowered(bool value)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"LadderScript: LadderLowered({value})");
        ladderLowered = value;
    }

    public void LadderIsLoweredEffects()
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning("LadderScript: LadderIsLoweredEffects()");
        ladderLowering = false;
        ladderLoweredStale = true;
        audioSource.PlayOneShot(slamWithReverbSound);
        _cameraShake.CameraShakeInstantaneous(1.5f, 0.25f);
        CreateDustOnLadderBottom();
    }

    public void CreateDustOnLadderBottom()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"LadderScript: CreateDustOnLadderBottom()");
        ladderDustObject.SetActive(true);
    }
}