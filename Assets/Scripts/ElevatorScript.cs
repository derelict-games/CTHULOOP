using System;
using System.Collections;
using UnityEngine;
using static ElevatorScript;

public class ElevatorScript : RyanBehaviour
{
    #region STATES
    [Header("STATES")]
    public bool doorMoving;
    public bool elevatorMoving;
    bool elevatorMoveCoroutineRunning;
    bool playerInElevatorInteractZone;
    [SerializeField] public enum DoorState { Open, Closed, Opening, Closing }
    public DoorState doorState;
    #endregion
    public GameObject invisibleWallObject;

    #region GAMEOBJECTS
    [Header("GAMEOBJECTS")]
    GameObject elevatorDoorInnerLeft;
    GameObject elevatorDoorInnerRight;
    //GameObject[] elevatorDoorsOuterLeft;
    //GameObject[] elevatorDoorsOuterRight;
    GameObject elevatorControls;
    //GameObject elevatorButton1;
    //GameObject elevatorButton2;
    //GameObject elevatorButton3;
    //GameObject elevatorButtonDoorOpen;
    //GameObject elevatorButtonDoorClose;
    GameObject elevatorButtonUp;
    GameObject elevatorButtonDown;
    //public GameObject invisibleWallObject;
    GameObject[] elevatorSummonButtonControls;
    GameObject[] elevatorSummonButtons;
    //GameObject elevatorShaftWalls;
    //GameObject elevatorShaftTopBar;
    #endregion

    #region PARAMETERS
    [Header("PARAMETERS")]
    [Range(0, 0.1f)] public float doorMoveSpeed;
    [Range(0, 10f)] public float elevatorTravelSpeed = 0.1f;
    float doorPositionOpen;
    float doorPositionClosed;
    #endregion

    #region FLOORS
    [Header("FLOORS")]
    public GameObject[] floors;
    public int currentFloor;
    float[] floorHeights;
    int totalFloors;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource elevatorAudioSource;
    AudioClip elevatorTravelSound;
    AudioClip elevatorArrivalSound;
    AudioClip elevatorOpenSound;
    AudioClip elevatorCloseSound;
    //AudioClip severanceGlitchSound;
    #endregion

