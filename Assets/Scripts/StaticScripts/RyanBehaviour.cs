using UnityEditor.Rendering;
using UnityEngine;

public class RyanBehaviour : MonoBehaviour
{
    [HideInInspector] public CollectorScript _collector;

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    [HideInInspector] public DevScript _dev;
    [HideInInspector] public TaskMasterScript _task;
    [HideInInspector] public InputCollectorScript _input;
    [HideInInspector] public GameStateCollectorScript _gameState;
    [HideInInspector] public PlayerStateCollectorScript _playerState;
    [HideInInspector] public PreferencesManagerScript _preferences;
    [HideInInspector] public MenuScript _menu;
    [HideInInspector] public MusicPlayerScript _ambience;
    [HideInInspector] public CameraControllerScript _camera;
    [HideInInspector] public HeadBobController _headBob;
    [HideInInspector] public CameraShakeScript _cameraShake;
    [HideInInspector] public PlayerJumpController _jump;
    //[HideInInspector] public PlayerCrouchScript _crouch;
    [HideInInspector] public PlayerMovementScript _move;
    [HideInInspector] public GroundCheckScript _groundCheck;
    [HideInInspector] public InclineCheckScript _inclineCheckScript;
    [HideInInspector] public PlayerInventoryScript _inventory;
    [HideInInspector] public ScreenEffectsScript _screenEffects;
    [HideInInspector] public PauseScript _pause;
    [HideInInspector] public ObjectLookScript _objectLook;
    [HideInInspector] public GameControllerLevelScript _gameController;
    [HideInInspector] public OptionsPanelScript _options;
    [HideInInspector] public ControlsPanelScript _controls;
    [HideInInspector] public DialogueDisplayScript _dialogueDisplay;
    [HideInInspector] public DialogueDumpScript _dialogueDump;
    [HideInInspector] public WeatherEffectScript _weather;
    [HideInInspector] public InputSymbolsScript _symbol;
    [HideInInspector] public TextPromptScript _textPrompt;
    [HideInInspector] public PlayerHandScript _playerHandLeft;
    [HideInInspector] public PlayerHandScript _playerHandRight;
    [HideInInspector] public PlayerTelekinesisScript _telekinesis;
    [HideInInspector] public ExpositionScript _exposition;
    [HideInInspector] public HUDScript _HUD;
    [HideInInspector] public CthulhuScript _cthulhu;
    [HideInInspector] public PlayerMadnessScript _madness;
    [HideInInspector] public CthulhuDreamScript _dream;
    [HideInInspector] public SpawnScript _spawn;
    [HideInInspector] public CultistScript _cultist;
    [HideInInspector] public FootstepScript _footstep;
    [HideInInspector] public LoopRoomScript _loopRoom;
    [HideInInspector] public ArmillarySphereScript _armillary;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    [HideInInspector] public GameObject devObject;
    [HideInInspector] public GameObject gameControllerObject;
    [HideInInspector] public GameObject menuObject;
    [HideInInspector] public GameObject playerObject;
    [HideInInspector] public GameObject playerHeadObject;
    [HideInInspector] public GameObject playerBodyObject;
    [HideInInspector] public GameObject playerHandLeftObject;
    [HideInInspector] public GameObject playerHandRightObject;
    [HideInInspector] public GameObject playerFeetObject;
    [HideInInspector] public GameObject playerTelekinesisObject;
    [HideInInspector] public GameObject inventoryGameObject;
    [HideInInspector] public GameObject cameraObject;
    [HideInInspector] public GameObject HUDObject;
    [HideInInspector] public GameObject gravityObject;
    [HideInInspector] public GameObject inclineRepresentationObject;
    [HideInInspector] public GameObject screenEffectsCanvas;
    [HideInInspector] public GameObject weatherObject;
    [HideInInspector] public GameObject cthulhuObject;
    [HideInInspector] public GameObject cthulhuHeadObject;
    [HideInInspector] public GameObject cthulhuDreamObject;
    [HideInInspector] public GameObject cultistObject;
    [HideInInspector] public GameObject topsideLevelObject;
    [HideInInspector] public GameObject shrineLevelObject;
    [HideInInspector] public GameObject dreamLevelObject;
    [HideInInspector] public GameObject torchObject;
    [HideInInspector] public GameObject elevatorEntryObject;
    [HideInInspector] public GameObject elevatorEscapeObject;
    [HideInInspector] public GameObject madnessGaugeObject;
    [HideInInspector] public GameObject loopRoomObject;
    [HideInInspector] public GameObject armillarySphereObject;
    #endregion

