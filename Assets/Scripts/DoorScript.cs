using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    InteractableItemScript _interact;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject doorBody;
    GameObject invisibleWall;
    #endregion

    #region PARAMETERS
    [Header("PARAMETERS")]
    public bool requiresKey;
    public bool isPhysicsDoor;
    public bool timedCloseDoor;
    [Range(0, 60f)] public float closeTime;
    public bool proximityCloseDoor;
    [Range(0, 100f)] public float closeProximity;
    public bool disallowPassageWhilstClosing;
    public bool requireKeyToBeEquipped;
    #endregion

    #region ANGLES & SPEEDS
    [Header("ANGLES & SPEEDS")]
    [Range(0, 180f)] public float doorAngleOpen;
    [Range(0, 180f)] float doorAngleClosed;
    [Range(0, 1f)] public float doorSpeedOpen;
    [Range(0, 1f)] public float doorSpeedClose;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool isOpening;
    public bool isOpen;
    public bool isClosing;
    public bool isClosed;
    public bool isLocked;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource audioSource;
    AudioClip doorOpenSound;
    AudioClip doorCloseSound;
    AudioClip doorLockedSound;
    AudioClip doorUnlockSound;
    #endregion

    #region OTHER
    [Header("OTHER")]
    public float doorAngleCurrent;
    public float doorSimplifiedAngleCurrent;
    public Vector3 playerPositionWithRespectToDoor;
    float closeTimer;
    bool rightHingedDoor;
    #endregion

    GameObject key;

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
        _interact = GetComponent<InteractableItemScript>();
        // IF IT IS NOT A PHYSICS DOOR, DISABLE FORCE INTERACTIONS
        if (!isPhysicsDoor) GetComponent<Rigidbody>().isKinematic = true;
        doorBody = transform.Find("DoorBody").gameObject;
        audioSource = GetComponent<AudioSource>();
        doorOpenSound = Resources.Load<AudioClip>("Sounds/doorOpenSound");
        doorCloseSound = Resources.Load<AudioClip>("Sounds/doorCloseSound");
        doorLockedSound = Resources.Load<AudioClip>("Sounds/buttonPressSound");
        doorUnlockSound = Resources.Load<AudioClip>("Sounds/rustleSound");
        invisibleWall = RyanMethod.FindGameObjectWithString(transform.parent, "InvisibleWall");
        invisibleWall.SetActive(false);
        CalculateIfRightOrLeftHinged();
        if (requiresKey) isLocked = true;
        key = Resources.Load<GameObject>("Prefabs/Key");
    }

    void CalculateIfRightOrLeftHinged()
    {
        rightHingedDoor = (Mathf.Sign(doorBody.transform.localPosition.x) == 1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CheckDoorPosition();
        ColliderEnableDisable();
        // IF DOOR IS CURRENTLY SWINING OR IS PHYSICS DOOR, DISABLE INTERACTION
        _interact.blockInteractionOverride = (isOpening || isClosing || isPhysicsDoor);
        // IF DOOR IS INTERACTED WITH AND IS NOT LOCKED, OPEN/CLOSE THE DOOR
        if (_interact.isInteracted)
        {
            if(!isLocked) DoorOpenCloseToggle();
            if (isLocked)
            {
                if (requiresKey) TryUnlockDoor();
                else
                {
                    ShowThatDoorIsLocked();
                }
            }
        }
        // TIMED CLOSE
        if (timedCloseDoor) TimedCloseDoorTimer();
        // PROXIMITY CLOSE
        if (proximityCloseDoor) ProximityCloseDoorTimer();
        Sounds();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void CheckDoorPosition()
    {
        // CHECK DOOR POSITION
        doorAngleCurrent = transform.localRotation.eulerAngles.y;
        doorSimplifiedAngleCurrent = Mathf.Round(180 - Mathf.Abs(Mathf.DeltaAngle(180, doorAngleCurrent)));
        if (isPhysicsDoor)
        {
            // DISALLOW "ISOPENING" STATUS IF DOOR IS ALREADY OPENED ON THIS FRAME
            if (isOpen || isClosing) isOpening = false;
            // UPDATE STATE TO "IS OPENING" IF DOOR IS OPENED ENOUGH
            if (doorSimplifiedAngleCurrent > 5 && !isOpen && !isClosing) isOpening = true;
            // UPDATE "IS OPEN" STATE
            if (isClosing || isClosed) isOpen = false;
            if (isOpening) isOpen = true;
            // "IS CLOSED" STATE
            isClosed = (doorSimplifiedAngleCurrent == doorAngleClosed);
        }
        else
        {
            isOpen = (doorSimplifiedAngleCurrent == doorAngleOpen);
            isClosed = (doorSimplifiedAngleCurrent == doorAngleClosed);
        }
    }

    void Sounds()
    {
        if (isOpening && !audioSource.isPlaying) audioSource.PlayOneShot(doorOpenSound);
        if (isClosing && !audioSource.isPlaying) audioSource.PlayOneShot(doorCloseSound);
    }

    void DoorOpenCloseToggle()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: DoorOpenCloseToggle()");
        // ONLY PROCEED IF THE DOOR IS NOT CURRENTLY SWINGING
        if (!isOpening && !isClosing)
        {
            // TOGGLE DOOR STATUS
            if (isClosed) StartCoroutine(DoorOpenCloseCoroutine(doorAngleOpen, 2f));
            if (isOpen) StartCoroutine(DoorOpenCloseCoroutine(doorAngleClosed, 2f));
        }
    }

    IEnumerator DoorOpenCloseCoroutine(float targetAngle, float lerpSpeed)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: DoorOpenCloseCoroutine({targetAngle}, {lerpSpeed})");
        // UPDATE STATE
        if (targetAngle == doorAngleOpen) isOpening = true;
        else isClosing = true;
        // ENSURE DOOR OPENS AWAY FROM PLAYER
        float doorSwingDirection = Mathf.Sign(Vector3.Dot(transform.forward, PlayerPositionWithRespectToDoor()));
        if (isOpening) targetAngle *= doorSwingDirection;
        if (rightHingedDoor) targetAngle *= -1;
        // IF CLOSING, ACTIVATE INVISIBLE WALL
        if (disallowPassageWhilstClosing && targetAngle == doorAngleClosed) invisibleWall.SetActive(true);
        // MOVE TOWARDS TARGET ANGLE
        while (Mathf.Abs(Mathf.DeltaAngle(doorSimplifiedAngleCurrent, Mathf.Abs(targetAngle))) > 1)
        {
            // CHANGE ANGLE
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.Euler(0, targetAngle, 0), lerpSpeed);
            yield return new WaitForEndOfFrame();
        }
        // MOVE TO TARGET ANGLE
        transform.localRotation = Quaternion.Euler(0, targetAngle, 0);
        // DEACTIVATE INVISIBLE WALL
        invisibleWall.SetActive(false);
        // UPDATE STATE
        isOpening = false;
        isClosing = false;
    }

    void ColliderEnableDisable()
    {
        GetComponent<Collider>().enabled = !(isOpening || isClosing);
    }

    Vector3 PlayerPositionWithRespectToDoor()
    {
        playerPositionWithRespectToDoor = (transform.position - playerObject.transform.position);
        return playerPositionWithRespectToDoor;
    }

    void TimedCloseDoorTimer()
    {
        // IF DOOR IS OPEN, COUNT DOWN TIMER
        if (isOpen)
        {
            closeTimer -= Time.deltaTime;
            // IF DOOR IS OPEN TOO LONG, CLOSE IT
            if (closeTimer < 0) DoorOpenCloseToggle();
        }
        else closeTimer = closeTime;
    }

    void ProximityCloseDoorTimer()
    {
        // IF PLAYER GETS FAR ENOUGH AWAY FROM THE DOOR, CLOSE IT
        if (isOpen && PlayerPositionWithRespectToDoor().magnitude > closeProximity) DoorOpenCloseToggle();
    }

    void TryUnlockDoor()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: TryUnlockDoor()");
        if (requireKeyToBeEquipped)
        {
            // SEE IF THE RIGHT HAND'S ITEM WILL UNLOCK THE DOOR
            bool rightHandUnlock = UnlockWithEquippedKey(_playerHandRight);
            // IF THE RIGHT HAND DID NOT HAVE AN ITEM WHICH UNLOCKS THE DOOR, SEE IF THE LEFT HAND'S ITEM WILL UNLOCK THE DOOR
            bool leftHandUnlock = (rightHandUnlock) ? false: UnlockWithEquippedKey(_playerHandLeft);
            // IF NEITHER HAND HAD AN ITEM WHICH UNLOCKS THE DOOR, DON'T UNLOCK THE DOOR
            if (!rightHandUnlock && !leftHandUnlock) ShowThatDoorIsLocked();
        }
        else
        {
            if (_inventory.inventoryDictionary.ContainsKey(key))
            {
                if (_inventory.inventoryDictionary[_inventory.key] > 0)
                {
                    // REMOVE A KEY FROM PLAYER INVENTORY
                    _inventory.AddItemToInventory(_inventory.key, -1);
                    // UNLOCK DOOR
                    UnlockDoor();
                    return;
                }
                else ShowThatDoorIsLocked();
            }
            else ShowThatDoorIsLocked();
        }
    }

    bool UnlockWithEquippedKey(PlayerHandScript _hand)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: UnlockWithEquippedKey({_hand})");
        if (_hand.equippedItemCurrent == null) return false;
        if (_hand.equippedItemCurrent.name == "Key")
        {
            // UNEQUIP THE KEY
            //_hand.UseExpendableItem(_hand.equippedItemCurrent);
            _inventory.AddItemToInventory(_inventory.key, -1);
            UnlockDoor();
            return true;
        }
        else return false;
    }

    void ShowThatDoorIsLocked()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: ShowThatDoorIsLocked()");
        audioSource.PlayOneShot(doorLockedSound);
        //_textPrompt.DisplayPrompt("Locked", 1.5f, 0.1f, 0.025f);
    }

    void UnlockDoor()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DoorScript: UnlockDoor()");
        // DISPLAY TEXT PROMPT
        _textPrompt.DisplayPrompt("You unlocked the door.", 1.5f, 0.1f, 0.025f);
        // AUDIO
        audioSource.PlayOneShot(doorUnlockSound);
        // UNLOCK DOOR
        isLocked = false;
        //DoorOpenCloseToggle(); //uncomment this if you want the door to open when it gets unlocked
    }
}