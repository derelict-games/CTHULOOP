using UnityEngine;

public class RevolveScript : MonoBehaviour
{
    public bool canRevolve;
    PlayerStateCollectorScript _playerState;
    public GameObject stationaryObject;
    [Range(0.1f, 10)] public float revolveSpeedMin;
    [Range(0.1f, 10)] public float revolveSpeedMax;
    private float revolveSpeed;
    public Vector3 vectorBetween;
    public Vector3 randomVector;
    public Vector3 revolutionVector;
    public float orbitDistanceTarget;
    public float orbitDistanceCurrent;
    public Vector3 directionToCenterCurrent;
    GameObject playerObject;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        if (stationaryObject == null) stationaryObject = GameObject.Find("Earth");
        CalculateRevolutionVector();
        revolveSpeed = Random.Range(revolveSpeedMin, revolveSpeedMax);
        orbitDistanceTarget = (stationaryObject.transform.position - transform.position).magnitude;
        playerObject = GameObject.Find("PLAYER");
        _playerState = playerObject.GetComponent<PlayerStateCollectorScript>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (canRevolve) Revolve(stationaryObject, revolutionVector, revolveSpeed);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void CalculateRevolutionVector()
    {
        vectorBetween = transform.position - stationaryObject.transform.position;
        randomVector = new Vector3(Random.Range(-100, 100), Random.Range(-100, 100), Random.Range(-100, 100)) / 100;
        revolutionVector = Vector3.Cross(vectorBetween, randomVector);
    }

    public void Revolve(GameObject stationaryObject, Vector3 rotationVector, float revolutionSpeed)
    {
        transform.RotateAround(stationaryObject.transform.position, rotationVector, revolutionSpeed * Time.deltaTime);
    }
}