    #region COMPONENTS
    [Header("COMPONENTS")]
    [HideInInspector] public Rigidbody playerRigidBody;
    [HideInInspector] public AudioSource playerEarLeftAudioSource;
    [HideInInspector] public AudioSource playerEarRightAudioSource;
    [HideInInspector] public AudioSource playerHeadAudioSource;
    [HideInInspector] public AudioSource ambiencePlayer;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        FindAllTheThings();
        //base.FindAllTheThings(); // USE THIS IN THE "START" METHOD OF ALL OF ITS INHERITORS!!!
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //public void FindAllTheThings()
    //{
    //    // GAME OBJECTS
    //    devObject = RyanMethod.FindGameObjectWithString("DEV");
    //    gameControllerObject = RyanMethod.FindGameObjectWithString("GAME");
    //    HUDObject = RyanMethod.FindGameObjectWithString("HUD");
    //    playerObject = RyanMethod.FindGameObjectWithString("PLAYER");
    //    playerHeadObject = RyanMethod.FindGameObjectWithString("PlayerHead");
    //    playerBodyObject = RyanMethod.FindGameObjectWithString("PlayerBody");
    //    playerHandLeftObject = RyanMethod.FindGameObjectWithString("PlayerHandLeft");
    //    playerHandRightObject = RyanMethod.FindGameObjectWithString("PlayerHandRight");
    //    inventoryGameObject = RyanMethod.FindGameObjectWithString("INVENTORY");
    //    playerFeetObject = RyanMethod.FindGameObjectWithString("PlayerFeet");
    //    inclineRepresentationObject = RyanMethod.FindGameObjectWithString("InclineRepresentationObject");
    //    cameraObject = RyanMethod.FindGameObjectWithString("CAMERA");
    //    screenEffectsCanvas = RyanMethod.FindGameObjectWithString("SCREEN EFFECTS");
    //    weatherObject = RyanMethod.FindGameObjectWithString("WEATHER");
    //    playerTelekinesisObject = RyanMethod.FindGameObjectWithString("PlayerTelekinesis");
    //    menuObject = RyanMethod.FindGameObjectWithString("MENU");
    //    cultistObject = RyanMethod.FindGameObjectWithString("Cultist");
    //    topsideLevelObject = RyanMethod.FindGameObjectWithString("Level_Topside");
    //    shrineLevelObject = RyanMethod.FindGameObjectWithString("Level_Shrine");
    //    dreamLevelObject = RyanMethod.FindGameObjectWithString("Level_Dream");
    //    torchObject = RyanMethod.FindGameObjectWithString("Torch");
    //    elevatorEntryObject = RyanMethod.FindGameObjectWithString("Elevator (Entry)");
    //    elevatorEscapeObject = RyanMethod.FindGameObjectWithString("Elevator (Escape)");
    //    madnessGaugeObject = RyanMethod.FindGameObjectWithString("MADNESS");
    //    loopRoomObject = RyanMethod.FindGameObjectWithString("LoopRoom");
    //    armillarySphereObject = RyanMethod.FindGameObjectWithString("ArmillarySphere");
    //    if (HUDObject != null) HUDObject.SetActive(true);
    //    // SCRIPTS
    //    _dev = RyanMethod.GetComponentFromGameObject<DevScript>(devObject);
    //    _spawn = RyanMethod.GetComponentFromGameObject<SpawnScript>(RyanMethod.FindGameObjectWithString("SPAWN"));
    //    _task = RyanMethod.GetComponentFromGameObject<TaskMasterScript>(gameControllerObject);
    //    _screenEffects = RyanMethod.GetComponentFromGameObject<ScreenEffectsScript>(screenEffectsCanvas);
    //    _input = RyanMethod.GetComponentFromGameObject<InputCollectorScript>(RyanMethod.FindGameObjectWithString("INPUT"));
    //    if (_input == null)
    //    {
    //        GameObject inputObject = Instantiate(Resources.Load("Prefabs/INPUT") as GameObject);
    //        inputObject.name = "INPUT";
    //        _input = RyanMethod.GetComponentFromGameObject<InputCollectorScript>(inputObject);
    //    }
    //    _preferences = RyanMethod.GetComponentFromGameObject<PreferencesManagerScript>(RyanMethod.FindGameObjectWithString("PREFERENCES"));
    //    _gameState = RyanMethod.GetComponentFromGameObject<GameStateCollectorScript>(gameControllerObject);
    //    _dialogueDisplay = RyanMethod.GetComponentFromGameObject<DialogueDisplayScript>(RyanMethod.FindGameObjectWithString("DIALOGUE"));
    //    _dialogueDump = RyanMethod.GetComponentFromGameObject<DialogueDumpScript>(RyanMethod.FindGameObjectWithString("DIALOGUE"));
    //    _weather = RyanMethod.GetComponentFromGameObject<WeatherEffectScript>(weatherObject);
    //    _symbol = RyanMethod.GetComponentFromGameObject<InputSymbolsScript>(HUDObject);
    //    _playerHandLeft = RyanMethod.GetComponentFromGameObject<PlayerHandScript>(playerHandLeftObject);
    //    _playerHandRight = RyanMethod.GetComponentFromGameObject<PlayerHandScript>(playerHandRightObject);
    //    _inventory = RyanMethod.GetComponentFromGameObject<PlayerInventoryScript>(inventoryGameObject);
    //    _playerState = RyanMethod.GetComponentFromGameObject<PlayerStateCollectorScript>(playerObject);
    //    _jump = RyanMethod.GetComponentFromGameObject<PlayerJumpController>(playerObject);
    //    _crouch = RyanMethod.GetComponentFromGameObject<PlayerCrouchScript>(playerObject);
    //    _move = RyanMethod.GetComponentFromGameObject<PlayerMovementScript>(playerObject);
    //    _objectLook = RyanMethod.GetComponentFromGameObject<ObjectLookScript>(playerHeadObject);
    //    _headBob = RyanMethod.GetComponentFromGameObject<HeadBobController>(playerHeadObject);
    //    _groundCheck = RyanMethod.GetComponentFromGameObject<GroundCheckScript>(playerFeetObject);
    //    _footstep = RyanMethod.GetComponentFromGameObject<FootstepScript>(playerFeetObject);
    //    _gameController = RyanMethod.GetComponentFromGameObject<GameControllerLevelScript>(gameControllerObject);
    //    _ambience = RyanMethod.GetComponentFromGameObject<MusicPlayerScript>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
    //    if (playerObject != null) _inclineCheckScript = playerObject.GetComponentInChildren<InclineCheckScript>();
    //    _telekinesis = RyanMethod.GetComponentFromGameObject<PlayerTelekinesisScript>(playerTelekinesisObject);
    //    _camera = RyanMethod.GetComponentFromGameObject<CameraControllerScript>(cameraObject);
    //    _cameraShake = RyanMethod.GetComponentFromGameObject<CameraShakeScript>(cameraObject);
    //    _pause = RyanMethod.GetComponentFromGameObject<PauseScript>(RyanMethod.FindGameObjectWithString("MENU"));
    //    _textPrompt = RyanMethod.GetComponentFromGameObject<TextPromptScript>(RyanMethod.FindGameObjectWithString("TextPromptMainText"));
    //    _HUD = RyanMethod.GetComponentFromGameObject<HUDScript>(RyanMethod.FindGameObjectWithString("HUD"));
    //    _menu = RyanMethod.GetComponentFromGameObject<MenuScript>(menuObject);
    //    _exposition = RyanMethod.GetComponentFromGameObject<ExpositionScript>(RyanMethod.FindGameObjectWithString("ExpositionPanel"));
    //    _madness = RyanMethod.GetComponentFromGameObject<PlayerMadnessScript>(madnessGaugeObject);
    //    _loopRoom = RyanMethod.GetComponentFromGameObject<LoopRoomScript>(loopRoomObject);
    //    _armillary = RyanMethod.GetComponentFromGameObject<ArmillarySphereScript>(armillarySphereObject);
    //    _options = _menu.optionsScript;
    //    _controls = _menu.controlsScript;
    //    //_options = RyanMethod.GetComponentFromGameObject<OptionsPanelScript>(RyanMethod.FindGameObjectWithString("OptionsMenuPanel"));
    //    //if (!(bool)_options) _options = menuObject.GetComponentInChildren<OptionsPanelScript>(true);
    //    //_controls = menuObject.GetComponentInChildren<ControlsPanelScript>();
    //    //_controls = RyanMethod.GetComponentFromGameObject<ControlsPanelScript>(RyanMethod.FindGameObjectWithString("ControlsMenuPanel"));
    //    // OTHER
    //    if (playerObject != null) playerObject.TryGetComponent<Rigidbody>(out playerRigidBody);
    //    //Debug.Log("things found!");
    //    //cthulhuObject = RyanMethod.FindGameObjectWithString("Cthulhu");
    //    cthulhuObject = _gameController.object_Cthulhu;
    //    cthulhuHeadObject = RyanMethod.FindGameObjectWithString(cthulhuObject.transform, "CthulhuHead");
    //    //cthulhuDreamObject = RyanMethod.FindGameObjectWithString("Level_Dream");
    //    cthulhuDreamObject = _gameController.level_Dream;
    //    _cthulhu = RyanMethod.GetComponentFromGameObject<CthulhuScript>(cthulhuObject);
    //    _dream = RyanMethod.GetComponentFromGameObject<CthulhuDreamScript>(cthulhuDreamObject);
    //    _cultist = RyanMethod.GetComponentFromGameObject<CultistScript>(cultistObject);
    //    // COMPONENTS
    //    playerEarLeftAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject.transform.Find("PlayerEarLeft").gameObject);
    //    playerEarRightAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject.transform.Find("PlayerEarRight").gameObject);
    //    playerHeadAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject);
    //    ambiencePlayer = RyanMethod.GetComponentFromGameObject<AudioSource>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
    //}

