using System.Collections;
using TMPro;
using UnityEngine;

public class MemoScript : RyanBehaviour
{
    #region INITIAL TRANSFORM
    [Header("INITIAL TRANSFORM")]
    Transform itemParentInitial;
    Vector3 itemPositionInitial;
    Quaternion itemRotationInitial;
    Vector3 itemScaleInitial;
    Transform itemTransformPickedUp;
    #endregion

    #region VIEW TRANSFORM
    [Header("VIEW TRANSFORM")]
    public Vector3 itemPickedUpLocalPosition;
    public Quaternion itemPickedUpLocalRotation;
    public Vector3 itemPickedUpLocalScale;
    #endregion

    #region PICKUP STATES
    [Header("PICKUP STATES")]
    public bool isBeingPickedUp;
    public bool isPickedUp;
    public bool isBeingSetDown;
    public bool isSetDown;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    InteractableItemScript _interact;
    #endregion

    #region AUDIO
    [Header("AUDIO")]
    AudioSource memoAudioSource;
    public AudioClip[] pageAudioClipArray;
    #endregion

    public bool staysInPlayerInventory;
    TextMeshProUGUI memoTextComponent;
    string memoTextString;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        SetDefaults();
        _interact = GetComponent<InteractableItemScript>();
        GetAudioClips("Sounds/PageTurnSounds/");
        memoAudioSource = playerHeadObject.GetComponent<AudioSource>();
        isSetDown = true;
        memoTextComponent = transform.Find("LoreMemoCanvas").Find("LoreMemoPanel").Find("LoreMemoText").GetComponent<TextMeshProUGUI>();
        memoTextString = memoTextComponent.text;
        MakeMemoTextNonsense();
    }

    void MakeMemoTextNonsense()
    {
        memoTextComponent.text =
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________\n" +
            "__________________";
    }

    AudioClip[] GetAudioClips(string folderName)
    {
        //pageAudioClipArray = new AudioClip[RyanMethod.CountFiles(folderName)];
        pageAudioClipArray = Resources.LoadAll<AudioClip>(folderName);
        return pageAudioClipArray;
    }

    void SetDefaults()
    {
        // FIND WHERE OBJECT IS BEFORE PICKED UP
        itemPositionInitial = transform.localPosition;
        itemRotationInitial = transform.localRotation;
        itemScaleInitial = transform.localScale;
        itemParentInitial = transform.parent;
        // TELL OBJECT WHERE TO GO ONCE PICKED UP
        itemTransformPickedUp = playerHeadObject.transform.Find("MemoReadingTransform");
        if (itemPickedUpLocalPosition == Vector3.zero) itemPickedUpLocalPosition = new Vector3(0, 0, 0.75f);
        if (itemPickedUpLocalRotation == new Quaternion(0, 0, 0, 0)) itemPickedUpLocalRotation = new Quaternion(0, 0, 0, 1);
        if (itemPickedUpLocalScale == Vector3.zero) itemPickedUpLocalScale = Vector3.one;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_interact.isInteracted) StartCoroutine(PickUpOrPutDownItem(true, 30));
        if (isPickedUp && (_input.MouseClickRightInputPressed() || _input.FaceButtonEastInputPressed()))
        {
            if (staysInPlayerInventory)
            {
                _playerState.IsReadingMemo(false);
                Destroy(this.gameObject);
            }
            else StartCoroutine(PickUpOrPutDownItem(false, 30));
        }
        MemoText();
    }

    void MemoText()
    {
        if (isPickedUp) memoTextString = memoTextComponent.text;
        else MakeMemoTextNonsense();
    }

    public IEnumerator PickUpOrPutDownItem(bool memoBeingPickedUp, int totalFramesForMovement)
    {
        // UPDATE STATE
        isBeingPickedUp = memoBeingPickedUp;
        isBeingSetDown = !memoBeingPickedUp;
        if (memoBeingPickedUp) _playerState.IsReadingMemo(true);
        // DISABLE INTERACTION
        _interact.blockInteractionOverride = true;
        GetComponent<Collider>().enabled = false;
        // FIND TARGETS
        Vector3 targetPosition = (memoBeingPickedUp) ? itemPickedUpLocalPosition : itemPositionInitial;
        Quaternion targetRotation = (memoBeingPickedUp) ? itemPickedUpLocalRotation : itemRotationInitial;
        Vector3 targetScale = (memoBeingPickedUp) ? itemPickedUpLocalScale : itemScaleInitial;
        // UPDATE PARENT
        transform.parent = (memoBeingPickedUp) ? playerHeadObject.transform : itemParentInitial;
        // FIND TOTAL MOVEMENT VALUES
        float distanceToTravel = (targetPosition - transform.localPosition).magnitude;
        float distancePerFrame = distanceToTravel / totalFramesForMovement;
        // FIND TOTAL ROTATION VALUES
        float anglesToTurn = Quaternion.Angle(targetRotation, transform.localRotation);
        float anglesPerFrame = anglesToTurn / totalFramesForMovement;
        // FIND TOTAL SCALE VALUES
        float scaleToScale = (targetScale - transform.localScale).magnitude;
        float scalePerFrame = scaleToScale / totalFramesForMovement;
        // PLAY AUDIO
        if (memoBeingPickedUp) memoAudioSource.PlayOneShot(pageAudioClipArray[0]);
        else memoAudioSource.PlayOneShot(pageAudioClipArray[Random.Range(1, pageAudioClipArray.Length)]);
        // MOVE TRANSFORM TOWARD TARGET
        int frameCount = 0;
        while (frameCount < totalFramesForMovement)
        {
            yield return new WaitForEndOfFrame();
            // POSITION CHANGE
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPosition, distancePerFrame);
            // ROTATION CHANGE
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, anglesPerFrame);
            // SCALE CHANGE
            transform.localScale = Vector3.MoveTowards(transform.localScale, targetScale, distancePerFrame);
            frameCount++;
        }
        // MOVE TRANSFORM TO TARGET
        transform.localPosition = targetPosition;
        transform.localRotation = targetRotation;
        transform.localScale = targetScale;
        // RE-ENABLE INTERACTION
        if (!memoBeingPickedUp)
        {
            _interact.blockInteractionOverride = false;
            GetComponent<Collider>().enabled = true;
        }
        // SHOW TEXT
        if (memoBeingPickedUp) memoTextComponent.text = memoTextString;
        else MakeMemoTextNonsense();
        // UPDATE STATE
        if (!memoBeingPickedUp) _playerState.IsReadingMemo(false);
        isBeingPickedUp = false;
        isBeingSetDown = false;
        isPickedUp = memoBeingPickedUp;
        isSetDown = !memoBeingPickedUp;
    }
}