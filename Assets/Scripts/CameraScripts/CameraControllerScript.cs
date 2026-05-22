using System.Collections;
using UnityEngine;

public class CameraControllerScript : RyanBehaviour
{
    [HideInInspector] public Camera cameraComponent;
    
    #region MODES

    public enum CameraMode { FirstPerson, ThirdPerson, BirdsEye }
    [SerializeField] public CameraMode cameraMode;

    public enum CameraSubMode { Omniscient, Limited }
    [SerializeField] public CameraSubMode cameraSubMode;

    public enum CameraUpdateMode { Update, FixedUpdate }
    public CameraUpdateMode cameraUpdateMode;

    //public enum ProjectionMode { Perspective, Orthographic }
    //[SerializeField] public ProjectionMode projectionMode;
    #endregion

    #region REFERENCE OBJECTS
    [Header("REFERENCE OBJECTS")]
    GameObject marker;
    GameObject cameraTargetObject;
    [HideInInspector] public GameObject cameraRotationTargetHorizontal;
    GameObject cameraRotationTargetVertical;
    GameObject cameraNominalPositionObject;
    GameObject cameraContainer;
    #endregion

    #region INPUT
    [Header("INPUT")]
    public Vector2 cameraInputVector;
    #endregion

    #region MODE SWITCH TEST
    [Header("MODE SWITCH TEST")]
    public bool changeTo1stPersonOmniscient;
    public bool changeTo1stPersonLimited;
    public bool changeTo3rdPersonOmniscient;
    public bool changeTo3rdPersonLimited;
    public bool changeToBirdsEyeOmniscient;
    public bool changeToBirdsEyeLimited;
    #endregion

    #region CAMERA ANGLE
    [Header("CAMERA ANGLE")]
    public float cameraAngleHorizontalCurrent;
    public float cameraAngleVerticalCurrent;
    float cameraAngleVerticalMin;
    float cameraAngleVerticalMax;
    [Range(-90, 0)] public float cameraAngleVerticalMinFirstPerson;
    [Range(0, 90)] public float cameraAngleVerticalMaxFirstPerson;
    [Range(-90, 0)] public float cameraAngleVerticalMinThirdPerson;
    [Range(0, 90)] public float cameraAngleVerticalMaxThirdPerson;
    [Range(-90, 0)] public float cameraAngleVerticalMinBirdsEye;
    [Range(0, 90)] public float cameraAngleVerticalMaxBirdsEye;
    #endregion

    #region CAMERA SPEED
    [Header("CAMERA SPEED")]
    [Range(0, 100)] public float cameraRotateSpeedHorizontal;
    [Range(0, 100)] public float cameraRotateSpeedVertical;
    [Range(0, 100)] public float cameraSpeedZooming;
    float cameraSpeedMultiplier;
    [Range(0, 1f)] public float cameraSpeedMultiplierAiming;
    [Range(0, 1f)] public float cameraSpeedMultiplierAtExtremeAngleMin = 0.5f;
    float cameraSpeedMultiplierAtExtremeAngle;
    #endregion

    #region CAMERA ACCELERATION
    [Header("CAMERA ACCELERATION")]
    [Range(0, 1f)] public float cameraAccelerationMultiplierMin;
    [Range(0, 60f)] public float framesTillMaxAcceleration;
    public float cameraAccelerationMultiplierCurrent;
    float framesElapsedUsingCamera;
    #endregion

    #region FIELD OF VIEW
    [Header("FIELD OF VIEW")]
    [Range(0, 100)] public float FOVDefault;
    [Range(0, 100)] public float FOVSprinting;
    [Range(0, 100)] public float FOVAiming;
    public float FOVOverride;
    [Range(0, 10f)] public float FOVLerpSpeedDefault;
    [Range(0, 10f)] public float FOVLerpSpeedSprinting;
    [Range(0, 10f)] public float FOVLerpSpeedAiming;
    [HideInInspector] public float FOVLerpSpeedOverride;
    [HideInInspector] public float FOVCurrentVertical;
    [HideInInspector] public float FOVCurrentHorizontal;
    #endregion 

    #region CAMERA OFFSET
    [Header("CAMERA OFFSET")]
    [Range(1, 25)] public float cameraDistanceFromTargetMin;
    [Range(1, 25)] public float cameraDistanceFromTargetMax;
    public float cameraDistanceFromTargetCurrent;
    [Range(1, 50)] public float cameraOrthographicSizeMin;
    [Range(1, 50)] public float cameraOrthographicSizeMax;
    public float cameraOrthographicSizeCurrent;
    Vector3 initialOffsetVector;
    #endregion

    #region CAMERA NUDGE
    [Header("CAMERA NUDGE")]
    [Range(0, 10)] public float cameraNudgeRange;
    [Range(0, 1)] public float cameraNudgeLerpSpeed; // 0.0125
    bool useCameraNudge;
    GameObject cameraNudgeObject;
    Vector3 cameraNudgeTargetPosition;
    #endregion

    #region CAMERA LAG
    [Header("CAMERA LAG")]
    [Range(0, 1f)] public float cameraLagLerpSpeedMax; // 0.0025
    [Range(0, 1f)] public float cameraLagStrengthX; // 0.0025
    [Range(0, 1f)] public float cameraLagStrengthY; // 0.01
    [Range(0, 1f)] public float cameraLagStrengthZ; // 0.0025
    bool useCameraLag;
    GameObject cameraLagObject;
    [HideInInspector] public GameObject cameraTargetNominalObject;
    GameObject cameraResultantObject;
    Vector3 cameraLagTargetPositionRaw;
    Vector3 cameraLagTargetPositionAxised;
    #endregion

    #region CAMERA LOOKAHEAD
    [Header("CAMERA LOOKAHEAD")]
    [Range(0, 10)] public float cameraLookaheadDistance;
    [Range(0, 1f)] public float cameraLookaheadLerpSpeed; // 0.0025
    [Range(0, 1f)] public float cameraLookaheadStrengthX; // 0.0025
    [Range(0, 1f)] public float cameraLookaheadStrengthY; // 0
    [Range(0, 1f)] public float cameraLookaheadStrengthZ; // 0.0025
    bool useCameraLookahead;
    GameObject cameraLookaheadObject;
    GameObject cameraReferenceObjectContainer;
    Vector3 cameraLookaheadTargetPositionRaw;
    Vector3 cameraLookaheadTargetPositionAxised;
    #endregion

    #region CAMERA OVERRIDE
    [Header("CAMERA OVERRIDE")]
    public bool cameraOverridden;
    bool temporarilyInThirdPersonLimited;
    bool isThirdPersonAiming;
    #endregion

    #region CAMERA DEFAULT TRANSFORMS
    [Header("CAMERA DEFAULT TRANSFORMS")]
    Transform thirdPersonOmniscientDefaultTransform;
    Transform thirdPersonLimitedDefaultTransform;
    Transform thirdPersonLimitedAimTransform;
    Transform birdsEyeDefaultTransform;
    #endregion

    #region FIRST-PERSON LIMITED CAMERA
    [Header("FIRST-PERSON LIMITED CAMERA")]
    [Range(0, 1f)] public float firstPersonLimitedCameraInputThreshold;
    [Range(0, 1)] public float firstPersonLimitedCameraMoveTime;
    float firstPersonLimitedCameraMoveAngle;
    bool canFirstPersonLimitedMovement;
    public bool firstPersonLimitedCameraMoving;
    GameObject cameraOVERRIDETargetObject;
    #endregion

    #region OTHER
    [Header("OTHER")]
    bool playerIsVisible;
    #endregion

