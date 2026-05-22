using System.Collections;
using UnityEngine;

public class EyeballFloatScript : RyanBehaviour
{
    public float yPositionCenter;
    public float yPositionCurrent;
    public bool isFloating;
    public float floatYAmplitude;
    [Range(0, 1)] public float floatFrequency;
    public float timeSinceFloat;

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
        floatYAmplitude = 2.5f;
        floatFrequency = Random.Range(0.25f, 2);
        yPositionCenter = dreamLevelObject.transform.position.y + floatYAmplitude + 0.25f;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (!isFloating && (_input.faceButtonWestInputPressed || transform.localPosition.y < 0.6f)) StartCoroutine(StartFloating());
        yPositionCurrent = transform.position.y;
        if (isFloating)
        {
            timeSinceFloat += Time.deltaTime;
            Float();
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    IEnumerator StartFloating()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Collider>().isTrigger = true;
        while (transform.position.y < yPositionCenter)
        {
            yield return new WaitForEndOfFrame();
            transform.position += Vector3.up * Time.deltaTime;
        }
        isFloating = true;
    }

    void Float()
    {
        yPositionCurrent = yPositionCenter + floatYAmplitude * Mathf.Sin(floatFrequency * timeSinceFloat);
        transform.position = new Vector3(transform.position.x, yPositionCurrent, transform.position.z);
    }
}