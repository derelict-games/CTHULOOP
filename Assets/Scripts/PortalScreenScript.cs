using UnityEngine;

public class PortalScreenScript : RyanBehaviour
{
    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    [HideInInspector] public PortalContainerScript _portalContainer;
    #endregion

    public bool portalTriggerStale;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        //playerObject = RyanMethod.FindGameObjectWithString("PLAYER");
        //_gameController = RyanMethod.GetComponentFromGameObject<GameControllerLevelScript>(RyanMethod.FindGameObjectWithString("GAME"));
        _loopRoom = transform.parent.gameObject.GetComponent<LoopRoomScript>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == playerObject) if (_dev.displayMethodEntryLogs) Debug.LogWarning("PortalScreenScript: OnTriggerEnter()");
        if (portalTriggerStale) return;
        //if (other.gameObject.CompareTag("Player")) _portalContainer.TeleportPlayer(other.gameObject, this.gameObject);//string
        //if (other.gameObject == playerObject) _portalContainer.TeleportPlayer(other.gameObject, this.gameObject);
        if (other.gameObject == playerObject && _gameController.currentLoopComplete) _loopRoom.HandleProgression();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == playerObject) if (_dev.displayMethodEntryLogs) Debug.LogWarning("PortalScreenScript: OnTriggerExit()");
        //if (other.gameObject.CompareTag("Player")) portalTriggerStale = false;//string
        if (other.gameObject == playerObject) portalTriggerStale = false;
    }
}