using UnityEngine;
using static SpawnScript;

public class EquippableItemScript : RyanBehaviour
{
    public enum EquipType { Hand, HUD, Inventory, Physics }
    public EquipType equipType;

    #region EQUIP HAND
    [Header("EQUIP HAND")] 
    public GameObject preferredHandObject;
    [HideInInspector] public PlayerHandScript _equipHand;
    public enum PreferredHand { Left, Right }
    public PreferredHand preferredHand;
    #endregion

    #region EQUIP TRANSFORM
    [Header("EQUIP TRANSFORM")]
    public Vector3 equipItemLocalPosition = new Vector3(0, 0, 0.5f);
    public Vector3 equipItemLocalRotation = new Vector3(0, 0, 45);
    public Vector3 equipItemLocalScale = Vector3.one;
    [HideInInspector] public Quaternion equipItemLocalRotationQuaternion;
    public bool getRotationAtStart;
    #endregion

    #region EQUIP STATES
    [Header("EQUIP STATES")]
    public bool isEquippable;
    public bool isEquipped;
    public bool equipAtStart;
    public bool isTelekinesised;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    [HideInInspector] public InteractableItemScript _interact;
    #endregion

    public Sprite itemThumbnail;
    GameObject indicatorObject;
    ItemIndicatorScript _indicator;
    public Collider[] equippableItemColliders;
    Rigidbody equippableItemRigidbody;
    FaceTowardPlayerScript _follow;

