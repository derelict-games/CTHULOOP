using UnityEngine;
using static SpawnScript;

public class PortalContainerScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    [HideInInspector] public PortalScreenScript[] _portalScreens;
    [HideInInspector] public PortalScreenScript _portalScreenA;
    [HideInInspector] public PortalScreenScript _portalScreenB;
    #endregion

    #region PORTALS
    [Header("PORTALS")]
    [HideInInspector] public GameObject portalA;
    [HideInInspector] public GameObject portalB;
    [HideInInspector] public GameObject[] portals;
    #endregion

    #region PORTAL SCREENS
    [Header("PORTAL SCREENS")]
    [HideInInspector] public GameObject portalScreenA;
    [HideInInspector] public GameObject portalScreenB;
    [HideInInspector] public GameObject[] portalScreens;
    #endregion

    #region PORTAL COLOR
    [Header("PORTAL COLOR")]
    public Color portalScreenColor;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource portalAudioSource;
    AudioClip portalWarpAudioClip;
    #endregion

    GameObject lagObject;
    public Vector3 portalAPosition;
    public Vector3 portalBPosition;
    public float portalDistanceFromPlayerMin;
    [Range(1, 100)] public float ambientFogAdjustmentDistanceThresholdMax;
    public float ambientFogAdjustmentDistanceThresholdMin = 10;
    [Range(1, 1000)] public float ambientFogDensityMax;
    public float ambientFogBeforeOverride;
    public float ambientFogDensityTarget;
    AudioReverbZone reverbZone;
    [Range(1, 1000)] public float reverbZoneReflectionsMax;
    public float reverbZoneReflectionsBeforeOverride;
    public float reverbZoneReflectionsTarget;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
        GiveStuff();
        reverbZone = RyanMethod.GetComponentFromGameObject<AudioReverbZone>(RyanMethod.FindGameObjectWithString("Level_Shrine"));
        //foreach (GameObject portalScreen in portalScreens) ChangePortalScreenColor(portalScreen, portalScreenColor);
    }

    void FindStuff()
    {
        // GET PORTALS
        portalA = transform.Find("PortalA").gameObject;
        portalB = transform.Find("PortalB").gameObject;
        portals = new GameObject[2] { portalA, portalB };
        // GET PORTAL SCREENS
        portalScreenA = portalA.transform.Find("PortalScreenFront").gameObject;
        portalScreenB = portalB.transform.Find("PortalScreenFront").gameObject;
        portalScreens = new GameObject[2] { portalScreenA, portalScreenB };
        // GET PORTAL SCREEN SCRIPTS
        _portalScreenA = portalScreenA.GetComponent<PortalScreenScript>();
        _portalScreenB = portalScreenB.GetComponent<PortalScreenScript>();
        _portalScreens = new PortalScreenScript[2] { _portalScreenA, _portalScreenB };
        // GET AUDIOSOURCE
        portalAudioSource = GetComponent<AudioSource>();
        portalWarpAudioClip = Resources.Load("Sounds/warpSound") as AudioClip;
        // GET LAG OBJECT
        lagObject = GameObject.Find("LagObject");
        ///
        //exitRoomA = GameObject.Find("ExitRoomA").transform;
        //exitRoomB = GameObject.Find("ExitRoomB").transform;
        //exitRoomAPositionInitial = exitRoomA.position;
        //exitRoomBPositionInitial = exitRoomB.position;
    }

    void GiveStuff()
    {
        _portalScreenA._portalContainer = this.gameObject.GetComponent<PortalContainerScript>();
        _portalScreenB._portalContainer = this.gameObject.GetComponent<PortalContainerScript>();
    }

    //void ChangePortalScreenColor(GameObject portalScreen, Color color)
    //{
    //    Material portalScreenMaterial = portalScreen.GetComponent<MeshRenderer>().material;
    //    // CONVERT OWNING PLANET COLOR TO HSV FORMAT
    //    Color.RGBToHSV(color, out float h, out float s, out float v);
    //    // MAKE A NEW MATERIAL TO APPLY AN INSTANCE-SPECIFIC COLOR TO
    //    Material portalScreenMaterialNew = Instantiate(portalScreenMaterial);
    //    // USE OWNING PLANET'S H VALUE TO APPLY COLOR TO PORTAL MATERIAL
    //    portalScreenMaterialNew.color = Color.HSVToRGB(h, 1, 1);
    //    // CALCULATE FACTOR WE WILL NEED TO APPLY THE INTENSITY TO THE COLOR
    //    float intensityFactor = Mathf.Pow(2, 1.5f);
    //    //float intensityFactor = 0;
    //    // APPLY INTENSITY TO PORTAL MATERIAL COLOR
    //    portalScreenMaterialNew.color *= intensityFactor;
    //    // APPLY NEWLY INSTANTIATED & COLORED MATERIAL TO PORTAL
    //    portalScreen.GetComponent<MeshRenderer>().material = portalScreenMaterialNew;
    //}

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        RampUpFogWhenNearPortal();
    }

    void RampUpFogWhenNearPortal()
    {
        // FIND AMBIENT FOG DENSITY BEFORE THE OVERRIDE
        // FIND PORTAL POSITIONS
        portalAPosition = portalA.transform.position;
        portalBPosition = portalB.transform.position;
        // FIND MIN PORTAL DISTANCE FROM PLAYER
        float playerDistanceFromPortalA = (portalAPosition - playerObject.transform.position).magnitude;
        float playerDistanceFromPortalB = (portalBPosition - playerObject.transform.position).magnitude;
        portalDistanceFromPlayerMin = (playerDistanceFromPortalA < playerDistanceFromPortalB) ? playerDistanceFromPortalA : playerDistanceFromPortalB;
        // RAMP UP FOG
        if (portalDistanceFromPlayerMin < ambientFogAdjustmentDistanceThresholdMax)
        {
            ambientFogDensityTarget = Mathf.Lerp(ambientFogBeforeOverride, ambientFogDensityMax, Mathf.InverseLerp(ambientFogAdjustmentDistanceThresholdMax, ambientFogAdjustmentDistanceThresholdMin, portalDistanceFromPlayerMin));
            reverbZone.reflections = Mathf.RoundToInt(Mathf.Lerp(reverbZoneReflectionsBeforeOverride, reverbZoneReflectionsMax, Mathf.InverseLerp(ambientFogAdjustmentDistanceThresholdMax, ambientFogAdjustmentDistanceThresholdMin, portalDistanceFromPlayerMin)));
            _weather.AmbientFogOverride(ambientFogDensityTarget);
        }
        else
        {
            ambientFogBeforeOverride = _weather.ambientFogDensity;
            reverbZoneReflectionsBeforeOverride = reverbZone.reflections;
            _weather.AmbientFogOverride(false);
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //public void TeleportPlayer(GameObject teleportee, GameObject portalScreenInitial)
    //{
    //    // FIND WARP DESTINATION
    //    GameObject portalScreenDestination = (portalScreenInitial == portalScreenA) ? portalScreenB : portalScreenA;
    //    // PLAY AUDIO
    //    //PlayPortalWarpSound();
    //    // GET PLAYER POSITION/ROTATION W.R.T. INITIAL PORTAL
    //    teleportee.transform.parent = portalScreenInitial.transform.parent;
    //    Vector3 localPosition = teleportee.transform.localPosition;
    //    Quaternion localRotation = teleportee.transform.localRotation;
    //    // REPOSITION/ROTATE PLAYER TO OTHER PORTAL
    //    teleportee.transform.parent = portalScreenDestination.transform.parent;
    //    teleportee.transform.localPosition = localPosition;
    //    teleportee.transform.localRotation = localRotation;
    //    // SET PLAYER'S PARENT BACK TO NULL
    //    teleportee.transform.parent = null;
    //    // ROTATE HAND LAG OBJECT TO MATCH PLAYER
    //    lagObject.transform.rotation = teleportee.transform.rotation;
    //    portalScreenDestination.GetComponent<PortalScreenScript>().portalTriggerStale = true;
    //    HandleProgression();
    //}
    //public void TeleportPlayer(GameObject teleportee, GameObject portalScreenInitial)
    //{
    //    if (_dev.displayMethodEntryLogs) Debug.LogWarning("PortalContainerScript: TeleportPlayer()");
    //    // FIND WARP DESTINATION
    //    GameObject portalScreenDestination = (portalScreenInitial == portalScreenA) ? portalScreenB : portalScreenA;
    //    if (portalScreenInitial == portalScreenA) playerObject.transform.parent = (exitsFlipped) ? exitRoomB : exitRoomA;
    //    else playerObject.transform.parent = (exitsFlipped) ? exitRoomA : exitRoomB;
    //    exitRoomA.position = (exitsFlipped) ? exitRoomAPositionInitial : exitRoomBPositionInitial;
    //    exitRoomB.position = (exitsFlipped) ? exitRoomBPositionInitial : exitRoomAPositionInitial;
    //    playerObject.transform.parent = null;
    //    //portalScreenDestination.GetComponent<PortalScreenScript>().portalTriggerStale = true;
    //    HandleProgression();
    //    exitsFlipped = !exitsFlipped;
    //}

    public void PlayPortalWarpSound()
    {
        portalAudioSource.PlayOneShot(portalWarpAudioClip);
    }

    public void ActivateOrDeactivatePortals(bool activate)
    {
        portalScreenA.SetActive(activate);
        portalScreenB.SetActive(activate);
    }
}