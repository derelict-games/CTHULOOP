using UnityEngine;

public class SeveredLightScript : RyanBehaviour
{
    [Range(1, 10)] public float proximityLightDistance;
    GameObject areaLight;
    RoomUnitCellScript _room;
    Vector3 lightPosition;
    float distanceFromPlayer;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        areaLight = transform.Find("Area Light").gameObject;
        _room = transform.parent.parent.gameObject.GetComponent<RoomUnitCellScript>();
        FindLightPosition();
        // START WITH LIGHT ON
        if (_room.startWithLightOn) TurnLightOn();
        else TurnLightOff();
    }

    void FindLightPosition()
    {
        lightPosition = transform.position;
        lightPosition = new Vector3(lightPosition.x, 0, lightPosition.z);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (!_room.useProximityLights) return;
        FindDistanceFromPlayer();
        // TURN LIGHT ON WHEN PLAYER GETS CLOSE ENOUGH
        if (!areaLight.activeSelf && !_room.keepLightOff && distanceFromPlayer < proximityLightDistance) TurnLightOn();
        // TURN LIGHT OFF IF PLAYER GETS TOO FAR
        if (areaLight.activeSelf && !_room.keepLightOn && distanceFromPlayer > proximityLightDistance) TurnLightOff();
    }

    void TurnLightOn()
    {
        areaLight.SetActive(true);
    }

    void TurnLightOff()
    {
        areaLight.SetActive(false);
    }

    void FindDistanceFromPlayer()
    {
        Vector3 playerPosition = playerObject.transform.position;
        playerPosition = new Vector3(playerPosition.x, 0, playerPosition.z);
        distanceFromPlayer = (playerPosition - lightPosition).magnitude;
    }
}