    GameObject playerInElevatorSensor;
    InteractEnableZoneScript _interact;
    float elevatorHeight;
    [HideInInspector] public Vector3 elevatorPositionInitial;
    bool finalStuffHidden;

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
        StartCoroutine(DoorMoveCoroutine(doorPositionOpen, doorMoveSpeed));
        elevatorPositionInitial = transform.position;
        invisibleWallObject.SetActive(false);
    }

    void FindStuff()
    {
        // FLOORS
        totalFloors = floors.Length;
        floorHeights = new float[totalFloors];
        for (int i = 0; i < totalFloors; i++)
        {
            floorHeights[i] = floors[i].transform.position.y;
        }
        FindCurrentFloor();
        // DOORS
        elevatorDoorInnerLeft = transform.Find("ElevatorDoorInnerLeft").gameObject;
        elevatorDoorInnerRight = transform.Find("ElevatorDoorInnerRight").gameObject;
        //elevatorDoorsOuterLeft = new GameObject[totalFloors];
        //elevatorDoorsOuterRight = new GameObject[totalFloors];
        //elevatorDoorsOuterLeft[0] = transform.Find("ElevatorDoorOuterLeft").gameObject;
        //elevatorDoorsOuterRight[0] = transform.Find("ElevatorDoorOuterRight").gameObject;
        invisibleWallObject = RyanMethod.FindGameObjectWithString(transform, "InvisibleWall");
        // DOOR POSITIONS
        doorPositionClosed = elevatorDoorInnerRight.transform.localPosition.x;
        doorPositionOpen = elevatorDoorInnerRight.transform.localPosition.x + elevatorDoorInnerRight.transform.localScale.x - 0.5f;
        // AUDIO
        elevatorAudioSource = GetComponent<AudioSource>();
        elevatorTravelSound = Resources.Load("Sounds/elevatorTravelSound") as AudioClip;
        elevatorArrivalSound = Resources.Load("Sounds/elevatorArrivalSound") as AudioClip;
        elevatorOpenSound = Resources.Load("Sounds/elevatorOpenSound") as AudioClip;
        elevatorCloseSound = Resources.Load("Sounds/elevatorCloseSound") as AudioClip;
        //severanceGlitchSound = Resources.Load("Sounds/SeveranceGlitchSound") as AudioClip;
        // WALLS
        //elevatorShaftWalls = transform.Find("ElevatorShaftWalls").gameObject;
        //elevatorHeight = elevatorShaftWalls.transform.localScale.y; // ELEVATOR HEIGHT
        //elevatorShaftWalls.transform.localScale = new Vector3(elevatorShaftWalls.transform.localScale.x, floorHeights[totalFloors - 1] + transform.localScale.y + 2.5f, elevatorShaftWalls.transform.localScale.z);
        //elevatorShaftWalls.transform.parent = null;
        // TOP BAR
        //elevatorShaftTopBar = transform.Find("ElevatorShaftTopBar").gameObject;
        //for (int i = 1; i < totalFloors; i++)
        //{
        //    GameObject elevatorShaftTopBarClone = Instantiate(elevatorShaftTopBar, this.transform);
        //    elevatorShaftTopBarClone.transform.position = new Vector3(elevatorShaftTopBarClone.transform.position.x, (floorHeights[i] + floorHeights[i - 1] + elevatorHeight) / 2, elevatorShaftTopBarClone.transform.position.z);
        //    elevatorShaftTopBarClone.transform.localScale = new Vector3(elevatorShaftTopBarClone.transform.localScale.x, ((floorHeights[i] - floorHeights[i - 1]) - elevatorHeight), elevatorShaftTopBarClone.transform.localScale.z);
        //}
        //Destroy(elevatorShaftTopBar);
        // CONTROLS
        elevatorControls = transform.Find("ElevatorControls").gameObject;
        //elevatorButton1 = elevatorControls.transform.Find("ElevatorButton1").gameObject;
        //elevatorButton2 = elevatorControls.transform.Find("ElevatorButton2").gameObject;
        //elevatorButton3 = elevatorControls.transform.Find("ElevatorButton3").gameObject;
        //elevatorButtonDoorOpen = elevatorControls.transform.Find("ElevatorButtonDoorOpen").gameObject;
        //elevatorButtonDoorClose = elevatorControls.transform.Find("ElevatorButtonDoorClose").gameObject;
        elevatorButtonUp = elevatorControls.transform.Find("ElevatorButtonUp").gameObject;
        elevatorButtonDown = elevatorControls.transform.Find("ElevatorButtonDown").gameObject;
        ReplicateElevatorSummonButtons();
        playerInElevatorSensor = transform.Find("PlayerInElevatorSensor").gameObject;
        _interact = playerInElevatorSensor.GetComponent<InteractEnableZoneScript>();
    }

    void ReplicateElevatorSummonButtons()
    {
        //elevatorSummonButtonControls = new GameObject[totalFloors];
        //elevatorSummonButtonControls[0] = transform.Find("ElevatorSummonControls").gameObject;
        //elevatorSummonButtons = new GameObject[totalFloors];
        //elevatorSummonButtons[0] = elevatorSummonButtonControls[0].transform.Find("ElevatorButtonSummon").gameObject;
        //elevatorSummonButtonControls[0].transform.parent = elevatorShaftWalls.transform;
        //float x = elevatorDoorInnerLeft.transform.localScale.x / elevatorShaftWalls.transform.lossyScale.x;
        //float y = elevatorDoorInnerLeft.transform.localScale.y / elevatorShaftWalls.transform.lossyScale.y;
        //float z = elevatorDoorInnerLeft.transform.localScale.z / elevatorShaftWalls.transform.lossyScale.z;
        //for (int i = 1; i < totalFloors; i++)
        //{
        //    elevatorSummonButtonControls[i] = Instantiate(elevatorSummonButtonControls[0], elevatorSummonButtonControls[0].transform.position + Vector3.up * (floorHeights[i] - floorHeights[0]), elevatorSummonButtonControls[0].transform.rotation, elevatorShaftWalls.transform);
        //    elevatorSummonButtons[i] = elevatorSummonButtonControls[i].transform.Find("ElevatorButtonSummon").gameObject;
        //    //elevatorDoorsOuterLeft[i] = Instantiate(elevatorDoorsOuterLeft[0], elevatorDoorsOuterLeft[0].transform.position + Vector3.up * (floorHeights[i] - floorHeights[0]), elevatorDoorsOuterLeft[0].transform.rotation, elevatorShaftWalls.transform);
        //    //elevatorDoorsOuterRight[i] = Instantiate(elevatorDoorsOuterRight[0], elevatorDoorsOuterRight[0].transform.position + Vector3.up * (floorHeights[i] - floorHeights[0]), elevatorDoorsOuterRight[0].transform.rotation, elevatorShaftWalls.transform);
            
        //    //elevatorDoorsOuterLeft[i].transform.localScale = new Vector3(x, y, z);
        //    //elevatorDoorsOuterRight[i].transform.localScale = new Vector3(x, y, z);
        //}
        ////elevatorDoorsOuterLeft[0].transform.parent = elevatorShaftWalls.transform;
        ////elevatorDoorsOuterRight[0].transform.parent = elevatorShaftWalls.transform;
        ////elevatorDoorsOuterLeft[0].transform.localScale = new Vector3(x, y, z);
        ////elevatorDoorsOuterRight[0].transform.localScale = new Vector3(x, y, z);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CheckIfPlayerInElevatorInteractZone();
        if (playerInElevatorInteractZone)
        {
            //if (elevatorButton1.GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning) ElevatorMoveToFloor(1, elevatorTravelSpeed, true);
            //if (elevatorButton2.GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning) ElevatorMoveToFloor(2, elevatorTravelSpeed, true);
            //if (elevatorButton3.GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning) ElevatorMoveToFloor(3, elevatorTravelSpeed, true);
            //if (elevatorButtonDoorOpen.GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning && !doorOpen) StartCoroutine(DoorMove(doorPositionOpen, doorMoveSpeed));
            //if (elevatorButtonDoorClose.GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning && !doorClosed) StartCoroutine(DoorMove(doorPositionClosed, doorMoveSpeed));
            if (elevatorButtonUp.GetComponent<InteractableItemScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning && currentFloor < totalFloors) ElevatorMoveToFloor(currentFloor + 1, elevatorTravelSpeed, true);
            if (elevatorButtonDown.GetComponent<InteractableItemScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning && currentFloor > 1) ElevatorMoveToFloor(currentFloor - 1, elevatorTravelSpeed, true);
        }
        StateCollector();
        //for (int i = 0; i < totalFloors; i++)
        //{
        //    if (elevatorSummonButtons[i].GetComponent<InteractTriggerScript>().isInteracted && !doorMoving && !elevatorMoveCoroutineRunning)
        //    {
        //        ElevatorMoveToFloor(i + 1, elevatorTravelSpeed, false);
        //    }
        //}
        //if (Input.GetKeyDown(KeyCode.Keypad1) && !doorMoving && !elevatorMoveCoroutineRunning) ElevatorMoveToHeight(20, elevatorTravelSpeed);
        //if (Input.GetKeyDown(KeyCode.Keypad2) && !doorMoving && !elevatorMoveCoroutineRunning) ElevatorMoveToDistance(20, elevatorTravelSpeed);
    }

    void CheckIfPlayerInElevatorInteractZone()
    {
        playerInElevatorInteractZone = _interact.playerInInteractEnableZone;
    }

    void StateCollector()
    {
        //doorOpen = (elevatorDoorInnerRight.transform.localPosition.x == doorPositionOpen);
        //doorClosed = (elevatorDoorInnerRight.transform.localPosition.x == doorPositionClosed);
        //doorMoving = (doorOpening || doorClosing);
        float doorPositionCurrent = elevatorDoorInnerRight.transform.localPosition.x;
        if (doorPositionCurrent == doorPositionOpen) doorState = DoorState.Open;
        if (doorPositionCurrent == doorPositionClosed) doorState = DoorState.Closed;
        doorMoving = (doorState is DoorState.Opening || doorState is DoorState.Closing);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public IEnumerator DoorMoveCoroutine(float doorPositionTarget, float doorMoveSpeed)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ElevatorScript: DoorMoveCoroutine({doorPositionTarget})");
        elevatorAudioSource.Stop();
        if (doorPositionTarget == doorPositionOpen)
        {
            // UPDATE STATE
            doorState = DoorState.Opening;
            // PLAY AUDIO
            elevatorAudioSource.PlayOneShot(elevatorOpenSound);
        }
        if (doorPositionTarget == doorPositionClosed)
        {
            // UPDATE STATE
            doorState = DoorState.Closing;
            // PLAY AUDIO
            elevatorAudioSource.PlayOneShot(elevatorCloseSound);
        }
        // FIND TARGET POSITION
        Vector3 targetLocalPosition = new Vector3(doorPositionTarget, elevatorDoorInnerRight.transform.localPosition.y, elevatorDoorInnerRight.transform.localPosition.z);
        // MOVE DOORS TOWARD TARGET POSITIONS
        while ((elevatorDoorInnerRight.transform.localPosition - targetLocalPosition).magnitude >= doorMoveSpeed)
        {
            yield return new WaitForEndOfFrame();
            Vector3 lerpedLocalPosition = Vector3.MoveTowards(elevatorDoorInnerRight.transform.localPosition, targetLocalPosition, doorMoveSpeed);
            MoveDoorsToPosition(lerpedLocalPosition);
        }
        // MOVE DOORS TO TARGET POSITIONS
        MoveDoorsToPosition(targetLocalPosition);
        StateCollector();
    }

    void MoveDoorsToPosition(Vector3 targetLocalPosition)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ElevatorScript: MoveDoorsToPosition({targetLocalPosition})");
        elevatorDoorInnerRight.transform.localPosition = targetLocalPosition;
        elevatorDoorInnerLeft.transform.localPosition = new Vector3(-targetLocalPosition.x, elevatorDoorInnerLeft.transform.localPosition.y, elevatorDoorInnerLeft.transform.localPosition.z);
        //elevatorDoorsOuterRight[currentFloor - 1].transform.localPosition = new Vector3(targetLocalPosition.x, elevatorDoorsOuterRight[currentFloor - 1].transform.localPosition.y, elevatorDoorsOuterRight[currentFloor - 1].transform.localPosition.z);
        //elevatorDoorsOuterLeft[currentFloor - 1].transform.localPosition = new Vector3(-targetLocalPosition.x, elevatorDoorsOuterLeft[currentFloor - 1].transform.localPosition.y, elevatorDoorsOuterLeft[currentFloor - 1].transform.localPosition.z);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FindCurrentFloor()
    {
        currentFloor = Array.IndexOf(floorHeights, transform.position.y) + 1;
    }

    public void ElevatorMoveToHeight(float targetHeight, float moveSpeed, bool playerInElevator)
    {
        if (targetHeight == transform.position.y) 
        {
            if (doorState is DoorState.Closed) DoorMoveCoroutine(doorPositionOpen, doorMoveSpeed);
            return;
        }
        StartCoroutine(ElevatorMove(targetHeight, playerInElevator));
    }

    public void ElevatorMoveToFloor(int targetFloor, float moveSpeed, bool playerInElevator)
    {
        if (currentFloor == targetFloor)
        {
            if (doorState is DoorState.Closed) DoorMoveCoroutine(doorPositionOpen, doorMoveSpeed);
            return;
        }
        float targetHeight = floorHeights[targetFloor - 1];
        StartCoroutine(ElevatorMove(targetHeight, playerInElevator));
    }

    public void ElevatorMoveToDistance(float targetMoveDistance, float moveSpeed, bool playerInElevator)
    {
        if (targetMoveDistance == 0)
        {
            if (doorState is DoorState.Closed) DoorMoveCoroutine(doorPositionOpen, doorMoveSpeed);
            return;
        }
        float targetHeight = transform.position.y + targetMoveDistance;
        StartCoroutine(ElevatorMove(targetHeight, playerInElevator));
    }

    public IEnumerator ElevatorMove(float targetHeight, bool playerInElevator)
    {
        // UPDATE STATE
        elevatorMoveCoroutineRunning = true;
        _gameState.CanRespawn(false);
        if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.GameStart) _gameController.ElevatorStart();
        if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.LoopFinal) PrepFinalDescent();
        ElevatorStartCthuloop();
        // DISALLOW PLAYER FROM LEAVING
        invisibleWallObject.SetActive(true);
        _move.moveStyle = PlayerMovementScript.MoveStyle.Translate;
        // FIND TARGET ELEVATOR POSITION
        Vector3 targetPosition = new Vector3(transform.position.x, targetHeight, transform.position.z);
        // FIND MOVE DIRECTION FOR TARGET POSITION
        int moveDirection = (int)Mathf.Sign(targetHeight - transform.position.y);
        // MAKE PLAYER A CHILD OF THE ELEVATOR
        if (playerInElevator) playerObject.transform.parent = this.transform;
        // CLOSE DOOR (IF NEEDED)
        if (doorState is not DoorState.Closed) StartCoroutine(DoorMoveCoroutine(doorPositionClosed, doorMoveSpeed));
        // WAIT FOR DOOR TO CLOSE
        while (doorState is not DoorState.Closed) yield return new WaitForEndOfFrame();
        // PAUSE AFTER DOOR CLOSE
        yield return new WaitForSeconds(1);
        // UPDATE STATE
        elevatorMoving = true;
        // PLAY AUDIO
        elevatorAudioSource.Stop();
        elevatorAudioSource.loop = true;
        elevatorAudioSource.clip = elevatorTravelSound;
        elevatorAudioSource.Play();
        // MOVE ELEVATOR TOWARD TARGET POSITION
        while ((transform.position - targetPosition).magnitude >= elevatorTravelSpeed)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, elevatorTravelSpeed);
            // SHAKE CAMERA TO SHOW THAT ELEVATOR IS MOVING
            if (playerInElevator) _cameraShake.CameraShakeContinuous(0.1f);
            yield return new WaitForEndOfFrame();
            if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.LoopFinal)
            {
                if (transform.position.y < -0 && transform.position.y > -100) ModifyElevatorTravelSpeed(0.5f, 0.01f);
                if (transform.position.y < -100 && transform.position.y > -425)
                {
                    ModifyElevatorTravelSpeed(1, 0.01f);
                    if (!finalStuffHidden) HideFinalStuff();
                }
                if (transform.position.y < -425)
                {
                    ModifyElevatorTravelSpeed(0.075f, 0.05f);
                }
            }
            else
            {
                if ((transform.position.y - targetHeight) < 25) ModifyElevatorTravelSpeed(0.025f, 0.025f);
            }
        }
        if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.LoopFinal) _task.Fade(RyanMethod.FindGameObjectWithString("EndpositionPanel"), 0, 60 * 15);
        // MOVE ELEVATOR TO TARGET POSITION
        transform.position = targetPosition;
        // PLAY AUDIO
        elevatorAudioSource.Stop();
        elevatorAudioSource.loop = false;
        elevatorAudioSource.PlayOneShot(elevatorArrivalSound);
        // MAKE PLAYER NOT A CHILD OF THE ELEVATOR
        if (playerInElevator) playerObject.transform.parent = null;
        // ALLOW PLAYER TO LEAVE
        invisibleWallObject.SetActive(false);
        // UPDATE STATE
        elevatorMoving = false;
        // SEVERANCE AUDIO
        //if (playerInElevator) playerHeadObject.GetComponent<AudioSource>().PlayOneShot(severanceGlitchSound);
        //yield return new WaitForSeconds(1.5f);
        // FOV WARP
        //if (playerInElevator) StartCoroutine(SeveranceFOVWarp());
        // PAUSE BEFORE OPENING DOOR
        yield return new WaitForSeconds(3);
        // UPDATE STATE
        elevatorMoveCoroutineRunning = false;
        // OPEN DOOR
        StartCoroutine(DoorMoveCoroutine(doorPositionOpen, doorMoveSpeed));
        // FIND AND RECORD CURRENT FLOOR
        FindCurrentFloor();
        _move.moveStyle = PlayerMovementScript.MoveStyle.RigidBodyPosition;
        if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.GameStart) _gameController.ElevatorEnd();
        if (_spawn.checkpointCurrent is SpawnScript.Checkpoint.LoopFinal)
        {
            _spawn.UpdateCheckpoint(SpawnScript.Checkpoint.GameEnd);
            _gameState.CanRespawn(true);
        }
    }

    void ElevatorStartCthuloop()
    {
        elevatorButtonUp.GetComponent<InteractableItemScript>().blockInteractionOverride = true;
        elevatorButtonDown.GetComponent<InteractableItemScript>().blockInteractionOverride = true;
    }

    void ModifyElevatorTravelSpeed(float speedTarget, float lerpSpeed)
    {
        elevatorTravelSpeed = Mathf.Lerp(elevatorTravelSpeed, speedTarget, lerpSpeed);
    }

    void PrepFinalDescent()
    {
        RyanMethod.FindGameObjectWithString("LoopPlatformGround").GetComponent<Collider>().enabled = false;
        _weather.ShowClouds(false);
        _weather.ApplyThunderLowPassFilter(true, 500);
        ParticleSystem particleSystem = cthulhuObject.transform.Find("Fog (Cthulhu)").GetComponent<ParticleSystem>();
        ParticleSystem.MainModule mainModule = particleSystem.main;
        mainModule.simulationSpace = ParticleSystemSimulationSpace.World;
    }

    void HideFinalStuff()
    {
        RyanMethod.FindGameObjectWithString("CavernSkybox (Loop)").SetActive(false);
        RyanMethod.FindGameObjectWithString("CavernSkybox (Square)").SetActive(false);
        RyanMethod.FindGameObjectWithString("Stalagmites").SetActive(false);
        finalStuffHidden = true;
    }

    //IEnumerator SeveranceFOVWarp()
    //{
    //    // WARP OUT
    //    _camera.FOVOverride = 179;
    //    _camera.FOVLerpSpeedOverride = 1;
    //    while (cameraObject.GetComponent<Camera>().fieldOfView < _camera.FOVOverride - 1) yield return new WaitForEndOfFrame();
    //    // WARP IN
    //    _camera.FOVOverride = _camera.FOVDefault;
    //    _camera.FOVLerpSpeedOverride = 1;
    //    while (cameraObject.GetComponent<Camera>().fieldOfView < _camera.FOVOverride - 1) yield return new WaitForEndOfFrame();
    //    // SET OVERRIDES TO 0
    //    _camera.FOVOverride = 0;
    //    _camera.FOVLerpSpeedOverride = 0;
    //}
}