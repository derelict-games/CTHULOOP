using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectorScript : MonoBehaviour
{
    #region GENERAL
    [Header("GENERAL")]
    public GameObject devObject;
    public DevScript _dev;
    public TaskMasterScript _task;
    public InputCollectorScript _input;
    public SpawnScript _spawn;
    public PreferencesManagerScript _preferences;
    public GameObject inventoryGameObject;
    public PlayerInventoryScript _inventory;
    public GameObject gameControllerObject;
    public GameControllerLevelScript _gameController;
    public GameStateCollectorScript _gameState;
    public PlayerStateCollectorScript _playerState;
    #endregion
    
    #region CAMERA
    [Header("CAMERA")]
    public GameObject cameraObject;
    public CameraControllerScript _camera;
    public CameraShakeScript _cameraShake;
    public HeadBobController _headBob;
    #endregion
    
    #region PLAYER
    [Header("PLAYER")]
    public GameObject playerObject;
    public GameObject playerBodyObject;
    public Rigidbody playerRigidBody;
    public PlayerMovementScript _move;
    //public PlayerCrouchScript _crouch;
    public PlayerJumpController _jump;
    public GameObject playerFeetObject;
    public GroundCheckScript _groundCheck;
    public FootstepScript _footstep;
    public GameObject playerHandLeftObject;
    public PlayerHandScript _playerHandLeft;
    public GameObject playerHandRightObject;
    public PlayerHandScript _playerHandRight;
    public GameObject playerTelekinesisObject;
    public PlayerTelekinesisScript _telekinesis;
    public GameObject inclineRepresentationObject;
    public InclineCheckScript _inclineCheckScript;
    public GameObject playerHeadObject;
    public AudioSource playerHeadAudioSource;
    public ObjectLookScript _objectLook;
    public AudioSource playerEarLeftAudioSource;
    public AudioSource playerEarRightAudioSource;
    #endregion
    
    #region ATMOSPHERE
    [Header("ATMOSPHERE")]
    public GameObject weatherObject;
    public WeatherEffectScript _weather;
    public AudioSource ambiencePlayer;
    public MusicPlayerScript _ambience;
    #endregion
    
    #region HUD
    [Header("HUD")]
    public GameObject HUDObject;
    public HUDScript _HUD;
    public GameObject menuObject;
    public MenuScript _menu;
    public PauseScript _pause;
    public OptionsPanelScript _options;
    public ControlsPanelScript _controls;
    public GameObject screenEffectsCanvas;
    public ScreenEffectsScript _screenEffects;
    public InputSymbolsScript _symbol;
    public TextPromptScript _textPrompt;
    public ExpositionScript _exposition;
    public DialogueDisplayScript _dialogueDisplay;
    public DialogueDumpScript _dialogueDump;
    #endregion
    
    #region GAME SPECIFIC
    [Header("GAME SPECIFIC")]
    public GameObject cthulhuObject;
    public CthulhuScript _cthulhu;
    public GameObject cthulhuHeadObject;
    public GameObject cultistObject;
    public CultistScript _cultist;
    public GameObject madnessGaugeObject;
    public PlayerMadnessScript _madness;
    public GameObject armillarySphereObject;
    public ArmillarySphereScript _armillary;
    public GameObject loopRoomObject;
    public LoopRoomScript _loopRoom;
    public GameObject elevatorEntryObject;
    public GameObject elevatorEscapeObject;
    public GameObject torchObject;
    public GameObject topsideLevelObject;
    public GameObject shrineLevelObject;
    public GameObject dreamLevelObject;
    public CthulhuDreamScript _dream;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        //FindAllTheThings();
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
    //    //_crouch = RyanMethod.GetComponentFromGameObject<PlayerCrouchScript>(playerObject);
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
    //    _options = RyanMethod.GetComponentFromGameObject<OptionsPanelScript>(RyanMethod.FindGameObjectWithString("OptionsMenuPanel"));
    //    _controls = RyanMethod.GetComponentFromGameObject<ControlsPanelScript>(RyanMethod.FindGameObjectWithString("ControlsMenuPanel"));
    //    // OTHER
    //    if (playerObject != null) playerObject.TryGetComponent<Rigidbody>(out playerRigidBody);
    //    //Debug.Log("things found!");
    //    cthulhuObject = RyanMethod.FindGameObjectWithString("Cthulhu");
    //    cthulhuHeadObject = RyanMethod.FindGameObjectWithString(cthulhuObject.transform, "CthulhuHead");
    //    _cthulhu = RyanMethod.GetComponentFromGameObject<CthulhuScript>(cthulhuObject);
    //    _dream = RyanMethod.GetComponentFromGameObject<CthulhuDreamScript>(dreamLevelObject);
    //    _cultist = RyanMethod.GetComponentFromGameObject<CultistScript>(cultistObject);
    //    // COMPONENTS
    //    playerEarLeftAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject.transform.Find("PlayerEarLeft").gameObject);
    //    playerEarRightAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject.transform.Find("PlayerEarRight").gameObject);
    //    playerHeadAudioSource = RyanMethod.GetComponentFromGameObject<AudioSource>(playerHeadObject);
    //    ambiencePlayer = RyanMethod.GetComponentFromGameObject<AudioSource>(RyanMethod.FindGameObjectWithString("AmbiencePlayer"));
    //}
}