    public void FindAllTheThings()
    {
        devObject = RyanMethod.FindGameObjectWithString("DEV");
        _collector = RyanMethod.GetComponentFromGameObject<CollectorScript>(devObject);
        // GAME OBJECTS
        gameControllerObject = _collector.gameControllerObject;
        HUDObject = _collector.HUDObject;
        playerObject = _collector.playerObject;
        playerHeadObject = _collector.playerHeadObject;
        playerBodyObject = _collector.playerBodyObject;
        playerHandLeftObject = _collector.playerHandLeftObject;
        playerHandRightObject = _collector.playerHandRightObject;
        inventoryGameObject = _collector.inventoryGameObject;
        playerFeetObject = _collector.playerFeetObject;
        inclineRepresentationObject = _collector.inclineRepresentationObject;
        cameraObject = _collector.cameraObject;
        screenEffectsCanvas = _collector.screenEffectsCanvas;
        weatherObject = _collector.weatherObject;
        playerTelekinesisObject = _collector.playerTelekinesisObject;
        menuObject = _collector.menuObject;
        cultistObject = _collector.cultistObject;
        topsideLevelObject = _collector.topsideLevelObject;
        shrineLevelObject = _collector.shrineLevelObject;
        dreamLevelObject = _collector.dreamLevelObject;
        torchObject = _collector.torchObject;
        elevatorEntryObject = _collector.elevatorEntryObject;
        elevatorEscapeObject = _collector.elevatorEscapeObject;
        madnessGaugeObject = _collector.madnessGaugeObject;
        loopRoomObject = _collector.loopRoomObject;
        armillarySphereObject = _collector.armillarySphereObject;
        if (HUDObject != null) HUDObject.SetActive(true);
        // SCRIPTS
        _dev = _collector._dev;
        _spawn = _collector._spawn;
        _task = _collector._task;
        _screenEffects = _collector._screenEffects;
        _input = _collector._input;
        _preferences = _collector._preferences;
        _gameState = _collector._gameState;
        _dialogueDisplay = _collector._dialogueDisplay;
        _dialogueDump = _collector._dialogueDump;
        _weather = _collector._weather;
        _symbol = _collector._symbol;
        _playerHandLeft = _collector._playerHandLeft;
        _playerHandRight = _collector._playerHandRight;
        _inventory = _collector._inventory;
        _playerState = _collector._playerState;
        _jump = _collector._jump;
        //_crouch = _collector._crouch;
        _move = _collector._move;
        _objectLook = _collector._objectLook;
        _headBob = _collector._headBob;
        _groundCheck = _collector._groundCheck;
        _footstep = _collector._footstep;
        _gameController = _collector._gameController;
        _ambience = _collector._ambience;
        _inclineCheckScript = _collector._inclineCheckScript;
        _telekinesis = _collector._telekinesis;
        _camera = _collector._camera;
        _cameraShake = _collector._cameraShake;
        _pause = _collector._pause;
        _textPrompt = _collector._textPrompt;
        _HUD = _collector._HUD;
        _menu = _collector._menu;
        _exposition = _collector._exposition;
        _madness = _collector._madness;
        _loopRoom = _collector._loopRoom;
        _armillary = _collector._armillary;
        _options = _collector._options;
        _controls = _collector._controls;
        // OTHER
        playerRigidBody = _collector.playerRigidBody;
        cthulhuObject = _collector.cthulhuObject;
        cthulhuHeadObject = _collector.cthulhuHeadObject;
        cthulhuDreamObject = _collector.dreamLevelObject;
        _cthulhu = _collector._cthulhu;
        _dream = _collector._dream;
        _cultist = _collector._cultist;
        // COMPONENTS
        playerEarLeftAudioSource = _collector.playerEarLeftAudioSource;
        playerEarRightAudioSource = _collector.playerEarRightAudioSource;
        playerHeadAudioSource = _collector.playerHeadAudioSource;
        ambiencePlayer = _collector.ambiencePlayer;
    }
}