using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class InteractableItemScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    [SerializeField] InteractEnableZoneScript _interactEnableZone;
    [SerializeField] InteractDisableZoneScript _interactDisableZone;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    public GameObject[] bodyObjects;
    [HideInInspector] public GameObject itemIndicator;
    #endregion

    #region INTERACTION PARAMETERS
    [Header("INTERACTION PARAMETERS")]
    public bool singleUse;
    public bool useInteractEnableZone;
    public bool useInteractDisableZone;
    public bool allowGlow = true;
    #endregion

    #region INTERACTION STATES
    [Header("INTERACTION STATES")]
    public bool isLookedAt;
    //public bool interactInput;
    public bool interactInputStale;
    public bool interactionRequested;
    public bool canBeInteracted;
    public bool blockInteractionOverride;
    public bool isInteracted;
    public bool wasInteracted;
    public bool playerInInteractEnableZone;
    public bool playerInInteractDisableZone;
    #endregion

    public Color[] originalColor;
    public Color glowColor = new Color(0.25f, 0.25f, 0.25f);
    
    EyeballScript _eyeball;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        // IF INTERACTION ZONE IS USED, FIND IT AND ITS SCRIPT
        if (useInteractEnableZone && _interactEnableZone == null) _interactEnableZone = RyanMethod.GetComponentFromGameObject<InteractEnableZoneScript>(transform.Find("InteractEnableZone").gameObject);
        if (useInteractDisableZone && _interactEnableZone == null) _interactDisableZone = RyanMethod.GetComponentFromGameObject<InteractDisableZoneScript>(transform.Find("InteractDisableZone").gameObject);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        InteractableObjectMethods();
        _eyeball = RyanMethod.GetComponentFromGameObject<EyeballScript>(this.gameObject);
    }

    public void InteractableObjectMethods()
    {
        SetLayer();
        PrepareObjectGlowEffect();
        itemIndicator = RyanMethod.FindGameObjectWithString(transform, "IndicatorContainer");
    }

    public void SetLayer()
    {
        gameObject.layer = LayerMask.NameToLayer("InteractLayer");
    }

    public void PrepareObjectGlowEffect()
    {
        // IF NO BODY OBJECT HAS BEEN ASSIGNED, MAKE THE OBJECT WITH THE SCRIPT THE BODY OBJECT
        if (bodyObjects.Length == 0) bodyObjects = new GameObject[1] { this.gameObject };
        // MAKE "ORIGINAL COLOR" ARRAY THE SAME SIZE AS THE BODY OBJECTS ARRAY
        originalColor = new Color[bodyObjects.Length];
        for (int i = 0; i < bodyObjects.Length; i++)
        {
            // DETERMINE THE ORIGINAL COLOR OF EACH BODY OBJECT
            //originalColor[i] = bodyObjects[i].GetComponent<MeshRenderer>().material.color;
            originalColor[i] = RyanMethod.GetComponentFromGameObject<MeshRenderer>(bodyObjects[i]).material.color;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //CheckForInteractInput();
        CheckForInteraction();
        isLookedAt = (this.gameObject == _objectLook.objectPointedAt);
        interactInputStale = _input.faceButtonSouthInputHeld;
    }

    //public bool CheckForInteractInput()
    //{
    //    if (_gameState.isPaused || _gameState.isInMainMenu) interactInputStale = true;
    //    // CHECK CONDITIONS FOR REMOVING STALE INTERACT INPUT
    //    if (interactInputStale) if (!(_gameState.isPaused || _gameState.isInMainMenu) && !(_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputHeld())) interactInputStale = false;
    //    //if (!interactInputStale) interactInput = (_input.FaceButtonSouthInputPressed() || _input.MouseClickLeftInputPressed());
    //    if (!interactInputStale) interactInput = (_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputPressed());
    //    return interactInput;
    //}

    public void CheckForInteraction()
    {
        if (isLookedAt)
        {
            canBeInteracted = CanBeInteracted();
            this.ActivateGlow(canBeInteracted);
            // CHECK IF INTERACTION IS REQUESTED
            interactionRequested = _objectLook.interactInput;
            //if (interactionRequested) Debug.Log("interactionRequested");
            // TRIGGER INTERACTION
            if (interactionRequested && canBeInteracted) Interact();
            // ONLY ALLOW INTERACTION TO OCCUR ON ONE FRAME
            if (wasInteracted) isInteracted = false;
            // KEEP TRACK OF IF OBJECT WAS INTERACTED WITH IN THE LAST FRAME
            wasInteracted = isInteracted;
        }
        else
        {
            this.ActivateGlow(false);
        }
        //CanBeInteracted();
        //isLookedAt = _playerState.objectBeingLookedAt == this.gameObject;
        // ACTIVATE GLOW OBJECT IF LOOKED AT
        //if (isLookedAt && CanBeInteracted()) this.ActivateGlow();
        //else DeactivateGlow();
        // CHECK IF INTERACTION IS REQUESTED
        //interactionRequested = (_objectLook.interactInput && isLookedAt);
        //// TRIGGER INTERACTION
        //if (interactionRequested && canBeInteracted) Interact();
        //// ONLY ALLOW INTERACTION TO OCCUR ON ONE FRAME
        //if (wasInteracted) isInteracted = false;
        //// KEEP TRACK OF IF OBJECT WAS INTERACTED WITH IN THE LAST FRAME
        //wasInteracted = isInteracted;
        // DISPLAY TRIGGERS ON CONSOLE
        //DebugLogOutput();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public bool CanBeInteracted()
    {
        // INTERACTION IS ACCEPTED UNTIL PROVEN OTHERWISE
        canBeInteracted = true;
        // IF PLAYER IS NOT WITHIN THE INTERACT ENABLE ZONE, THE OBJECT CANNOT BE INTERACTED WITH
        if (useInteractEnableZone && !PlayerInInteractEnableZone()) canBeInteracted = false;
        // IF PLAYER IS WITHIN THE INTERACT DISABLE ZONE, THE OBJECT CANNOT BE INTERACTED WITH
        if (useInteractDisableZone && PlayerInInteractDisableZone()) canBeInteracted = false;
        // IF THIS OBJECT IS AN EYEBALL AND PLAYER IS ALREADY HOLDING AN EYEBALL OF CTHULHU, THE OBJECT CANNOT BE INTERACTED WITH
        if (_eyeball != null) if (_playerState.hasEyeballOfCthulhu) canBeInteracted = false;
        // IF INTERACTION IS DISABLED EXTERNALLY, DO NOT ALLOW INTERACTION
        if (blockInteractionOverride) canBeInteracted = false;
        // IF INPUT IS STALE, DO NOT ALLOW INTERACTION
        if (interactInputStale) canBeInteracted = false;
        return canBeInteracted;
    }

    public bool PlayerInInteractEnableZone()
    {
        // IF PLAYER IS WITHIN THE INTERACT ENABLE ZONE, ACCEPT THE INTERACTION
        if (useInteractEnableZone && _interactEnableZone.playerInInteractEnableZone) return true;
        else return false;
    }

    public bool PlayerInInteractDisableZone()
    {
        // IF PLAYER IS WITHIN THE INTERACT DISABLE ZONE, ACCEPT THE INTERACTION
        if (useInteractDisableZone && _interactDisableZone.playerInInteractDisableZone) return true;
        else return false;
    }

    public void ActivateGlow(bool activateState)
    {
        if (!allowGlow) return;
        if (activateState == true)
        {
            foreach (GameObject bodyObject in bodyObjects)
            {
                bodyObject.GetComponent<MeshRenderer>().material.EnableKeyword("_EMISSION");//string
                bodyObject.GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", glowColor);//string
            }
        }
        else
        {
            for (int i = 0; i < bodyObjects.Length; i++)
            {
                bodyObjects[i].GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", originalColor[i]);//string
                bodyObjects[i].GetComponent<MeshRenderer>().material.DisableKeyword("_EMISSION");//string
            }
        }
        
    }

    public void Interact()
    {
        //Debug.Log($"Interact({this.gameObject.name})");
        isInteracted = true;
        // DISABLE SCRIPT IF ONE-TIME USE
        if (singleUse) ActivateInteractability(false);
        //interactInputStale = true;
    }

    public void ActivateInteractability(bool value)
    {
        blockInteractionOverride = !value;
        itemIndicator.SetActive(value);
        this.gameObject.layer = (value == true) ? 16 : 0;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DebugLogOutput()
    {
        if (isInteracted) Debug.LogWarning(this.gameObject.name + " IS INTERACTED");
        if (wasInteracted) Debug.LogWarning(this.gameObject.name + " WAS INTERACTED");
    }
}