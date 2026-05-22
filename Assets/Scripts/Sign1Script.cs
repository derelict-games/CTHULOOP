using UnityEngine;

public class Sign1Script : RyanBehaviour
{
    InteractableItemScript _interactTrigger;
    public bool isBeingRead;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        _dialogueDump = RyanMethod.GetComponentFromGameObject<DialogueDumpScript>(RyanMethod.FindGameObjectWithString("DIALOGUE"));
        _interactTrigger = GetComponent<InteractableItemScript>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_interactTrigger.isInteracted)
        {
            IsBeingRead(true);
            _dialogueDump.MonolithSignText();
        }
        if (isBeingRead && !_dialogueDisplay.isShowingDialogue)
        {
            OnSignReadExit();
            IsBeingRead(false);
        }
    }

    void IsBeingRead(bool value)
    {
        isBeingRead = value;
    }

    void OnSignReadExit()
    {
    }
}