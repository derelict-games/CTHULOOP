using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHandScript : RyanBehaviour
{
    enum Hand { Left, Right }
    Hand hand;

    public GameObject equippedItemCurrent;
    //public List<GameObject> equippedItemsPossible;

    #region STATES
    [Header("STATES")]
    public bool isRaised;
    public bool isLowered;
    public bool handRaiseTrigger;
    public bool handLowerTrigger;
    public bool isRaisingOrLoweringHand;
    public bool handInputHeldInputStale;
    public bool hasItemEquipped;
    public bool hasEyeballEquipped;
    #endregion

    #region PARAMETERS
    [Header("PARAMETERS")]
    [Range(0, 1)] public float lagLerpSpeed;
    [Range(0, 1)] public float handMoveSpeed;
    [Range(0, 60)] public float handLowerHoldFramesThreshold;
    float handLowerHoldFramesCurrent;
    bool handInputHeldSufficientlyLong;
    float handLoweredHeight;
    float handRaisedHeight;
    #endregion

    #region OTHER
    [Header("OTHER")]
    public bool startWithHandLowered;
    float targetHeight;
    GameObject lagLeadingObject;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource itemPickupAudioSource;
    [HideInInspector] AudioClip itemPickupSoundDefault;
    #endregion

    #region INPUT
    [Header("INPUT")]
    bool handInputPressed;
    bool handInputHeld;
    bool handInputReleased;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region START
    void Start()
    {
        FindStuff();
        SetDefaults();
        CheckHandPosition();
        CheckIfItemHeld();
        if (startWithHandLowered) StartCoroutine(RaiseAndLowerHandToggle());
    }

    void FindStuff()
    {
        lagLeadingObject = GameObject.Find("LagObject");
        if (this.gameObject.name == "PlayerHandLeft") hand = Hand.Left;
        if (this.gameObject.name == "PlayerHandRight") hand = Hand.Right;
        itemPickupAudioSource = GetComponent<AudioSource>();
        itemPickupSoundDefault = Resources.Load("Sounds/rustleSound") as AudioClip;
    }

    void SetDefaults()
    {
        transform.parent = playerHeadObject.transform;
        handRaisedHeight = transform.localPosition.y;
        handLoweredHeight = handRaisedHeight - 2;
        if (lagLerpSpeed == 0) lagLerpSpeed = 0.125f;
        targetHeight = handRaisedHeight;
        if (handLowerHoldFramesThreshold == 0) handLowerHoldFramesThreshold = 30;
    }

    public void CheckIfItemHeld()
    {
        if (transform.childCount > 0)
        {
            hasItemEquipped = true;
            equippedItemCurrent = transform.GetChild(0).gameObject;
            //if (equippedItemsPossible.Count == 0) equippedItemsPossible.Add(equippedItemCurrent);
        }
    }
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CheckForInput();
        RotationLagDoubleLerpMethod();
        //if (hasItemEquipped && !_dialogueDisplay.isShowingDialogue && !isRaisingOrLoweringHand)
        //{
        //if (handInputReleased && !handInputHeldInputStale && equippedItemsPossible.Count > 1 && isRaised)
        //{
        //StopAllCoroutines();
        // CYCLE THROUGH HAND ITEMS
        //CycleThroughHandItems();
        //}
        //if (handInputHeldSufficientlyLong)
        //{
        //StopAllCoroutines();
        // UPDATE STALENESS OF INPUT
        //handInputHeldInputStale = true;
        // RAISE OR LOWER HAND
        //StartCoroutine(RaiseAndLowerHandToggle());
        //}
        //}
        //if (handInputHeldInputStale && (handInputReleased || !handInputHeld))
        //{
        ////UPDATE STALENESS OF INPUT
        //handInputHeldInputStale = false;
        //}
    }

    void CheckForInput()
    {
        handInputPressed = (hand is Hand.Right) ? (_input.ShoulderButtonRightInputPressed() || Input.GetKeyDown(KeyCode.Alpha2)) : (_input.ShoulderButtonLeftInputPressed() || Input.GetKeyDown(KeyCode.Alpha1));
        handInputHeld = (hand is Hand.Right) ? (_input.ShoulderButtonRightInputHeld() || Input.GetKey(KeyCode.Alpha2)) : (_input.ShoulderButtonLeftInputHeld() || Input.GetKey(KeyCode.Alpha1));
        //if (handInputHeldInputStale) handInputHeld = false;// this was causing problems. why was it there in the first place?
        handInputReleased = (hand is Hand.Right) ? (_input.ShoulderButtonRightInputReleased() || Input.GetKeyUp(KeyCode.Alpha2)) : (_input.ShoulderButtonLeftInputReleased() || Input.GetKeyUp(KeyCode.Alpha1));
        handLowerHoldFramesCurrent = (handInputHeld) ? handLowerHoldFramesCurrent + 1 : 0;
        handInputHeldSufficientlyLong = (handLowerHoldFramesCurrent >= handLowerHoldFramesThreshold && !handInputHeldInputStale);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region EQUIP/UNEQUIP

    public void EquipItem(GameObject itemToEquip, int totalFramesForMovement, AudioClip equipClip)
    {
        EquipItemMiddleMan(itemToEquip, totalFramesForMovement, equipClip);
    }

    public void EquipItem(GameObject itemToEquip, int totalFramesForMovement)
    {
        EquipItemMiddleMan(itemToEquip, totalFramesForMovement, itemPickupSoundDefault);
    }

    void EquipItemMiddleMan(GameObject itemToEquip, int totalFramesForMovement, AudioClip equipClip)
    {
        // DISALLOW PLAYER FROM PICKING UP ADDITIONAL EYEBALLS IF THEY ALREADY HAVE THE CORRECT ONE
        if (_playerState.hasEyeballOfCthulhu) return;
        if (itemToEquip.activeSelf == false) itemToEquip.SetActive(true);
        // MAKE NEW ITEM OVERWRITE OLD ITEM IN HAND
        if (hasItemEquipped) UnequipItem(equippedItemCurrent);
        // CHECK IF PICKING UP OFF THE GROUND OR IF ITEM IS CURRENTLY IN INVENTORY
        bool alreadyInHand = (itemToEquip.transform.parent == transform);
        // ADD NEW ITEM TO LIST OF ITEMS THE PLAYER CAN CYCLE THROUGH IN THAT HAND
        //if (!alreadyInHand) equippedItemsPossible.Insert(0, itemToEquip);
        // PLAY A PICKUP SOUND
        if (equipClip != null) PlayItemPickupSound(equipClip);
        StartCoroutine(EquipItemCoroutine(itemToEquip, 30));
    }

    IEnumerator EquipItemCoroutine(GameObject itemToEquip, int totalFramesForMovement)
    {
        // GET ITEM'S SCRIPTS
        EquippableItemScript _equip = itemToEquip.GetComponent<EquippableItemScript>();
        itemToEquip.transform.parent = transform;
        // FIND TOTAL MOVEMENT VALUES
        float distanceToTravel = (_equip.equipItemLocalPosition - itemToEquip.transform.localPosition).magnitude;
        float distancePerFrame = distanceToTravel / totalFramesForMovement;
        // FIND TOTAL ROTATION VALUES
        float anglesToTurn = Quaternion.Angle(_equip.equipItemLocalRotationQuaternion, itemToEquip.transform.localRotation);
        float anglesPerFrame = anglesToTurn / totalFramesForMovement;
        // FIND TOTAL SCALE VALUES
        float scaleToScale = (_equip.equipItemLocalScale - itemToEquip.transform.localScale).magnitude;
        float scalePerFrame = scaleToScale / totalFramesForMovement;
        // MOVE TRANSFORM TOWARD TARGET
        int frameCount = 0;
        while (frameCount < totalFramesForMovement)
        {
            yield return new WaitForEndOfFrame();
            // POSITION CHANGE
            itemToEquip.transform.localPosition = Vector3.MoveTowards(itemToEquip.transform.localPosition, _equip.equipItemLocalPosition, distancePerFrame);
            // ROTATION CHANGE
            itemToEquip.transform.localRotation = Quaternion.RotateTowards(itemToEquip.transform.localRotation, _equip.equipItemLocalRotationQuaternion, anglesPerFrame);
            // SCALE CHANGE
            itemToEquip.transform.localScale = Vector3.MoveTowards(itemToEquip.transform.localScale, _equip.equipItemLocalScale, distancePerFrame);
            frameCount++;
        }
        // MOVE TRANSFORM TO TARGET
        itemToEquip.transform.localPosition = _equip.equipItemLocalPosition;
        itemToEquip.transform.localRotation = _equip.equipItemLocalRotationQuaternion;
        itemToEquip.transform.localScale = _equip.equipItemLocalScale;
        // UPDATE STATE
        hasItemEquipped = true;
        equippedItemCurrent = itemToEquip;
        _equip.isEquipped = true;
        if (_equip._eyeball != null) if (_equip._eyeball.isCthulhuEyeball) _playerState.HasEyeballOfCthulhu(true);
    }

    public void UnequipItem(GameObject itemToUnequip)
    {
        equippedItemCurrent = null;
        hasItemEquipped = false;
        // DISABLE ITEM'S RIGID BODY, IF ONE IS PRESENT
        Rigidbody rigidBody = RyanMethod.GetComponentFromGameObject<Rigidbody>(itemToUnequip);
        if (rigidBody != null)
        {
            rigidBody.useGravity = true;
            rigidBody.isKinematic = false;
        }
        StartCoroutine(UnequipItemCoroutine(itemToUnequip, 30));
    }

    IEnumerator UnequipItemCoroutine(GameObject itemToUnequip, int framesDuration)
    {
        // FIND TARGET POSITION
        Vector3 targetLocalPosition = itemToUnequip.transform.position - playerHeadObject.transform.forward * 1;
        // MORE INITIALIZATION
        float distanceToTravel = (itemToUnequip.transform.position - targetLocalPosition).magnitude;
        float distancePerFrame = distanceToTravel / framesDuration;
        int t = 0;
        // MOVE TOWARD TARGET POSITION
        while (t < framesDuration)
        {
            yield return new WaitForEndOfFrame();
            itemToUnequip.transform.position = Vector3.MoveTowards(itemToUnequip.transform.position, targetLocalPosition, distancePerFrame);
            t++;
        }
        // MOVE TO TARGET POSITION
        itemToUnequip.transform.position = itemToUnequip.transform.position;
        // MAKE ITEM DISAPPEAR
        itemToUnequip.SetActive(false);
        hasEyeballEquipped = false;
    }

    //void CycleThroughHandItems()
    //{
    //    // MOVE CURRENTLY EQUIPPED ITEM TO THE END OF THE LIST
    //    equippedItemsPossible.Insert(equippedItemsPossible.Count, equippedItemCurrent);
    //    equippedItemsPossible.RemoveAt(0);
    //    // EQUIP THE NEW FIRST ITEM ON THE LIST
    //    EquipItem(equippedItemsPossible[0], 30, itemPickupSoundDefault);
    //}

    public void PlayItemPickupSound()
    {
        itemPickupAudioSource.PlayOneShot(itemPickupSoundDefault);
    }

    public void PlayItemPickupSound(AudioClip audioClip)
    {
        itemPickupAudioSource.PlayOneShot(audioClip);
    }
    #endregion

    //public void UseExpendableItem(GameObject itemToExpend)
    //{
    //    equippedItemsPossible.RemoveAt(equippedItemsPossible.IndexOf(itemToExpend));
    //    // IF THE ITEM WE WANT TO REMOVE IS THE CURRENTLY EQUIPPED ITEM...
    //    if (itemToExpend == equippedItemCurrent)
    //    {
    //        hasItemEquipped = false;
    //        EquipItem(equippedItemsPossible[0], 30, null);
    //    }
    //    Destroy(itemToExpend);
    //}

    public void GiveEyeball()
    {
        //equippedItemsPossible.RemoveAt(equippedItemsPossible.IndexOf(equippedItemCurrent));
        //equippedItemsPossible.RemoveAt(0);
        equippedItemCurrent.transform.parent = null;
        equippedItemCurrent = null;
        hasItemEquipped = false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    #region HAND POSITION
    void RotationLagDoubleLerpMethod()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, lagLeadingObject.transform.rotation, lagLerpSpeed);
    }

    void CheckHandPosition()
    {
        isRaised = (transform.localPosition.y == handRaisedHeight);
        isLowered = (transform.localPosition.y == handLoweredHeight);
    }

    IEnumerator RaiseAndLowerHandToggle()
    {
        yield return null;
        //GameObject objectInHand = this.gameObject.transform.GetChild(0).gameObject;
        //if (isLowered) objectInHand.SetActive(true);
        //if (!isLowered)
        //{
        //    if (objectInHand.TryGetComponent<Collider>(out Collider objectCollider1)) objectCollider1.enabled = false;
        //    if (objectInHand.transform.GetChild(0).TryGetComponent<Collider>(out Collider objectCollider2)) objectCollider2.enabled = false;
        //}
        //// UPDATE STATE
        //isRaisingOrLoweringHand = true;
        //// TOGGLE THE TARGET HEIGHT
        //targetHeight = (targetHeight == handLoweredHeight) ? handRaisedHeight : handLoweredHeight;
        //Vector3 targetHandPosition = new Vector3(transform.localPosition.x, targetHeight, transform.localPosition.z);
        //// PLAY AUDIO
        //PlayItemPickupSound();
        //// MOVE VALUES TOWARD TARGET VALUES
        //while (Mathf.Abs(transform.localPosition.y - targetHandPosition.y) > handMoveSpeed)
        //{
        //    yield return new WaitForEndOfFrame();
        //    transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetHandPosition, handMoveSpeed);
        //}
        //// MOVE VALUES TO TARGET VALUES
        //transform.localPosition = targetHandPosition;
        //// UPDATE STATE
        //isRaisingOrLoweringHand = false;
        //CheckHandPosition();
        //if (isLowered) objectInHand.SetActive(false);
        //if (!isLowered)
        //{
        //    if (objectInHand.TryGetComponent<Collider>(out Collider objectCollider1)) objectCollider1.enabled = true;
        //    if (objectInHand.transform.GetChild(0).TryGetComponent<Collider>(out Collider objectCollider2)) objectCollider2.enabled = true;
        //}
    }
    #endregion
}