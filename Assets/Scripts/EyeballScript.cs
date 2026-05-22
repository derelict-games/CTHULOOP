using UnityEngine;
using UnityEngine.InputSystem.Utilities;

public class EyeballScript : RyanBehaviour
{
    #region GAMEOBJECTS
    [Header("GAMEOBJECTS")]
    public GameObject goreChunkObject;
    public GameObject irisDecoysContainer;
    public GameObject irisSerpent;
    public GameObject triggerCurrent;
    public GameObject dreamZoneSensor;
    GameObject cthulhuJumpScareContainer;
    GameObject[] cthulhuJumpScareObjects;
    GameObject[] goreChunkObjects;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    EquippableItemScript _equip;
    InteractableItemScript _interact;
    FaceTowardPlayerScript _follow;
    #endregion

    #region STATES
    [Header("GAMEOSTATESBJECTS")]
    public bool isCthulhuEyeball;
    public bool bumpedOffTheWall;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    public AudioSource[] eyeballAudioSources;
    AudioClip jumpScareSound;
    AudioClip wailSound;
    AudioClip squelchSound;
    #endregion

    #region OTHER
    [Header("OTHER")]
    [Range(1, 50)] public int goreChunks;
    [Range(0, 25)] public float goreForce;
    int jumpScareOnScreenFramesCurrent;
    int jumpScareOnScreenFramesMax;
    Collider colliderComponent;
    [HideInInspector] public Rigidbody rb;
    #endregion

