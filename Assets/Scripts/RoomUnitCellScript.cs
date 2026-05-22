using System.Collections;
using UnityEditor;
using UnityEngine;

public class RoomUnitCellScript : MonoBehaviour
{
    #region ROOM SENSORS
    [Header("ROOM SENSORS")]
    GameObject roomSensorN;
    GameObject roomSensorS;
    GameObject roomSensorW;
    GameObject roomSensorE;
    GameObject[] roomSensors;
    #endregion

    #region SENSOR RESULTS
    [Header("SENSOR RESULTS")]
    bool roomSensedN;
    bool roomSensedS;
    bool roomSensedW;
    bool roomSensedE;
    bool[] roomsSensed;
    #endregion

    enum WallType { Default, Wall, Door, Window, Torch, Null }
    [SerializeField] WallType wallTypeN;
    [SerializeField] WallType wallTypeS;
    [SerializeField] WallType wallTypeW;
    [SerializeField] WallType wallTypeE;
    WallType[] wallTypes;

    #region WALLS
    [Header("WALLS")]
    GameObject floor;
    GameObject ceiling;
    GameObject roof;
    GameObject wallN;
    GameObject wallS;
    GameObject wallW;
    GameObject wallE;
    GameObject[] walls;
    #endregion

    #region LIGHTS
    [Header("LIGHTS")]
    public bool startWithLightOn;
    public bool keepLightOn;
    public bool keepLightOff;
    public bool useProximityLights;
    #endregion

    #region DOORS
    [Header("DOORS")]
    bool doorN;
    bool doorS;
    bool doorW;
    bool doorE;
    bool[] doors;
    #endregion

    #region WINDOWS
    [Header("WINDOWS")]
    bool windowN;
    bool windowS;
    bool windowW;
    bool windowE;
    bool[] windows;
    #endregion

    #region TORCHES
    [Header("TORCHES")]
    bool torchN;
    bool torchS;
    bool torchW;
    bool torchE;
    bool[] torches;
    #endregion

    #region MATERIALS
    [Header("MATERIALS")]
    public Material wallMaterial;
    public Material floorMaterial;
    public Material ceilingMaterial;
    #endregion

    #region ORIENTATION
    [Header("ORIENTATION")]
    public bool flipThingN;
    public bool flipThingS;
    public bool flipThingW;
    public bool flipThingE;
    #endregion

