using TMPro;
using UnityEngine;

public class DevScript : RyanBehaviour
{
    #region TIME
    [Header("TIME")]
    public int updates;
    public int fixedUpdates;
    public float gameTimeScaled;
    public float gameTimeUnscaled;
    #endregion

    #region BUILD
    [Header("BUILD")]
    public bool build;
    #endregion

    #region DEV TOOLS
    [Header("DEV TOOLS")]
    public bool disableMouseInput;
    public bool useRealtimeInputsCanvas = true;
    public bool showRyanMethodWarningLogs;
    public bool skipMainMenu;
    public bool displayDevDebugLogs;
    public bool displayMethodEntryLogs;
    public bool disableScreenEffects;
    #endregion

    #region PROGRESSION
    [Header("PROGRESSION")]
    [SerializeField] public SpawnScript.Checkpoint devCheckpoint;
    public Transform customSpawnPoint;
    #endregion

    #region OTHER
    [Header("OTHER")]
    RuntimePlatform platform;
    public TextMeshProUGUI debugText0;
    public TextMeshProUGUI debugText1;
    public TextMeshProUGUI debugText2;
    #endregion

    //[Range(0, 1)] public float timeScaleCustom = 1;

    #region DEV
    [Header("DEV")]
    public Transform teleportPlayerTransform;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        if (build) BuildSettings();
        // WHICH PLATFORM IS THIS BEING RUN ON?
        platform = Application.platform;
        debugText0 = RyanMethod.GetComponentFromGameObject<TextMeshProUGUI>(RyanMethod.FindGameObjectWithString("DebugSideText0"));
        //debugText1 = RyanMethod.GetComponentFromGameObject<TextMeshProUGUI>(RyanMethod.FindGameObjectWithString("DebugSideText1"));
        //debugText2 = RyanMethod.GetComponentFromGameObject<TextMeshProUGUI>(RyanMethod.FindGameObjectWithString("DebugSideText2"));
        transform.Find("RealTimeInputsCanvas").gameObject.SetActive(useRealtimeInputsCanvas);
    }

    void BuildSettings()
    {
        disableMouseInput = false;
        useRealtimeInputsCanvas = false;
        showRyanMethodWarningLogs = false;
        skipMainMenu = false;
        displayDevDebugLogs = false;
        displayMethodEntryLogs = false;
        disableScreenEffects = false;
        devCheckpoint = SpawnScript.Checkpoint.GameStart;
        customSpawnPoint = null;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        //GameSpawn();
        // OPTION TO START WITH MENU HIDDEN (MAINLY FOR TESTING)
        if (skipMainMenu) _menu.ExitMenu();
    }

    //void GameSpawn()
    //{
    //    if (displayMethodEntryLogs) Debug.LogWarning("DevScript: GameSpawn()");
    //    _spawn.UpdateCheckpoint(devCheckpoint);
    //    _spawn.RespawnAtCheckpoint();
    //    //if (customSpawnPoint != null) _spawn.SpawnPlayer(customSpawnPoint);
    //}

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        updates++;
        gameTimeScaled = Time.time;
        gameTimeUnscaled = Time.unscaledTime;
        //Time.timeScale = timeScaleCustom;
        if (_input.debugInputPressed) _options.GraphicsQualityToggle();
        if (!build)
        {
            if (_input.faceButtonEastInputPressed) _spawn.RespawnAtCheckpoint();
            if (_input.faceButtonNorthInputPressed) TeleportPlayer();
            if (_input.faceButtonWestInputPressed) _gameController.currentLoopComplete = true;
        }
    }

    void TeleportPlayer()
    {
        playerObject.transform.position = teleportPlayerTransform.position;
        playerObject.transform.rotation = teleportPlayerTransform.rotation;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        fixedUpdates++;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DisplayDebugText(string text)
    {
        if (!displayDevDebugLogs) return;
        debugText0.enabled = true;
        debugText0.color = Color.white;
        debugText0.text = text;
    }

    public void DisplayDebugText(TextMeshProUGUI debugText, string text)
    {
        if (!displayDevDebugLogs) return;
        debugText.enabled = true;
        debugText.color = Color.white;
        debugText.text = text;
    }

    //public void DebugInputCustomMethod()
    //{
    //    if (displayMethodEntryLogs) Debug.LogWarning("DevScript: DebugInputCustomMethod()");
    //    _spawn.RespawnAtCheckpoint();
    //}
}