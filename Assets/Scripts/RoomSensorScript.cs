using UnityEngine;

public class RoomSensorScript : RyanBehaviour
{
    public bool roomSensed;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        DetectRoom();
    }

    void DetectRoom()
    {
        foreach (Collider collider in Physics.OverlapSphere(transform.position, transform.lossyScale.x))
        {
            if (collider.gameObject.TryGetComponent<RoomUnitCellScript>(out RoomUnitCellScript roomUnitCell)) roomSensed = true;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    /*
    void OnTriggerStay(Collider other)
    {
        Debug.Log("TRIGGER: " + other);
        if (other.gameObject.TryGetComponent<RoomUnitCellScript>(out RoomUnitCellScript room)) roomSensed = true;
    }
    */
}