    public MeshRenderer[] meshes;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        _follow = RyanMethod.GetComponentFromGameObject<FaceTowardPlayerScript>(this.gameObject);
        _interact = RyanMethod.GetComponentFromGameObject<InteractableItemScript>(this.gameObject);
        _equip = RyanMethod.GetComponentFromGameObject<EquippableItemScript>(this.gameObject);
        goreChunkObject = Resources.Load<GameObject>("Prefabs/GoreChunk");
        jumpScareOnScreenFramesMax = 15;
        jumpScareSound = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterYellingNoSound2");
        wailSound = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterWailingSound");
        squelchSound = Resources.Load<AudioClip>("Sounds/SquelchSound");
        eyeballAudioSources = GetComponents<AudioSource>();
        irisDecoysContainer = RyanMethod.FindGameObjectWithString(transform, "IrisDecoys");
        irisSerpent = RyanMethod.FindGameObjectWithString(transform, "Iris_witcher");
        meshes = GetComponentsInChildren<MeshRenderer>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        cthulhuJumpScareContainer = playerHeadObject.transform.Find("CthulhuJumpScareContainer").gameObject;
        cthulhuJumpScareObjects = new GameObject[cthulhuJumpScareContainer.transform.childCount];
        for (int i = 0; i < cthulhuJumpScareContainer.transform.childCount; i++)
        {
            cthulhuJumpScareObjects[i] = cthulhuJumpScareContainer.transform.GetChild(i).gameObject;
        }
        rb = GetComponent<Rigidbody>();
        //dreamZoneSensor = RyanMethod.FindGameObjectWithString(dreamLevelObject.transform, "DreamZoneSensor");
        colliderComponent = GetComponent<Collider>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        HandleJumpScare();
        if (bumpedOffTheWall) BumpOffTheWallAfters();
    }

    void HandleJumpScare()
    {
        if (_gameState.IsJumpScareOnScreen())
        {
            jumpScareOnScreenFramesCurrent++;
            if (jumpScareOnScreenFramesCurrent > jumpScareOnScreenFramesMax)
            {
                ShowCthulhuJumpScare(false);
                Destroy(this.gameObject, 1f);
            }
        }
        else jumpScareOnScreenFramesCurrent = 0;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void PunishPlayer()
    {
        _interact.blockInteractionOverride = true;
        IncreaseMadness();
        AudioPunishment();
        VisualPunishment();
        Explode();
    }

    void IncreaseMadness()
    {
        float madnessTarget = Mathf.Clamp(_madness.playerMadnessCurrent + _madness.playerMadnessMax * 0.15f, 0, 100);
        _madness.playerMadnessCurrent = madnessTarget;
    }

    void AudioPunishment()
    {
        PlaySound(2, jumpScareSound, 1, 0.5f - Random.value / 10);
        //AudioSource playerHeadAudioSource = playerHeadObject.GetComponent<AudioSource>();
        //playerHeadAudioSource.pitch = 0.5f;
        //playerHeadAudioSource.PlayOneShot(jumpScareSound);
    }

    void VisualPunishment()
    {
        _screenEffects.BloomInstantaneous(_screenEffects.bloomThreshold, 10);
        _cameraShake.CameraShakeInstantaneous(15, 0.25f);
        ShowCthulhuJumpScare(true);
    }

    void ShowCthulhuJumpScare(bool showJumpScare)
    {
        foreach (GameObject cthulhuJumpScareObject in cthulhuJumpScareObjects)
        {
            _gameState.IsJumpScareOnScreen(showJumpScare);
            cthulhuJumpScareObject.SetActive(showJumpScare);
        }
    }

    public void Explode()
    {
        goreForce = Random.Range(5, 10);
        for (int i = 0; i < goreChunks; i++)
        {
            goreChunkObjects[i].GetComponent<GoreChunkScript>().DoGoreChunkThings();
            goreChunkObjects[i].GetComponent<Rigidbody>().AddForce(goreForce * Random.insideUnitSphere, ForceMode.Impulse);
        }
        foreach (MeshRenderer mesh in meshes) mesh.enabled = false;
        // AUDIO
        PlaySound(0, squelchSound, 1, 1 - Random.value / 2);
        if (!_gameState.isJumpScareOnScreen) if (Random.Range(1, 5) == 1) PlaySound(1, wailSound, 0.25f, 1.5F + Random.value);
        Destroy(this.gameObject, 1f);
    }

    public void CreateAndHideGoreChunks()
    {
        goreChunks = Random.Range(25, 50);
        goreChunkObjects = new GameObject[goreChunks];
        if (goreChunkObject == null)
        {
            goreChunkObject = Resources.Load<GameObject>("Prefabs/GoreChunk");
            _dev.DisplayDebugText($"goreChunkObject = {goreChunkObject.ToString()}");
        }
        for (int i = 0; i < goreChunks; i++)
        {
            goreChunkObjects[i] = Instantiate(goreChunkObject, this.transform);
            goreChunkObjects[i].transform.localPosition = Random.insideUnitSphere / transform.localScale.x / 5;
            goreChunkObjects[i].transform.localScale /= transform.localScale.x;
        }
    }

    public void PlaySound(int audioSourceInt, AudioClip soundClip, float volume, float pitch)
    {
        if (!(bool)eyeballAudioSources[audioSourceInt]) return;
        eyeballAudioSources[audioSourceInt].volume = volume;
        eyeballAudioSources[audioSourceInt].pitch = pitch;
        eyeballAudioSources[audioSourceInt].PlayOneShot(soundClip);
    }

    public void ChangeToRandomIris()
    {
        irisSerpent.SetActive(false);
        GameObject irisNew = irisDecoysContainer.transform.GetChild(Random.Range(0, irisDecoysContainer.transform.childCount)).gameObject;
        irisNew.SetActive(true);
        meshes = irisNew.GetComponents<MeshRenderer>();
    }

    public void FollowPlayer(bool followPlayer)
    {
        GetComponent<FaceTowardPlayerScript>().enabled = followPlayer;
    }

    void OnCollisionEnter(Collision collision) // THIS STOPS PLAYER FROM GETTING STUCK/SLOWED BY EYEBALLS ON THE GROUND
    {
        if (collision.gameObject == playerObject)
        {
            GetComponent<Rigidbody>().isKinematic = true;
            GetComponent<Collider>().isTrigger = true;
        }
    }

    public void BumpOffTheWall()
    {
        bumpedOffTheWall = true;
        rb.useGravity = true;
        rb.isKinematic = false;
        float forceHorizontal = (isCthulhuEyeball) ? RyanMethod.RandomSign() * 5 : RyanMethod.RandomSign() * Random.Range(1f, 2f);
        float forceVertical = Random.Range(-0.5f, 0.5f);
        Vector3 forceDirection = transform.forward + transform.right * RyanMethod.RandomSign() * Random.Range(1f, 2f) + transform.up * forceVertical;
        float force = (isCthulhuEyeball) ? 5 : Random.Range(3, 5);
        force *= 50;
        rb.AddForce(force * forceDirection, ForceMode.Impulse);
        // ADD COLLIDER
        colliderComponent.isTrigger = false;
    }

    void BumpOffTheWallAfters()
    {
        if (rb.isKinematic) rb.isKinematic = false;
        if (colliderComponent.isTrigger) colliderComponent.isTrigger = false;
    }
}