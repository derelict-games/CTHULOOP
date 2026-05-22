using UnityEngine;

public class FaceTowardPlayerScript : RyanBehaviour
{
    public enum FollowType { FollowStatic, FollowJittered }
    [SerializeField] public FollowType followType;

    public bool allowRotateHorizontal;
    public bool allowRotateVertical;
    [Range(0, 1)] public float lerpSpeed;
    float lerpSpeedAdjusted;
    Vector3 lookTargetPosition;
    public float angularVelocityCurrent;
    Vector3 forwardVectorPreviousFrame;
    Vector3 forwardVectorCurrentFrame;
    GameObject jitterTarget;
    GameObject lookTarget;
    Quaternion initialLocalRotation;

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
        if (lerpSpeed == 0) lerpSpeed = 1;
        jitterTarget = playerHeadObject.transform.Find("EyeballJitterLookTarget").gameObject;
        initialLocalRotation = transform.localRotation;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        lookTarget = (followType == FollowType.FollowJittered) ? jitterTarget : playerHeadObject;
        lookTargetPosition = lookTarget.transform.position;
        lerpSpeedAdjusted = Mathf.Pow(lerpSpeed, 2);
        // RECORD PREVIOUS FORWARD DIRECTION TO GET "ANGULAR VELOCITY"
        forwardVectorPreviousFrame = transform.forward;
        // ACTIVATE ROTATION METHODS
        if (allowRotateHorizontal && !allowRotateVertical) FacePlayerHorizontal();
        if (allowRotateVertical && !allowRotateHorizontal) FacePlayerVertical();
        if (allowRotateHorizontal && allowRotateVertical) FacePlayerHorizontalAndVertical();
        // LOOK AT LERPED TARGET POSITION
        transform.LookAt(lookTargetPosition);
        // RECORD CURRENT FORWARD DIRECTION TO GET "ANGULAR VELOCITY"
        forwardVectorCurrentFrame = transform.forward;
        // GET "ANGULAR VELOCITY"
        angularVelocityCurrent = Mathf.Lerp(angularVelocityCurrent, Mathf.Abs(Vector3.Angle(forwardVectorPreviousFrame, forwardVectorCurrentFrame) / Time.deltaTime), 0.01f);
        //if (angularVelocityCurrent < 0.01f) Debug.Log(angularVelocityCurrent);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FacePlayerHorizontal()
    {
        lookTargetPosition = Vector3.Lerp(lookTargetPosition, lookTarget.transform.position, lerpSpeedAdjusted * 60 * Time.deltaTime);
        lookTargetPosition = new Vector3(lookTargetPosition.x, transform.position.y, lookTargetPosition.z);
    }

    void FacePlayerVertical()
    {
        // STOP HEAD FROM SPIINING AROUND, LOL
        if (Mathf.Abs(transform.rotation.eulerAngles.y) > 100) transform.localRotation = initialLocalRotation;
        // FACE PLAYER
        lookTargetPosition = transform.position + transform.forward * HorizontalDistanceToTarget();
        lookTargetPosition = new Vector3(lookTargetPosition.x, Mathf.Lerp(lookTargetPosition.y, lookTarget.transform.position.y, lerpSpeedAdjusted * 60 * Time.deltaTime), lookTargetPosition.z);
    }

    void FacePlayerHorizontalAndVertical()
    {
        lookTargetPosition = Vector3.Lerp(lookTargetPosition, lookTarget.transform.position, lerpSpeedAdjusted * 60 * Time.deltaTime);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    float HorizontalDistanceToTarget()
    {
        Vector3 vectorToTarget = lookTarget.transform.position - transform.position;
        vectorToTarget = new Vector3(vectorToTarget.x, 0, vectorToTarget.z);
        float horizontalDistanceToTarget = vectorToTarget.magnitude;
        return horizontalDistanceToTarget;
    }

    float VerticalDistanceToTarget()
    {
        float verticalDistanceToTarget = lookTarget.transform.position.y - transform.position.y;
        return verticalDistanceToTarget;
    }
}