    public EyeballScript _eyeball;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        FindStuff();
    }

    void FindStuff()
    {
        _interact = GetComponent<InteractableItemScript>();
        indicatorObject = RyanMethod.FindGameObjectWithString(transform, "IndicatorContainer");
        _indicator = RyanMethod.GetComponentFromGameObject<ItemIndicatorScript>(indicatorObject);
        equippableItemColliders = GetComponentsInChildren<Collider>();
        equippableItemRigidbody = GetComponent<Rigidbody>();
        // GET THE PREFAB VERSION OF THIS GAMEOBJECT, IF IT EXISTS
        inventoryGameObject = Resources.Load($"Prefabs/" + this.gameObject.name.ToString()) as GameObject;
        _follow = GetComponent<FaceTowardPlayerScript>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        SetDefaults();
        DoInitialization();
    }

    void SetDefaults()
    {
        // TELL OBJECT WHERE TO GO ONCE EQUIPPED
        if (equipItemLocalPosition == Vector3.zero) equipItemLocalPosition = new Vector3(0, 0, 0.5f);
        if (equipItemLocalRotation == Vector3.zero) equipItemLocalRotation = new Vector3(0, 0, 45);
        equipItemLocalRotationQuaternion = Quaternion.Euler(equipItemLocalRotation);
        if (equipItemLocalScale == Vector3.zero) equipItemLocalScale = Vector3.one;
    }

    void DoInitialization()
    {
        if (inventoryGameObject == null) inventoryGameObject = this.gameObject;
        // FIND PREFERRED HAND OBJECT
        if (preferredHand == PreferredHand.Left) preferredHandObject = playerHandLeftObject;
        if (preferredHand == PreferredHand.Right) preferredHandObject = playerHandRightObject; 
        _equipHand = preferredHandObject.GetComponent<PlayerHandScript>();
        if (equipAtStart)
        {
            _equipHand.EquipItem(this.gameObject, 30, null);
            // DISABLE INTERACT SCRIPT
            _interact.enabled = false;
            indicatorObject.SetActive(false);
        }
        _eyeball = RyanMethod.GetComponentFromGameObject<EyeballScript>(this.gameObject);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_eyeball != null && !_dev.build) if (_eyeball.isCthulhuEyeball && !_interact.blockInteractionOverride && (Input.GetKeyDown(KeyCode.Q) || _input.FaceButtonEastInputPressed())) _interact.isInteracted = true;//////////////////////////////////////////////////////////////////////////////////////////
        if (_interact.isInteracted)
        {
            // HANDLE DIFFERENTLY IF ITEM IS AN EYEBALL
            if (_eyeball != null)
            {
                if (_eyeball.isCthulhuEyeball) EyeballEquip();
                else _eyeball.PunishPlayer();
            }
            else Equip();
        }
        if (_eyeball != null) if(_eyeball.isCthulhuEyeball) _interact.isInteracted = false;//////////////////////////////////////////////////////////////////////////////////////////
    }

    public void Equip()
    {
        // EQUIP NORMALLY
        if (equipType == EquipType.Hand) EquipToHand();
        if (equipType == EquipType.HUD) EquipToHUD();
        if (equipType == EquipType.Inventory) EquipToInventory();
        if (equipType == EquipType.Physics) PickupPhysicsObject();
        // DISABLE INTERACT SCRIPT
        //_interact.enabled = false;
        if (indicatorObject != null) indicatorObject.SetActive(false);
    }

    public void EquipToHand()
    {
        ColliderEnabled(false);
        RigidbodyEnabled(false);
        InteractionEnabled(false);
        _equipHand.EquipItem(this.gameObject, 30);
    }

    public void EquipToHandInstantaneous(bool playSound)
    {
        ColliderEnabled(false);
        RigidbodyEnabled(false);
        InteractionEnabled(false);
        if (playSound) _equipHand.EquipItem(this.gameObject, 1);
        else _equipHand.EquipItem(this.gameObject, 1, null);
    }

    void EquipToHUD()
    {
        EquipToInventory();
        _inventory.AddInventoryItemToHUD(inventoryGameObject, itemThumbnail);
    }

    void EquipToInventory()
    {
        _playerHandRight.PlayItemPickupSound();
        _inventory.AddItemToInventory(inventoryGameObject, 1);
        this.gameObject.SetActive(false);
        //Destroy(this.gameObject);
    }

    void PickupPhysicsObject()
    {
        if (!_telekinesis.inputStale)
        {
            _playerHandRight.PlayItemPickupSound();
            ColliderEnabled(false);
            RigidbodyEnabled(false);
            StartCoroutine(_telekinesis.PickUpItem(this.gameObject));
        }
    }

    public void DropPhysicsObject()
    {
        _playerHandRight.PlayItemPickupSound();
        ColliderEnabled(true);
        RigidbodyEnabled(true);
        transform.parent = null;
        // GIVE OBJECT ITS MOMENTUM
        equippableItemRigidbody.velocity = playerRigidBody.velocity;
        isTelekinesised = false;
    }

    public void ColliderEnabled(bool enabled)
    {
        // DISABLE ITEM'S COLLIDER, IF ONE IS PRESENT
        foreach (Collider collider in equippableItemColliders)
        {
            if (collider != null)
            {
                collider.enabled = enabled;
            }
        }
    }

    public void RigidbodyEnabled(bool enabled)
    {
        // DISABLE ITEM'S RIGID BODY, IF ONE IS PRESENT
        if (equippableItemRigidbody != null)
        {
            equippableItemRigidbody.constraints = RigidbodyConstraints.FreezePositionX & RigidbodyConstraints.FreezePositionY & RigidbodyConstraints.FreezePositionZ;
            equippableItemRigidbody.useGravity = enabled;
            equippableItemRigidbody.isKinematic = !enabled;
            // DISABLE OBJECT'S ROTATION
            equippableItemRigidbody.freezeRotation = !enabled;
            //FaceTowardPlayerScript _faceTowardPlayer = RyanMethod.GetComponentFromGameObject<FaceTowardPlayerScript>(itemToEquip);
            //if (_faceTowardPlayer != null) _faceTowardPlayer.enabled = false;
        }
    }

    public void InteractionEnabled(bool enabled)
    {
        _interact.blockInteractionOverride = !enabled;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void EyeballEquip()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"EquippableItemScript: EyeballEquip()");
        GetComponent<AudioSource>().volume = 0.25f;
        GetComponent<FaceTowardPlayerScript>().enabled = true;
        GetComponent<EyeballFloatScript>().enabled = false;
        _eyeball.bumpedOffTheWall = false;
        _eyeball.rb.isKinematic = true;
        if (_spawn.checkpointCurrent is Checkpoint.Dream1Start) _gameController.DreamEnd(Checkpoint.Dream1End);
        if (_spawn.checkpointCurrent is Checkpoint.Dream2Start) _gameController.DreamEnd(Checkpoint.Dream2End);
        if (_spawn.checkpointCurrent is Checkpoint.Dream3Start) _gameController.DreamEnd(Checkpoint.Dream3End);
        if (_spawn.checkpointCurrent is Checkpoint.Dream4Start) _gameController.DreamEnd(Checkpoint.Dream4End);
        if (_spawn.checkpointCurrent is Checkpoint.Dream5Start)
        {
            if (!_dream.eyesBumpedOffTheWalls)
            {
                _dream.BumpEyesOffTheWalls();
                return;
            }
            else _gameController.DreamEnd(Checkpoint.Dream5End);
        }
        if (_spawn.checkpointCurrent is Checkpoint.Dream6Start) _gameController.DreamEnd(Checkpoint.Dream6End);
        _spawn.SpawnCultist();
        Equip();
    }
}