    Vector3 thirdPersonLimitedOffsetDefault;
    Transform lookAtCthulhuTransform;
    Transform horizontalTurnTransform;
    Transform verticalTurnTransform;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        FindStuff();
        SetDefaultValues();
        CreateCameraObjects();
        CameraInitialization();
        //cameraLagTargetPositionUniaxial = playerHeadObject.transform.position;
    }

    void FindStuff()
    {
        cameraComponent = GetComponent<Camera>();
        cameraTargetObject = (playerHeadObject != null) ? playerHeadObject : playerObject;
        thirdPersonLimitedDefaultTransform = RyanMethod.FindGameObjectWithString(playerHeadObject.transform, "ThirdPersonLimitedDefaultTransform").transform;
        thirdPersonLimitedAimTransform = RyanMethod.FindGameObjectWithString(thirdPersonLimitedDefaultTransform, "ThirdPersonLimitedAimTransform").transform;
        thirdPersonOmniscientDefaultTransform = RyanMethod.FindGameObjectWithString(playerObject.transform, "ThirdPersonOmniscientDefaultTransform").transform;
        birdsEyeDefaultTransform = RyanMethod.FindGameObjectWithString(playerObject.transform, "BirdsEyeDefaultTransform").transform;
        cameraOVERRIDETargetObject = RyanMethod.FindGameObjectWithString("CameraTargetTransform");
        cameraOVERRIDETargetObject.transform.parent = null;
        thirdPersonLimitedOffsetDefault = thirdPersonLimitedDefaultTransform.position - cameraTargetObject.transform.position;
        lookAtCthulhuTransform = RyanMethod.FindGameObjectWithString("LookingAtCthulhuTransform").transform;
    }

    void SetDefaultValues()
    {
        if (cameraLookaheadDistance == 0) cameraLookaheadDistance = 0;
        if (cameraLookaheadStrengthX == 0) cameraLookaheadStrengthX = 0;
        if (cameraLookaheadStrengthY == 0) cameraLookaheadStrengthY = 0;
        if (cameraLookaheadStrengthZ == 0) cameraLookaheadStrengthZ = 0;
        if (cameraNudgeRange == 0) cameraNudgeRange = 1;
        if (cameraNudgeLerpSpeed == 0) cameraNudgeLerpSpeed = 0.1f;
        if (cameraDistanceFromTargetMin == 0) cameraDistanceFromTargetMin = 2.5f;
        if (cameraDistanceFromTargetMax == 0) cameraDistanceFromTargetMax = 15;
        if (cameraRotateSpeedHorizontal == 0) cameraRotateSpeedHorizontal = 50;
        if (cameraRotateSpeedVertical == 0) cameraRotateSpeedVertical = 50;
        initialOffsetVector = transform.position - cameraTargetObject.transform.position;
    }

    void CreateCameraObjects()
    {
        //MAKE CAMERA LOOK AT TARGET OBJECT
        AdjustCameraLookDirection(cameraTargetObject);
        // CREATE TEMPORARY, GENERIC BLANK GAMEOBJECT TO PREVENT THE INSTANTIATE FUNCTION FROM CREATING CLONES
        GameObject instantiatorObject = Resources.Load("Prefabs/EmptyGameObject") as GameObject;
        // CREATE CAMERA OBJECT HOLDER
        cameraContainer = Instantiate(instantiatorObject, cameraTargetObject.transform.position, Quaternion.identity);
        cameraContainer.name = "CameraContainer";
        // CREATE HORIZONTAL ROTATION TARGET OBJECT
        cameraRotationTargetHorizontal = Instantiate(instantiatorObject, cameraContainer.transform.position, Quaternion.LookRotation(Vector3.Cross(transform.right, Vector3.up), Vector3.up), cameraContainer.transform);
        cameraRotationTargetHorizontal.name = "RotationTargetHorizontal";
        // CREATE VERTICAL ROTATION TARGET OBJECT
        cameraRotationTargetVertical = Instantiate(instantiatorObject, cameraTargetObject.transform.position, transform.rotation, cameraRotationTargetHorizontal.transform);
        cameraRotationTargetVertical.name = "RotationTargetVertical";
        // CREATE NOMINAL POSITION OBJECT
        cameraNominalPositionObject = Instantiate(instantiatorObject, transform.position, Quaternion.identity, cameraRotationTargetVertical.transform);
        cameraNominalPositionObject.transform.LookAt(cameraTargetObject.transform);
        cameraNominalPositionObject.name = "CameraNominalPosition";
        _cameraShake.cameraShakeTransform = cameraNominalPositionObject.transform;
        // MAKE CAMERA OBJECT THE CHILD OF THE NEWLY CREATED NOMINAL POSITION OBJECT
        transform.parent = cameraNominalPositionObject.transform;
        transform.localRotation = Quaternion.identity;
        // CREATE REFERENCE OBJECTS
        CreateCameraTargetModificationReferenceObjects();
    }

    void CreateCameraTargetModificationReferenceObjects()
    {
        // CREATE TEMPORARY, GENERIC BLANK GAMEOBJECT TO PREVENT THE INSTANTIATE FUNCTION FROM CREATING CLONES
        GameObject instantiatorObject = Resources.Load("Prefabs/EmptyGameObject") as GameObject;
        // CREATE CAMERA REFERENCE OBJECT HOLDER
        cameraReferenceObjectContainer = Instantiate(instantiatorObject, cameraTargetObject.transform.position, Quaternion.identity);
        cameraReferenceObjectContainer.name = "CameraReferenceObjectContainer";
        // FIND MARKER IN RESOURCES
        marker = Resources.Load("Prefabs/Marker") as GameObject;
        // CREATE CAMERA TARGET NOMINAL OBJECT (GRAY)
        cameraTargetNominalObject = Instantiate(marker, cameraTargetObject.transform.position, Quaternion.identity, cameraReferenceObjectContainer.transform);
        cameraTargetNominalObject.name = "CameraTargetNominalObject (GRAY)";
        cameraTargetNominalObject.GetComponent<MeshRenderer>().material.color = Color.gray;
        // CREATE CAMERA CONTROL OBJECT (RED)
        cameraNudgeObject = Instantiate(marker, cameraTargetObject.transform.position, Quaternion.identity, cameraReferenceObjectContainer.transform);
        cameraNudgeObject.name = "CameraNudgeObject (RED)";
        cameraNudgeObject.GetComponent<MeshRenderer>().material.color = Color.red;
        // CREATE CAMERA LOOKAHEAD OBJECT (GREEN)
        cameraLookaheadObject = Instantiate(marker, cameraTargetObject.transform.position, Quaternion.identity, cameraReferenceObjectContainer.transform);
        cameraLookaheadObject.name = "CameraLookaheadObject (GREEN)";
        cameraLookaheadObject.GetComponent<MeshRenderer>().material.color = Color.green;
        // CREATE CAMERA LAG OBJECT (BLUE)
        cameraLagObject = Instantiate(marker, cameraTargetObject.transform.position, Quaternion.identity, cameraReferenceObjectContainer.transform);
        cameraLagObject.name = "CameraLagObject (BLUE)";
        cameraLagObject.GetComponent<MeshRenderer>().material.color = Color.blue;
        // CREATE CAMERA RESULTANT OBJECT (GOLD)
        cameraResultantObject = Instantiate(marker, cameraTargetObject.transform.position, Quaternion.identity, cameraReferenceObjectContainer.transform);
        cameraResultantObject.name = "CameraResultantObject (YELLOW)";
        cameraResultantObject.GetComponent<MeshRenderer>().material.color = Color.yellow;
        cameraResultantObject.transform.localScale *= 2.5f;
    }

    #region CAMERA MODE/SUBMODE INITIALIZATION
    void CameraInitialization()
    {
        SetCameraAngleExtremes();
        FindCurrentCameraAngleAndDistanceFromTarget();
        switch (cameraMode)
        {
            case (CameraMode.FirstPerson):
                {
                    FirstPersonCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Omniscient) FirstPersonOmniscientCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Limited) FirstPersonLimitedCameraInitialization();
                    break;
                }
            case (CameraMode.ThirdPerson):
                {
                    ThirdPersonCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Omniscient) ThirdPersonOmniscientCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Limited) ThirdPersonLimitedCameraInitialization();
                    break;
                }
            case (CameraMode.BirdsEye):
                {
                    BirdsEyeCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Omniscient) BirdsEyeOmniscientCameraInitialization();
                    if (cameraSubMode is CameraSubMode.Limited) BirdsEyeLimitedCameraInitialization();
                    break;
                }
            default: break;
        }
    }

    void FirstPersonCameraInitialization()
    {
        GetComponent<Camera>().orthographic = false;
        cameraNominalPositionObject.transform.parent = playerHeadObject.transform;
        cameraContainer.transform.parent = playerHeadObject.transform;
        transform.localPosition = Vector3.zero;
        transform.rotation = cameraNominalPositionObject.transform.rotation;
        OVERRIDEToCameraTarget(cameraNominalPositionObject, playerHeadObject.transform, 25, false);
    }
    void FirstPersonOmniscientCameraInitialization()
    {
        if (cameraAngleVerticalMinFirstPerson == 0) cameraAngleVerticalMinFirstPerson = -60;
        if (cameraAngleVerticalMaxFirstPerson == 0) cameraAngleVerticalMaxFirstPerson = 75;
    }
    void FirstPersonLimitedCameraInitialization()
    {
        canFirstPersonLimitedMovement = true;
        if (firstPersonLimitedCameraInputThreshold == 0) firstPersonLimitedCameraInputThreshold = 0.125f;
        firstPersonLimitedCameraMoveAngle = 90;
    }

    void ThirdPersonCameraInitialization()
    {
        GetComponent<Camera>().orthographic = false;
    }
    void ThirdPersonOmniscientCameraInitialization()
    {
        if (cameraAngleVerticalMin == 0) cameraAngleVerticalMin = -30;
        if (cameraAngleVerticalMax == 0) cameraAngleVerticalMax = 75;
        cameraLagLerpSpeedMax = 0.25f;
        cameraLagStrengthX = 0.75f;
        cameraLagStrengthY = 0.75f;
        cameraLagStrengthZ = 0.25f;
        cameraRotationTargetHorizontal.transform.rotation = playerObject.transform.rotation;
        cameraRotationTargetVertical.transform.rotation = thirdPersonOmniscientDefaultTransform.transform.rotation;
        cameraContainer.transform.parent = null;
        playerHeadObject.transform.rotation = playerObject.transform.rotation;
        OVERRIDEToCameraTarget(cameraNominalPositionObject, thirdPersonOmniscientDefaultTransform, 25, true, cameraRotationTargetVertical.transform);
    }
    void ThirdPersonLimitedCameraInitialization()
    {
        cameraLagStrengthX = 0.5f;
        cameraLagStrengthZ = 0.125f;
        cameraRotationTargetHorizontal.transform.rotation = thirdPersonLimitedDefaultTransform.transform.rotation;
        cameraRotationTargetVertical.transform.rotation = thirdPersonLimitedDefaultTransform.transform.rotation;
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        cameraContainer.transform.parent = playerHeadObject.transform;
        if (temporarilyInThirdPersonLimited) OVERRIDEToCameraTarget(cameraNominalPositionObject, thirdPersonLimitedAimTransform, 10, true, playerHeadObject.transform);
        else OVERRIDEToCameraTarget(cameraNominalPositionObject, thirdPersonLimitedDefaultTransform, 25, true, playerHeadObject.transform);
    }

    void BirdsEyeCameraInitialization()
    {
        cameraContainer.transform.parent = null;
        cameraRotationTargetVertical.transform.rotation = birdsEyeDefaultTransform.transform.rotation;
        cameraRotationTargetHorizontal.transform.forward = Vector3.ProjectOnPlane(birdsEyeDefaultTransform.forward, Vector3.up);
        useCameraLookahead = true;
        useCameraLag = true;
        useCameraNudge = true;
        cameraLagLerpSpeedMax = 0.15f;
        cameraLagStrengthX = 1;
        cameraLagStrengthY = 0.75f;
        cameraLagStrengthZ = 0;
        OVERRIDEToCameraTarget(cameraNominalPositionObject, birdsEyeDefaultTransform, 25, true, cameraRotationTargetVertical.transform);
    }
    void BirdsEyeOmniscientCameraInitialization()
    {
        GetComponent<Camera>().orthographic = false;
    }
    void BirdsEyeLimitedCameraInitialization()
    {
        GetComponent<Camera>().orthographic = true;
        cameraOrthographicSizeCurrent = cameraComponent.orthographicSize;
        if (cameraOrthographicSizeMin == 0) cameraOrthographicSizeMin = 2.5f;
        if (cameraOrthographicSizeMax == 0) cameraOrthographicSizeMax = 25;
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //void LateUpdate()
    //{
    //    if (cameraUpdateMode is not CameraUpdateMode.Update) return;
    //    // KEEP CAMERA CONTAINER ON ITS TARGET (ALWAYS!)
    //    cameraContainer.transform.position = cameraTargetObject.transform.position;
    //    //SetCameraAngleExtremes();////////////remove later, no need to replace. this is only here to mess around in the inspector before values are locked in.
    //    CalculateCameraAcceleration();
    //    FindCurrentCameraAngleAndDistanceFromTarget();
    //    if (!cameraOVERRIDEping)
    //    {
    //        if (cameraMode is CameraMode.FirstPerson)
    //        {
    //            FieldOfView();
    //            if (cameraSubMode is CameraSubMode.Omniscient) Calculate1stPersonOmniscientCameraMovement();
    //            //if (cameraSubMode is CameraSubMode.Limited) FirstPersonLimitedCameraMovement();
    //        }
    //        //if (cameraMode is CameraMode.ThirdPerson)
    //        //{
    //        //    if (cameraSubMode is CameraSubMode.Omniscient) Camera3rdPersonOmniscientMethods();
    //        //    if (cameraSubMode is CameraSubMode.Limited) Camera3rdPersonLimitedMethods();
    //        //}
    //        //if (cameraMode is CameraMode.BirdsEye)
    //        //{
    //        //    CameraBirdsEyeMethods();
    //        //}
    //    }
    //    // CAMERA OVERRIDE
    //    //if (Input.GetKeyDown(KeyCode.V))
    //    //{
    //    //    StopAllCoroutines();
    //    //    OVERRIDEToCameraTarget(cameraNominalPositionObject, cameraOVERRIDETargetObject.transform, 30);
    //    //}
    //    //if (Input.GetKeyUp(KeyCode.V))
    //    //{
    //    //    StopAllCoroutines();
    //    //    OVERRIDEToCameraTarget(cameraNominalPositionObject, playerHeadObject.transform, 30);
    //    //}
    //    // ALLOW FOR CAMERA SWAPPING FOR TESTING
    //    //if (changeTo1stPersonOmniscient)
    //    //{
    //    //    changeTo1stPersonOmniscient = false;
    //    //    CameraModeSwitch(CameraMode.FirstPerson, CameraSubMode.Omniscient);
    //    //}
    //    //if (changeTo1stPersonLimited)
    //    //{
    //    //    changeTo1stPersonLimited = false;
    //    //    CameraModeSwitch(CameraMode.FirstPerson, CameraSubMode.Limited);
    //    //}
    //    //if (changeTo3rdPersonOmniscient)
    //    //{
    //    //    changeTo3rdPersonOmniscient = false;
    //    //    CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Omniscient);
    //    //}
    //    //if (changeTo3rdPersonLimited)
    //    //{
    //    //    changeTo3rdPersonLimited = false;
    //    //    CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Limited);
    //    //}
    //    //if (changeToBirdsEyeOmniscient)
    //    //{
    //    //    changeToBirdsEyeOmniscient = false;
    //    //    CameraModeSwitch(CameraMode.BirdsEye, CameraSubMode.Omniscient);
    //    //}
    //    //if (changeToBirdsEyeLimited)
    //    //{
    //    //    changeToBirdsEyeLimited = false;
    //    //    CameraModeSwitch(CameraMode.BirdsEye, CameraSubMode.Limited);
    //    //}
    //    ///
    //    ///
    //    ///
    //    //if (Input.GetKeyDown(KeyCode.V) || _input.debugInputPressed)
    //    //{
    //    //    StopAllCoroutines();
    //    //    if (horizontalTurnTransform != null) Destroy(horizontalTurnTransform.gameObject);
    //    //    if (verticalTurnTransform != null) Destroy(verticalTurnTransform.gameObject);
    //    //    StartCoroutine(CameraLookAt(GameObject.Find("targetObject"), 30));
    //    //}
    //}

    void FixedUpdate()
    {
        if (cameraUpdateMode is not CameraUpdateMode.FixedUpdate) return;
        // KEEP CAMERA CONTAINER ON ITS TARGET (ALWAYS!)
        cameraContainer.transform.position = cameraTargetObject.transform.position;
        //SetCameraAngleExtremes();////////////remove later, no need to replace. this is only here to mess around in the inspector before values are locked in.
        CalculateCameraAcceleration();
        FindCurrentCameraAngleAndDistanceFromTarget();
        if (!cameraOverridden)
        {
            if (cameraMode is CameraMode.FirstPerson)
            {
                FieldOfView();
                if (cameraSubMode is CameraSubMode.Omniscient) Calculate1stPersonOmniscientCameraMovement();
                //if (cameraSubMode is CameraSubMode.Limited) FirstPersonLimitedCameraMovement();
            }
            //if (cameraMode is CameraMode.ThirdPerson)
            //{
            //    if (cameraSubMode is CameraSubMode.Omniscient) Camera3rdPersonOmniscientMethods();
            //    if (cameraSubMode is CameraSubMode.Limited) Camera3rdPersonLimitedMethods();
            //}
            //if (cameraMode is CameraMode.BirdsEye)
            //{
            //    CameraBirdsEyeMethods();
            //}
        }
        // CAMERA OVERRIDE
        //if (Input.GetKeyDown(KeyCode.V))
        //{
        //    StopAllCoroutines();
        //    OVERRIDEToCameraTarget(cameraNominalPositionObject, cameraOVERRIDETargetObject.transform, 30);
        //}
        //if (Input.GetKeyUp(KeyCode.V))
        //{
        //    StopAllCoroutines();
        //    OVERRIDEToCameraTarget(cameraNominalPositionObject, playerHeadObject.transform, 30);
        //}
        // ALLOW FOR CAMERA SWAPPING FOR TESTING
        //if (changeTo1stPersonOmniscient)
        //{
        //    changeTo1stPersonOmniscient = false;
        //    CameraModeSwitch(CameraMode.FirstPerson, CameraSubMode.Omniscient);
        //}
        //if (changeTo1stPersonLimited)
        //{
        //    changeTo1stPersonLimited = false;
        //    CameraModeSwitch(CameraMode.FirstPerson, CameraSubMode.Limited);
        //}
        //if (changeTo3rdPersonOmniscient)
        //{
        //    changeTo3rdPersonOmniscient = false;
        //    CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Omniscient);
        //}
        //if (changeTo3rdPersonLimited)
        //{
        //    changeTo3rdPersonLimited = false;
        //    CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Limited);
        //}
        //if (changeToBirdsEyeOmniscient)
        //{
        //    changeToBirdsEyeOmniscient = false;
        //    CameraModeSwitch(CameraMode.BirdsEye, CameraSubMode.Omniscient);
        //}
        //if (changeToBirdsEyeLimited)
        //{
        //    changeToBirdsEyeLimited = false;
        //    CameraModeSwitch(CameraMode.BirdsEye, CameraSubMode.Limited);
        //}
        ///
        ///
        ///
        //if (Input.GetKeyDown(KeyCode.V) || _input.debugInputPressed)
        //{
        //    StopAllCoroutines();
        //    if (horizontalTurnTransform != null) Destroy(horizontalTurnTransform.gameObject);
        //    if (verticalTurnTransform != null) Destroy(verticalTurnTransform.gameObject);
        //    StartCoroutine(CameraLookAt(GameObject.Find("targetObject"), 30));
        //}
    }

    public IEnumerator CameraLookAtCoroutine(GameObject objectToLookAt, float framesForMovement)
    {
        // UPDATE STATE
        cameraOverridden = true;
        // HORIZONTAL SETUP
        horizontalTurnTransform = new GameObject("HorizontalTurnTransform").transform;
        horizontalTurnTransform.transform.position = new Vector3(objectToLookAt.transform.position.x, playerObject.transform.position.y, objectToLookAt.transform.position.z);
        horizontalTurnTransform.transform.LookAt(playerObject.transform);
        horizontalTurnTransform.transform.Rotate(Vector3.up, 180);
        float anglesToTurnHorizontal = Quaternion.Angle(playerObject.transform.rotation, horizontalTurnTransform.transform.rotation);
        float angleIncrementHorizontal = anglesToTurnHorizontal / framesForMovement;
        // VERTICAL SETUP
        verticalTurnTransform = new GameObject("VerticalTurnTransform").transform;
        verticalTurnTransform.transform.localPosition = playerHeadObject.transform.position;
        verticalTurnTransform.transform.LookAt(objectToLookAt.transform);
        float verticalTurnTransformAngle = Vector3.Angle(verticalTurnTransform.transform.forward, Vector3.ProjectOnPlane(verticalTurnTransform.transform.forward, Vector3.up));
        verticalTurnTransformAngle *= Mathf.Sign(Vector3.Dot(verticalTurnTransform.transform.forward, Vector3.up));
        float anglesToTurnVertical = verticalTurnTransformAngle - cameraAngleVerticalCurrent;
        // CALCULATE ANGLES PER FRAME
        float angleIncrementVertical = anglesToTurnVertical / framesForMovement;
        // MOVE CAMERA ONE FRAME AT A TIME
        for (int i = 0; i < framesForMovement; i++)
        {
            yield return new WaitForEndOfFrame();
            // HORIZONTAL
            playerObject.transform.rotation = Quaternion.RotateTowards(playerObject.transform.rotation, horizontalTurnTransform.transform.rotation, angleIncrementHorizontal * 60 * Time.deltaTime);
            // VERTICAL
            playerHeadObject.transform.RotateAround(playerHeadObject.transform.position, -playerHeadObject.transform.right, angleIncrementVertical * 60 * Time.deltaTime);
        }
        // HORIZONTAL
        playerObject.transform.rotation = horizontalTurnTransform.transform.rotation;
        // VERTICAL
        playerHeadObject.transform.LookAt(objectToLookAt.transform);
        // DESTORY UNNEEDED OBJECTS
        Destroy(horizontalTurnTransform.gameObject);
        Destroy(verticalTurnTransform.gameObject);
        // UPDATE STATE
        cameraOverridden = false;
    }

    public void CameraLookAt(GameObject objectToLookAt)
    {
        //cameraOverridden = true;
        _playerState.CanMoveCameraBlock(true);
         cameraNominalPositionObject.transform.LookAt(objectToLookAt.transform);
    }

    void AllowCameraToSeePlayer(bool value)
    {
        if (value == true) cameraComponent.cullingMask |= 1 << LayerMask.NameToLayer("PlayerLayer");
        else cameraComponent.cullingMask = cameraComponent.cullingMask & ~LayerMask.GetMask("PlayerLayer");
        playerIsVisible = value;
    }

    void CameraModeSwitch(CameraMode cameraModeTarget, CameraSubMode cameraSubModeTarget)
    {
        Debug.LogWarning($"CAMERA SWITCHING FROM {cameraMode} {cameraSubMode} TO {cameraModeTarget} {cameraSubModeTarget}!");
        cameraMode = cameraModeTarget;
        cameraSubMode = cameraSubModeTarget;
        cameraNominalPositionObject.transform.parent = null;
        CameraInitialization();
    }

    #region CAMERA OVERRIDE
    void OVERRIDEToCameraTarget(GameObject objectToMove, Transform cameraTarget, float totalFramesForMovement)
    {
        StartCoroutine(OVERRIDEToCameraTargetCoroutine(objectToMove, cameraTarget, totalFramesForMovement, playerIsVisible, objectToMove.transform.parent));
    }

    void OVERRIDEToCameraTarget(GameObject objectToMove, Transform cameraTarget, float totalFramesForMovement, bool makePlayerVisible)
    {
        StartCoroutine(OVERRIDEToCameraTargetCoroutine(objectToMove, cameraTarget, totalFramesForMovement, makePlayerVisible, objectToMove.transform.parent));
    }

    void OVERRIDEToCameraTarget(GameObject objectToMove, Transform cameraTarget, float totalFramesForMovement, bool makePlayerVisible, Transform newParent)
    {
        StartCoroutine(OVERRIDEToCameraTargetCoroutine(objectToMove, cameraTarget, totalFramesForMovement, makePlayerVisible, newParent));
    }

    public IEnumerator OVERRIDEToCameraTargetCoroutine(GameObject objectToMove, Transform cameraTarget, float totalFramesForMovement, bool makePlayerVisible, Transform newParent)
    {
        cameraOverridden = true;
        if (cameraTarget == thirdPersonLimitedAimTransform) isThirdPersonAiming = true;
        // ADJUST PLAYER VISIBILITY
        if (makePlayerVisible) AllowCameraToSeePlayer(true);
        // FIND TOTAL MOVEMENT/ROTATION VALUES
        float distanceToTravel = (cameraTarget.position - objectToMove.transform.position).magnitude;
        float anglesToTurn = Quaternion.Angle(cameraTarget.transform.rotation, objectToMove.transform.rotation);
        // DON'T SPEND TIME ON THIS IF IT IS NOT NEEDED
        if (distanceToTravel < 0.01f && anglesToTurn < 0.01f || Time.fixedTime < 0.1f) totalFramesForMovement = 1;
        // FIND DISTANCE/ANGLES PER FRAME FOR TRAVEL
        float distancePerFrame = distanceToTravel / totalFramesForMovement;
        float anglesPerFrame = anglesToTurn / totalFramesForMovement;
        // MOVE CAMERA ONE FRAME AT A TIME
        int frameCount = 0;
        while (frameCount < totalFramesForMovement)
        //while ((cameraTarget.position - objectToMove.transform.position).magnitude > distancePerFrame || Quaternion.Angle(cameraTarget.transform.rotation, objectToMove.transform.rotation) > anglesPerFrame)
        {
            yield return new WaitForEndOfFrame();
            // POSITION CHANGE
            objectToMove.transform.position = Vector3.MoveTowards(objectToMove.transform.position, cameraTarget.transform.position, distancePerFrame);
            // ROTATION CHANGE
            objectToMove.transform.rotation = Quaternion.RotateTowards(objectToMove.transform.rotation, cameraTarget.transform.rotation, anglesPerFrame);
            //Debug.Log($"IN CAMERA OVERRIDE LOOP for {frameCount} frame(s))");
            frameCount++;
        }
        // POSITION CHANGE
        objectToMove.transform.position = cameraTarget.transform.position;
        // ROTATION CHANGE
        objectToMove.transform.rotation = cameraTarget.transform.rotation;
        // UPDATE CAMERA CONTAINER OBJECTS AND CAMERA REFERENCE OBJECTS
        if (!isThirdPersonAiming) playerHeadObject.transform.rotation = playerObject.transform.rotation;
        cameraRotationTargetHorizontal.transform.rotation = playerObject.transform.rotation;
        cameraRotationTargetVertical.transform.rotation = cameraTarget.rotation;
        cameraReferenceObjectContainer.transform.position = cameraTargetObject.transform.position;
        cameraLagObject.transform.localPosition = Vector3.zero;
        // NEW PARENT
        objectToMove.transform.parent = newParent;
        // UPDATE STATE
        cameraOverridden = false;
        if (cameraTarget != thirdPersonLimitedAimTransform) isThirdPersonAiming = false;
        // ADJUST PLAYER VISIBILITY
        if (!makePlayerVisible) AllowCameraToSeePlayer(false);
    }
    #endregion

    #region GENERAL
    Vector2 CameraInputVector()
    {

        cameraInputVector = (_input.gamepadUsed) ? _input.AnalogStickRightInput() : _input.MouseMovementInput();
        if (cameraOverridden || !_playerState.CanMoveCamera()) cameraInputVector = Vector2.zero;
        return cameraInputVector;
    }
    void SetCameraAngleExtremes() // DONE
    {
        if (cameraMode is CameraMode.FirstPerson && cameraSubMode is CameraSubMode.Omniscient)
        {
            cameraAngleVerticalMin = cameraAngleVerticalMinFirstPerson;
            cameraAngleVerticalMax = cameraAngleVerticalMaxFirstPerson;
        }
        if (cameraMode is CameraMode.ThirdPerson)
        {
            cameraAngleVerticalMin = cameraAngleVerticalMinThirdPerson;
            cameraAngleVerticalMax = cameraAngleVerticalMaxThirdPerson;
        }
        if (cameraMode is CameraMode.BirdsEye)
        {
            cameraAngleVerticalMin = cameraAngleVerticalMinBirdsEye;
            cameraAngleVerticalMax = cameraAngleVerticalMaxBirdsEye;
        }
    }

    void FindCurrentCameraAngleAndDistanceFromTarget() // DONE
    {
        if (Mathf.Sign(Vector3.Dot(transform.up, Vector3.up)) > 0) cameraAngleVerticalCurrent = Mathf.DeltaAngle(transform.rotation.eulerAngles.x, 0);
        else cameraAngleVerticalCurrent = 90 + Mathf.DeltaAngle(-transform.rotation.eulerAngles.x, 0);
        cameraAngleHorizontalCurrent = transform.rotation.eulerAngles.y;
        cameraDistanceFromTargetCurrent = (transform.position - cameraTargetObject.transform.position).magnitude;
    }

    void CalculateCameraAcceleration()
    {
        // DON'T IMPLEMENT THIS FOR MOUSE CAMERA CONTROL OR BIRDS EYE CAMERA MODE
        if (!_input.gamepadUsed || cameraMode is CameraMode.BirdsEye)
        {
            cameraAccelerationMultiplierCurrent = 1;
            return;
        }
        // IF PLAYER IS USING CAMERA, TRACK ELAPSED FRAMES OF CAMERA USE
        if (cameraInputVector.magnitude > 0) framesElapsedUsingCamera++;
        else framesElapsedUsingCamera = 0;
        // CLAMP ELAPSED FRAMES AT MAX RAMP UP FRAME COUNT
        framesElapsedUsingCamera = Mathf.Clamp(framesElapsedUsingCamera, 0, framesTillMaxAcceleration);
        // SET ACCELERATION MULTIPLIER
        cameraAccelerationMultiplierCurrent = cameraAccelerationMultiplierMin + (framesElapsedUsingCamera / framesTillMaxAcceleration) * (1 - cameraAccelerationMultiplierMin);
    }

    public void AdjustCameraDistanceFromPlayer(float targetDistance) // DONE
    {
        cameraNominalPositionObject.transform.localPosition = new Vector3(cameraNominalPositionObject.transform.localPosition.x, cameraNominalPositionObject.transform.localPosition.y, -targetDistance);
    }

    public void AdjustCameraDistanceFromPlayerDelta(float zoomDelta) // DONE
    {
        cameraNominalPositionObject.transform.localPosition += new Vector3(0, 0, zoomDelta);
    }

    public void AdjustOrthographicSize(float targetOrthographicSize) // DONE
    {
        cameraComponent.orthographicSize = targetOrthographicSize;
        cameraOrthographicSizeCurrent = cameraComponent.orthographicSize;
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region BIRDS EYE
    void CameraBirdsEyeMethods() // DONE
    {
        Vector2 BirdsEyeCameraRotateTestInput = new Vector2((_input.dPadRightInputHeld) ? 1 : (_input.dPadLeftInputHeld) ? -1 : 0, (_input.dPadUpInputHeld) ? -1 : (_input.dPadDownInputHeld) ? 1 : 0);
        CameraRotate(BirdsEyeCameraRotateTestInput);
        CameraBirdsEyeZoomDelta((_input.triggerRightInputHeld) ? 1 : (_input.triggerLeftInputHeld) ? -1 : 0);
        CameraBirdsEyeFollow();
    }
    void CameraBirdsEyeZoomDelta(float zoomInput) // DONE
    {
        if (zoomInput == 0) return;
        float zoomDelta = zoomInput * cameraSpeedZooming * Time.deltaTime;
        if (cameraSubMode is CameraSubMode.Omniscient)
        {
            float targetDistance = cameraDistanceFromTargetCurrent + zoomDelta;
            if (zoomDelta > 0 && targetDistance < cameraDistanceFromTargetMin) return;
            if (zoomDelta < 0 && targetDistance > cameraDistanceFromTargetMax) return;
            AdjustCameraDistanceFromPlayerDelta(zoomDelta);
        }
        if (cameraSubMode is CameraSubMode.Limited)
        {
            float targetOrthographicSize = cameraComponent.orthographicSize + zoomDelta;
            if (zoomDelta < 0 && targetOrthographicSize < cameraOrthographicSizeMin) return;
            if (zoomDelta > 0 && targetOrthographicSize > cameraOrthographicSizeMax) return;
            AdjustOrthographicSize(targetOrthographicSize);
        }
    }
    void CameraBirdsEyeFollow()
    {
        // MAKE CAMERA CONTAINER FOLLOW TARGET OBJECT
        cameraContainer.transform.position = cameraTargetObject.transform.position;
        // MAKE CAMERA TARGET OBJECTS FOLLOW TARGET OBJECT
        cameraTargetNominalObject.transform.position = cameraTargetObject.transform.position;
        // BASE CAMERA ON CAMERA NOMINAL POSITION
        transform.localPosition = Vector3.zero;
        // BASE CAMERA TARGET OBJECTS ON CAMERA TARGET NOMINAL POSITION
        cameraLookaheadObject.transform.position = cameraTargetNominalObject.transform.position;
        cameraNudgeObject.transform.position = cameraTargetNominalObject.transform.position;
        cameraResultantObject.transform.position = cameraTargetNominalObject.transform.position;
        // ADJUST CAMERA POSITION AROUND CAMERA NOMINAL POSITION BASED ON LAG, LOOKAHEAD, AND CONTROL
        if (useCameraNudge) cameraResultantObject.transform.position += CameraBirdsEyeNudgeVector();
        if (useCameraLag) cameraResultantObject.transform.position += CameraBirdsEyeLagVector();
        if (useCameraLookahead) cameraResultantObject.transform.position += CameraBirdsEyeLookaheadVector();
        // ADD RESULTANT POSITION TO CAMERA
        transform.position += (cameraResultantObject.transform.position - cameraTargetObject.transform.position);
    }
    Vector3 CameraBirdsEyeNudgeVector() // RED
    {
        Vector2 cameraInput = (_input.gamepadUsed) ? _input.AnalogStickRightInput() : _input.AnalogStickRightInput(); ////////////////////////replace with arrow keys one day?
        Vector3 forwardRelative = cameraInput.y * cameraRotationTargetHorizontal.transform.forward;
        Vector3 rightRelative = cameraInput.x * cameraRotationTargetHorizontal.transform.right;
        Vector3 cameraInputRelative = forwardRelative + rightRelative;
        cameraNudgeTargetPosition = Vector3.Lerp(cameraNudgeTargetPosition, new Vector3(cameraInputRelative.x, 0, cameraInputRelative.z) * cameraNudgeRange, cameraNudgeLerpSpeed * 60 * Time.deltaTime);
        cameraNudgeObject.transform.position = cameraTargetObject.transform.position + cameraNudgeTargetPosition;
        return cameraNudgeTargetPosition;
    }
    Vector3 CameraBirdsEyeLagVector() // BLUE
    {
        // FIND RAW LAG POSITION
        cameraLagTargetPositionRaw = Vector3.Lerp(cameraLagObject.transform.position, cameraTargetObject.transform.position, Mathf.Pow(cameraLagLerpSpeedMax, 3) * 60 * Time.deltaTime) - cameraTargetObject.transform.position;
        // TILT LAG VECTOR ABOUT CURRENT CAMERA ANGLE
        cameraLagTargetPositionAxised = Quaternion.Euler(0, -cameraRotationTargetHorizontal.transform.rotation.eulerAngles.y, 0) * cameraLagTargetPositionRaw;
        // APPLY LAG STRENGTHS PER GIVEN AXIS
        cameraLagTargetPositionAxised.x -= cameraLagTargetPositionAxised.x * (1 - Mathf.Pow(cameraLagStrengthX, 0.1f));
        cameraLagTargetPositionAxised.y -= cameraLagTargetPositionAxised.y * (1 - Mathf.Pow(cameraLagStrengthY, 0.1f));
        cameraLagTargetPositionAxised.z -= cameraLagTargetPositionAxised.z * (1 - Mathf.Pow(cameraLagStrengthZ, 0.1f));
        // TILT LAG VECTOR BACK TO WORLD ROTATION
        cameraLagTargetPositionAxised = Quaternion.Euler(0, cameraRotationTargetHorizontal.transform.rotation.eulerAngles.y, 0) * cameraLagTargetPositionAxised;
        // APPLY LAG OFFSET
        cameraLagTargetPositionAxised = cameraTargetObject.transform.position + cameraLagTargetPositionAxised;
        cameraLagObject.transform.position = cameraLagTargetPositionAxised;
        return cameraLagTargetPositionAxised - cameraTargetObject.transform.position;
    }
    Vector3 CameraBirdsEyeLookaheadVector() // GREEN
    {
        // FIND RAW LOOKAHEAD POSITION
        float cameraLookaheadDistanceAdjusted = cameraLookaheadDistance * _move.movementSpeedCurrent.z;
        cameraLookaheadTargetPositionRaw = Vector3.Lerp(cameraLookaheadTargetPositionRaw, cameraTargetObject.transform.forward * cameraLookaheadDistanceAdjusted, Mathf.Pow(cameraLookaheadLerpSpeed, 3) * 60 * Time.deltaTime);
        // TILT VECTOR ABOUT CURRENT CAMERA ANGLE
        cameraLookaheadTargetPositionAxised = Quaternion.Euler(0, -cameraRotationTargetHorizontal.transform.rotation.eulerAngles.y, 0) * cameraLookaheadTargetPositionRaw;
        // APPLY STRENGTHS PER GIVEN AXIS
        cameraLookaheadTargetPositionAxised.x -= cameraLookaheadTargetPositionAxised.x * (1 - Mathf.Pow(cameraLookaheadStrengthX, 0.1f));
        cameraLookaheadTargetPositionAxised.y -= cameraLookaheadTargetPositionAxised.y * (1 - Mathf.Pow(cameraLookaheadStrengthY, 0.1f));
        cameraLookaheadTargetPositionAxised.z -= cameraLookaheadTargetPositionAxised.z * (1 - Mathf.Pow(cameraLookaheadStrengthZ, 0.1f));
        // TILT VECTOR BACK TO WORLD ROTATION
        cameraLookaheadTargetPositionAxised = Quaternion.Euler(0, cameraRotationTargetHorizontal.transform.rotation.eulerAngles.y, 0) * cameraLookaheadTargetPositionAxised;
        // APPLY LOOKAHEAD OFFSET
        cameraLookaheadTargetPositionAxised = cameraTargetObject.transform.position + cameraLookaheadTargetPositionAxised;
        cameraLookaheadObject.transform.position = cameraLookaheadTargetPositionAxised;
        return cameraLookaheadTargetPositionAxised - cameraTargetObject.transform.position;
    }
    //void CameraBirdsEyeRotateToTarget(float rotationTargetHorizontal, float rotationTargetVertical) ////////// UNTESTED
    //{
    //    // ROTATE CAMERA HORIZONTALLY
    //    float rotationDeltaHorizontal = Mathf.DeltaAngle(-rotationTargetHorizontal, cameraRotationTargetHorizontal.transform.rotation.eulerAngles.y);
    //    cameraRotationTargetHorizontal.transform.RotateAround(cameraTargetObject.transform.position, cameraRotationTargetHorizontal.transform.up, -rotationDeltaHorizontal * cameraRotateSpeedHorizontal * Time.deltaTime);
    //    // ROTATE CAMERA VERTICALLY
    //    float rotationDeltaVertical = Mathf.DeltaAngle(rotationTargetVertical, cameraRotationTargetVertical.transform.rotation.eulerAngles.x);
    //    cameraRotationTargetVertical.transform.RotateAround(cameraTargetObject.transform.position, cameraRotationTargetVertical.transform.right, rotationDeltaVertical * cameraRotateSpeedVertical * Time.deltaTime);
    //}
    #endregion

    #region 3RD-PERSON
    #region 3RD-PERSON OMNISCIENT
    void Camera3rdPersonOmniscientMethods()
    {
        // KEEP CAMERA TARGET ON PLAYER
        cameraRotationTargetHorizontal.transform.localPosition = Vector3.zero; 
        cameraRotationTargetVertical.transform.localPosition = Vector3.zero;
        cameraContainer.transform.position += CameraBirdsEyeLagVector();
        // MOVE CAMERA
        CameraRotate(CameraInputVector());
        // OVERRIDE TO 3RD PERSON AIMING
        if ((_input.triggerLeftInputHeld || _input.mouseClickRightInputHeld) && !cameraOverridden)
        {
            StopAllCoroutines();
            temporarilyInThirdPersonLimited = true;
            CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Limited);
        }
    }
    void CameraRotate(Vector2 input) // DONE
    {
        //if (cameraMode is CameraMode.FirstPerson || cameraMode is CameraMode.ThirdPerson && cameraSubMode is CameraSubMode.Limited)
        //{
            // FIND TARGET ANGLES
            float deltaX = input.x * cameraRotateSpeedHorizontal * cameraSpeedMultiplier * cameraAccelerationMultiplierCurrent * cameraSpeedMultiplierAtExtremeAngle * Time.deltaTime;
            //float deltaX = input.x * cameraRotateSpeedHorizontal * cameraSpeedMultiplier * cameraAccelerationMultiplierCurrent * cameraSpeedMultiplierAtExtremeAngle * Time.fixedDeltaTime;
            float deltaY = input.y * cameraRotateSpeedVertical * cameraSpeedMultiplier * cameraAccelerationMultiplierCurrent * Time.deltaTime;
            //float deltaY = input.y * cameraRotateSpeedVertical * cameraSpeedMultiplier * cameraAccelerationMultiplierCurrent * Time.fixedDeltaTime;
            // PREVENT TARGET HEAD ROTATION FROM BEING TOO FAR UP OR DOWN
            float targetHorizontalAngle = cameraAngleHorizontalCurrent + deltaX;
            float targetVerticalAngle = Mathf.Clamp(cameraAngleVerticalCurrent + deltaY, cameraAngleVerticalMin, cameraAngleVerticalMax);
            // ROTATE CAMERA VERTICALLY
            playerHeadObject.transform.RotateAround(playerHeadObject.transform.position, playerHeadObject.transform.right, cameraAngleVerticalCurrent - targetVerticalAngle);
            // ROTATE CAMERA HORIZONTALLY
            playerObject.transform.RotateAround(playerObject.transform.position, -playerObject.transform.up, cameraAngleHorizontalCurrent - targetHorizontalAngle);
        //}
        //else
        //{
        //    if (cameraMode is CameraMode.ThirdPerson && cameraSubMode is CameraSubMode.Omniscient)
        //    {
        //        // ACCOUNT FOR DEV-DETERMINED DEFAULT SENSITIVITY
        //        input *= 3.5f;
        //    }
        //    // FIND TARGET ANGLES
        //    float deltaX = input.x * cameraRotateSpeedHorizontal * cameraAccelerationMultiplierCurrent * Time.deltaTime;
        //    float deltaY = input.y * cameraRotateSpeedVertical * cameraAccelerationMultiplierCurrent * Time.deltaTime;
        //    // FIND TARGET ANGLES, KEEPING THEM BETWEEN MIN AND MAX ANGLES
        //    float targetHorizontalAngle = cameraAngleHorizontalCurrent + deltaX;
        //    float targetVerticalAngle = Mathf.Clamp(cameraAngleVerticalCurrent + deltaY, cameraAngleVerticalMin, cameraAngleVerticalMax);
        //    // DON'T LET CAMERA GO BELOW FLOOR
        //    if (input.y < 0 && transform.position.y < playerObject.transform.position.y + 0.1f) targetVerticalAngle = cameraAngleVerticalCurrent;
        //    // ROTATE CAMERA HORIZONTALLY
        //    cameraRotationTargetHorizontal.transform.RotateAround(cameraTargetObject.transform.position, -cameraRotationTargetHorizontal.transform.up, cameraAngleHorizontalCurrent - targetHorizontalAngle);
        //    // ROTATE CAMERA VERTICALLY
        //    cameraRotationTargetVertical.transform.RotateAround(cameraTargetObject.transform.position, cameraRotationTargetVertical.transform.right, cameraAngleVerticalCurrent - targetVerticalAngle);
        //    // ADJUST CAMERA DISTANCE AS A FUNCTION OF CAMERA ANGLE
        //    if (cameraMode is CameraMode.ThirdPerson && cameraSubMode is CameraSubMode.Omniscient) AdjustCameraDistanceFromPlayer(Mathf.Lerp(cameraDistanceFromTargetMin, cameraDistanceFromTargetMax, Mathf.InverseLerp(cameraAngleVerticalMax, cameraAngleVerticalMin, cameraAngleVerticalCurrent)));
        //}
    }
    void AdjustCameraLookDirection(GameObject cameraTargetObject)
    {
        // MAKE CAMERA LOOK DIRECTLY AT CAMERA TARGET
        transform.LookAt(cameraTargetObject.transform, Vector3.up);
    }
    #endregion

    #region 3RD-PERSON LIMITED
    void Camera3rdPersonLimitedMethods()
    {
        // LAG CAMERA WITH PLAYER MOVEMENT
        if (!isThirdPersonAiming) cameraNominalPositionObject.transform.position = thirdPersonLimitedDefaultTransform.position + CameraBirdsEyeLagVector();
        // MOVE CAMERA
        Calculate1stPersonOmniscientCameraMovement();
        // OVERRIDE TO 3RD PERSON AIMING
        if ((_input.triggerLeftInputHeld || _input.mouseClickRightInputHeld) && !cameraOverridden && !isThirdPersonAiming)
        {
            StopAllCoroutines();
            OVERRIDEToCameraTarget(cameraNominalPositionObject, thirdPersonLimitedAimTransform, 10, true, playerHeadObject.transform);
        }
        // UNOVERRIDE FROM 3RD PERSON AIMING
        if (!(_input.triggerLeftInputHeld || _input.mouseClickRightInputHeld) && (cameraOverridden || isThirdPersonAiming))
        {
            StopAllCoroutines();
            cameraOverridden = true;
            if (temporarilyInThirdPersonLimited)
            {
                CameraModeSwitch(CameraMode.ThirdPerson, CameraSubMode.Omniscient);
                temporarilyInThirdPersonLimited = false;
            }
            else OVERRIDEToCameraTarget(cameraNominalPositionObject, thirdPersonLimitedDefaultTransform, 10, true, playerHeadObject.transform);
        }
    }
    #endregion
    #endregion

    #region 1ST-PERSON OMNISCIENT
    public void Calculate1stPersonOmniscientCameraMovement()
    {
        // GET INPUT WITH A DEV-DETERMINED SENSITIVITY
        //Vector2 cameraInputOmniscient = (_input.gamepadUsed) ? CameraInputVector() * 3.5f : CameraInputVector();
        Vector2 cameraInputOmniscient = (_input.gamepadUsed) ? Vector2.Scale(CameraInputVector(), new Vector2(2.5f, 2f)) : CameraInputVector();
        // SET GENERAL CAMERA SPEED MULTIPLIER
        cameraSpeedMultiplier = (_input.gamepadUsed) ? 1.25f : 1;
        cameraSpeedMultiplier = (_playerState.isAiming) ? cameraSpeedMultiplierAiming : cameraSpeedMultiplier;
        // SET HORIZONTAL CAMERA MOVEMENT SPEED RELATIVE TO VERTICAL CAMERA ANGLE
        cameraSpeedMultiplierAtExtremeAngle = (cameraAngleVerticalCurrent >= 0) ? (1 - Mathf.Abs(cameraAngleVerticalCurrent / cameraAngleVerticalMax * 5 / 6)) : (1 - Mathf.Abs(cameraAngleVerticalCurrent / cameraAngleVerticalMin * 5 / 6));
        // ENSURE HORIZONTAL CAMERA MOVEMENT SPEED MODIFIER DOESN'T GET TOO LOW
        cameraSpeedMultiplierAtExtremeAngle = Mathf.Clamp(cameraSpeedMultiplierAtExtremeAngle, cameraSpeedMultiplierAtExtremeAngleMin, 1);
        // MAKE HORIZONTAL CAMERA MOVEMENT SPEED MODIFER LESS DRASTIC WHEN USING THIRD PERSON LIMITED CAMERA
        if (cameraMode is CameraMode.ThirdPerson) cameraSpeedMultiplierAtExtremeAngle = 1 - (1 - cameraSpeedMultiplierAtExtremeAngle) / 3;
        CameraRotate(cameraInputOmniscient);
    }
    #endregion

    #region 1ST-PERSON LIMITED
    public void FirstPersonLimitedCameraMovement()
    {
        if (_move.isInMovementCoroutine) return;
        // GET INPUT (RIGHT ANALOG STICK)
        //Vector2 firstPersonLimitedCameraInputVector = CameraInputVector();
        // GET INPUT (LEFT ANALOG STICK & KEYBOARD)
        Vector2 firstPersonLimitedCameraInputVector = _input.AnalogStickLeftInput() + _input.WASDInput();
        // DISALLOW FURTHER MOVEMENT OF CAMERA AT THE END OF ANOTHER MOVEMENT
        if (firstPersonLimitedCameraInputVector.magnitude < firstPersonLimitedCameraInputThreshold && !firstPersonLimitedCameraMoving) canFirstPersonLimitedMovement = true;
        // IF MOVEMENT IS ALLOWED AND ENOUGH INPUT IS DETECED, DO STUFF
        if (canFirstPersonLimitedMovement && firstPersonLimitedCameraInputVector.magnitude > firstPersonLimitedCameraInputThreshold)
        {
            // ADJUST INPUT VECTOR TO BE IN A SINGLE DIRECTION
            Vector2 cameraInputAdjusted = (Mathf.Abs(firstPersonLimitedCameraInputVector.y) > Mathf.Abs(firstPersonLimitedCameraInputVector.x)) ? new Vector2(0, Mathf.Sign(firstPersonLimitedCameraInputVector.y)) : new Vector2(Mathf.Sign(firstPersonLimitedCameraInputVector.x), 0);
            // DISALLOW EXTREME MOVEMENTS
            if (cameraAngleVerticalCurrent == 90 && cameraInputAdjusted == Vector2.up) cameraInputAdjusted = Vector2.zero;
            if (cameraAngleVerticalCurrent == -90 && cameraInputAdjusted == Vector2.down) cameraInputAdjusted = Vector2.zero;
            // MAKE IT SO ONLY LEFT AND RIGHT TURNS ARE POSSIBLE
            cameraInputAdjusted = new Vector2(cameraInputAdjusted.x, 0);
            // START THE MOVEMENT COROUTINE
            StartCoroutine(ExecuteFirstPersonLimitedCameraMovement(cameraInputAdjusted, firstPersonLimitedCameraMoveAngle, firstPersonLimitedCameraMoveTime * 60));
        }
    }

    public IEnumerator ExecuteFirstPersonLimitedCameraMovement(Vector2 cameraInputAdjusted, float anglesToMove, float totalFramesForMovement)
    {
        // UPDATE STATE
        firstPersonLimitedCameraMoving = true;
        canFirstPersonLimitedMovement = false;
        // SIMPLIFTY MOVE SPEED
        float anglesPerFrame = anglesToMove / totalFramesForMovement;
        // MOVE CAMERA ONE FRAME AT A TIME
        for (int i = 0; i < totalFramesForMovement; i++)
        {
            yield return new WaitForEndOfFrame();
            // MOVE HORIZONTALLY
            playerObject.transform.rotation *= Quaternion.Euler(0, cameraInputAdjusted.x * anglesPerFrame, 0);
            // MOVE VERTICALLY
            playerHeadObject.transform.rotation *= Quaternion.Euler(-cameraInputAdjusted.y * anglesPerFrame, 0, 0);
        }
        // UPDATE STATE
        firstPersonLimitedCameraMoving = false;
    }
    #endregion

    #region FOV CONTROL
    public void FieldOfView()
    {
        if (FOVOverride > 0 && FOVLerpSpeedOverride > 0) AdjustFieldOfView(FOVOverride, FOVLerpSpeedOverride);
        else
        {
            if (_playerState.isAiming) AdjustFieldOfView(FOVAiming, FOVLerpSpeedAiming);
            //else if (_playerState.isSprinting) AdjustFieldOfView(FOVSprinting, FOVLerpSpeedSprinting);
            else if (_playerState.isSprinting) AdjustFieldOfView(Mathf.Lerp(FOVDefault, FOVSprinting, _move.moveInputRaw.magnitude), FOVLerpSpeedSprinting);
            else if (!_playerState.isJumping && !_playerState.isFalling) AdjustFieldOfView(FOVDefault, FOVLerpSpeedDefault);
        }
    }

    public void AdjustFieldOfView(float fovTarget, float fovLerpSpeed)
    {
        cameraComponent.fieldOfView = Mathf.MoveTowards(cameraComponent.fieldOfView, fovTarget, fovLerpSpeed * 60 * Time.deltaTime);
    }

    public Vector2 GetCameraFOV()
    {
        FOVCurrentVertical = cameraComponent.fieldOfView;
        // CALCULATE HORIZONTAL FOV FOR USE IN OTHER SCRIPTS
        FOVCurrentHorizontal = 2 * Mathf.Atan(Mathf.Tan(FOVCurrentVertical / 2 * Mathf.Deg2Rad) * Screen.width / Screen.height) * Mathf.Rad2Deg;
        return new Vector2(FOVCurrentHorizontal, FOVCurrentVertical);
    }

    public void ResetFOVOverride()
    {
        FOVOverride = 0;
        FOVLerpSpeedOverride = 0;
    }

    public void SetFOVOverride(float FOVOverrideTarget, float FOVLerpSpeedOverrideTarget)
    {
        FOVOverride = FOVOverrideTarget;
        FOVLerpSpeedOverride = FOVLerpSpeedOverrideTarget;
    }
    #endregion

    #region UNFINISHED
    //private void CalculateFlipTurn()
    //{
    //if (_input.flipTurnInput && !executingFlipTurn)
    //{
    //    StartCoroutine(ExecuteFlipTurn());
    //}
    //}

    //private IEnumerator ExecuteFlipTurn()
    //{
    //    executingFlipTurn = true;
    //    _stateCollector.hasControlOfCamera = false;
    //    //SET TARGET ANGLE FOR FLIPTURN
    //    float cameraAngleHorizontalTarget = cameraAngleHorizontal + 180;
    //    if (cameraAngleHorizontalTarget > 360) cameraAngleHorizontalTarget -= 360;
    //    //MOVE CAMERA ANGLE TO TARGET ANGLE GRADUALLY
    //    while (Mathf.Abs(cameraAngleHorizontal - cameraAngleHorizontalTarget) > 1f)
    //    {
    //        cameraAngleHorizontal = Mathf.Lerp(cameraAngleHorizontal, cameraAngleHorizontalTarget, flipTurnLerpSpeed);
    //        playerContainerTransform.localRotation = Quaternion.Euler(0, cameraAngleHorizontal, 0); //LEFT/RIGHT (controls player container)
    //        yield return null;
    //    }
    //    //SET CAMERA ANGLE TO TARGET ANGLE
    //    cameraAngleHorizontal = cameraAngleHorizontalTarget;
    //    //
    //    _stateCollector.hasControlOfCamera = true;
    //    executingFlipTurn = false;
    //}
    #endregion
}