    #region FLOOR
    [Header("FLOOR")]
    public Color floorColor;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        FindStuff();
        walls = new GameObject[] { wallN, wallS, wallW, wallE };
        wallTypes = new WallType[] { wallTypeN, wallTypeS, wallTypeW, wallTypeE };
        roomSensors = new GameObject[] { roomSensorN, roomSensorS, roomSensorW, roomSensorE };
        roomsSensed = new bool[] { roomSensedN, roomSensedS, roomSensedW, roomSensedE };
        doors = new bool[] { doorN, doorS, doorW, doorE };
        windows = new bool[] { windowN, windowS, windowW, windowE };
        torches = new bool[] { torchN, torchS, torchW, torchE };
        AssignMaterials();
        SenseRooms();
        SpawnTorches();
        SpawnDoors();
        SpawnWindows();
        SpawnWalls();
    }

    void FindStuff()
    {
        roomSensorN = transform.Find("RoomSensorN").gameObject;
        roomSensorS = transform.Find("RoomSensorS").gameObject;
        roomSensorW = transform.Find("RoomSensorW").gameObject;
        roomSensorE = transform.Find("RoomSensorE").gameObject;
        wallN = transform.Find("UnitCellWallN").gameObject;
        wallS = transform.Find("UnitCellWallS").gameObject;
        wallW = transform.Find("UnitCellWallW").gameObject;
        wallE = transform.Find("UnitCellWallE").gameObject;
        floor = transform.Find("UnitCellFloor").gameObject;
        ceiling = transform.Find("UnitCellCeiling").gameObject;
        roof = ceiling.transform.Find("UnitCellRoof").gameObject;
    }

    void AssignMaterials()
    {
        foreach (GameObject wall in walls)
        {
            if (wallMaterial != null)
            {
                wall.GetComponent<MeshRenderer>().material = wallMaterial;
                wall.transform.Find("UnitCellWallOtherSide").GetComponent<MeshRenderer>().material = wallMaterial;
            }
        }
        if (ceilingMaterial != null) ceiling.GetComponent<MeshRenderer>().material = ceilingMaterial;
        if (wallMaterial != null) roof.GetComponent<MeshRenderer>().material = wallMaterial;
        if (floorMaterial != null) floor.GetComponent<MeshRenderer>().material = floorMaterial;
        if (floorColor != Color.white) floor.GetComponent<MeshRenderer>().material.color = floorColor;
    }

    void SpawnWalls()
    {
        for (int i = 0; i < walls.Length; i++)
        {
            if (walls[i] != null) walls[i].SetActive((!roomsSensed[i] || wallTypes[i] == WallType.Wall) && wallTypes[i] is not WallType.Null);
            if (wallTypes[i] is WallType.Null) walls[i].SetActive(false);
        }
    }

    void SpawnDoors()
    {
        GameObject doorObject = Resources.Load("Prefabs/DoorContainer (Single)") as GameObject;
        for (int i = 0; i < wallTypes.Length; i++)
        {
            if (wallTypes[i] == WallType.Door) SpawnThingOnWall(doorObject, walls[i]);
        }
    }

    void SpawnWindows()
    {
        GameObject windowObject = Resources.Load("Prefabs/WindowContainer (Single)") as GameObject;
        for (int i = 0; i < wallTypes.Length; i++)
        {
            if (wallTypes[i] == WallType.Window) SpawnThingOnWall(windowObject, walls[i]);
        }
    }

    void SpawnTorches()
    {
        GameObject torchObject = Resources.Load("Prefabs/TorchWall") as GameObject;
        for (int i = 0; i < wallTypes.Length; i++)
        {
            if (wallTypes[i] == WallType.Torch) SpawnThingOnWall(torchObject, walls[i]);
        }
    }

    void SpawnThingOnWall(GameObject thing, GameObject wall)
    {
        Vector3 thingSpawnPosition = new Vector3(wall.transform.position.x, transform.position.y, wall.transform.position.z);
        Quaternion thingSpawnRotation = wall.transform.rotation * Quaternion.Euler(90, 180, 0);
        if ((wall.name == "UnitCellWallN" && flipThingN) || (wall.name == "UnitCellWallS" && flipThingS) || (wall.name == "UnitCellWallW" && flipThingW) || (wall.name == "UnitCellWallE" && flipThingE))
        {
            thingSpawnRotation *= Quaternion.AngleAxis(180, thing.transform.up);
        }
        Instantiate(thing, thingSpawnPosition, thingSpawnRotation, transform);
        if (thing.transform.Find("WallLeft") != null) thing.transform.Find("WallLeft").GetComponent<MeshRenderer>().material = wallMaterial;
        if (thing.transform.Find("WallRight") != null) thing.transform.Find("WallRight").GetComponent<MeshRenderer>().material = wallMaterial;
        if (thing.transform.Find("WallTop") != null) thing.transform.Find("WallTop").GetComponent<MeshRenderer>().material = wallMaterial;
        if (thing.transform.Find("WallBottom") != null) thing.transform.Find("WallBottom").GetComponent<MeshRenderer>().material = wallMaterial;
        Destroy(wall);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void SenseRooms()
    {
        for (int i = 0; i < roomSensors.Length; i++)
        {
            roomsSensed[i] = SenseRoom(roomSensors[i]);
        }
    }

    bool SenseRoom(GameObject roomSensor)
    {
        RoomSensorScript _colliderSensor = roomSensor.GetComponent<RoomSensorScript>();
        return _colliderSensor.roomSensed;
    }
}