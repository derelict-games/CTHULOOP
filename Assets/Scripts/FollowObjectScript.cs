using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowObjectScript : MonoBehaviour
{
    public GameObject objectToFollow;
    //public bool followRotation;
    Vector3 initialOffset;
    public Vector3 objectMotionDirection;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {

    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        initialOffset = transform.position - objectToFollow.transform.position;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        Follow();
        FaceDirectionOfFollowObjectMotion();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Follow()
    {
        transform.position = objectToFollow.transform.position + initialOffset;
    }

    void FaceDirectionOfFollowObjectMotion()
    {
        // FIND DIRECTION OF TARGET OBJECT'S MOTION
        //objectMotionDirection = Vector3.Lerp(objectMotionDirection, objectToFollow.GetComponent<Rigidbody>().velocity.normalized, 0.0125f);
        objectMotionDirection = Vector3.RotateTowards(objectMotionDirection, objectToFollow.GetComponent<Rigidbody>().velocity.normalized, 0.125f * Mathf.Deg2Rad, 1000);
        // REMOVE Y COMPONENT
        objectMotionDirection = new Vector3(objectMotionDirection.x, 0, objectMotionDirection.z).normalized;
        // SET ROTATION TO TARGET OBJECT'S MOTION'S ROTATION
        transform.LookAt(transform.position + objectMotionDirection, Vector3.up);
    }
}