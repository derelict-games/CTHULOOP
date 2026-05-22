using UnityEngine;

public class ClimbZoneScript : RyanBehaviour
{
    public bool climbEnableZone;
    public bool climbDisableZone;
    [HideInInspector] public bool playerInClimbEnableZone;
    [HideInInspector] public bool playerInClimbDisableZone;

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
        //Destroy(GetComponent<MeshFilter>());
        //Destroy(GetComponent<MeshRenderer>());
        if (!climbEnableZone && !climbDisableZone) climbEnableZone = true;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            if (climbEnableZone) playerInClimbEnableZone = true;
            if (climbDisableZone) playerInClimbDisableZone = true;
            _playerState.IsInClimbZone(true, this.transform.parent.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (climbEnableZone && other.gameObject == playerObject) playerInClimbEnableZone = false;
        if (climbDisableZone && other.gameObject == playerObject) playerInClimbDisableZone = false;
    }
}