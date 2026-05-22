using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectLookScript : RyanBehaviour
{
    public GameObject objectPointedAt;
    [Range(0, 10)] public float lookRange;
    LayerMask interactLayer;
    public GameObject interactControlsPanel;
    public bool interactInput;
    public bool interactInputStale;
    public float timeSinceInteraction;
    public float timeBetweenInteractionsMin = 0.1f;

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
        interactLayer = 1 << LayerMask.NameToLayer("InteractLayer");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        GetTarget();
        CheckForInteractInput();
        timeSinceInteraction += Time.deltaTime;
    }

    public GameObject GetTarget()
    {
        if (/*_gameState.isGameEnding ||*/ _dialogueDisplay.isShowingDialogue || _gameState.isCutscene || _gameState.isPaused || _madness.goneLoopy || _gameState.isGameOver || _gameState.isRespawning || timeSinceInteraction < timeBetweenInteractionsMin) return null;
        // REMOVE ANY PREVIOUS TARGETS
        objectPointedAt = null;
        // MAKE RAY REPRESENTING WHERE PLAYER IS LOOKING
        Ray cameraLookRay = new Ray(transform.position, transform.forward);
        // SEE IF PLAYER IS LOOKING AT AN INTERACTABLE OBJECT WITHIN RANGE
        if (Physics.Raycast(cameraLookRay, out RaycastHit hit, lookRange, interactLayer) && !_dialogueDisplay.isShowingDialogue)
        {
            // GET GAMEOBJECT OF THING POINTED AT
            objectPointedAt = hit.transform.gameObject;
            InteractableItemScript _interact;
            if (!objectPointedAt.TryGetComponent<InteractableItemScript>(out _interact)) return null;
            _interact.isLookedAt = true;
            if (_interact.canBeInteracted)
            {
                _playerState.IsLookingAtInteractableObject(true);
                _playerState.objectBeingLookedAt = objectPointedAt;
            }
            else
            {
                _playerState.IsLookingAtInteractableObject(false);
                return null;
            }
        }
        else
        {
            _playerState.IsLookingAtInteractableObject(false);
            _playerState.objectBeingLookedAt = null;
        }
        // RETURN THE GAMEOBJECT IF A GAMEOBJECT IS FOUND
        if (objectPointedAt != null) return objectPointedAt;
        // RETURN NULL IF NO TARGET IS FOUND
        else return null;
    }

    public bool CheckForInteractInput()
    {
        if (_gameState.isPaused || _gameState.isInMainMenu || _madness.goneLoopy || _gameState.isGameOver) InteractInputStale(true);
        // CHECK CONDITIONS FOR REMOVING STALE INTERACT INPUT
        if (interactInputStale) if (!(_gameState.isPaused || _gameState.isInMainMenu) && !(_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputHeld())) InteractInputStale(false);
        if (interactInputStale) InteractInput(false);
        //if (!interactInputStale) InteractInput(_input.FaceButtonSouthInputPressed() || _input.MouseClickLeftInputPressed());
        if (!interactInputStale && timeSinceInteraction > timeBetweenInteractionsMin) InteractInput(_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputPressed());
        return interactInput;
    }

    void InteractInput(bool value)
    {
        if (value == true) InteractInputStale(false);
        interactInput = value;
        // RESET TIME SINCE INTERACT INPUT
        if (interactInput) timeSinceInteraction = 0;
    }

    void InteractInputStale(bool value)
    {
        interactInputStale = value;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * lookRange);
    }
}