using UnityEngine;

public class InclineCheckScript : RyanBehaviour
{
    #region NODES
    [Header("NODES")] 
    public GameObject centerNode;
    public GameObject forwardNode;
    public GameObject backwardNode;
    public GameObject rightNode;
    public GameObject leftNode;
    public GameObject[] inclineNodes;
    #endregion

    #region NODE HEIGHTS
    [Header("NODE HEIGHTS")]
    public float centerNodeHeight;
    public float forwardNodeHeight;
    public float backwardNodeHeight;
    public float rightNodeHeight;
    public float leftNodeHeight;
    public float[] inclineNodeHeights;
    #endregion

    #region NODE ANGLES
    [Header("NODE ANGLES")] 
    public float forwardAngle;
    public float rightAngle;
    public float[] inclineNodeAngles;
    #endregion

    public LayerMask groundLayer;
    [Range(0.1f, 5)] public float inclineNodeRayRange; // 2
    [Range(0.1f, 2)] public float nodeDistance; // 0.25

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        centerNode = transform.Find("Center").gameObject;
        forwardNode = transform.Find("+Z (forward)").gameObject;
        backwardNode = transform.Find("-Z (backward)").gameObject;
        rightNode = transform.Find("+X (right)").gameObject;
        leftNode = transform.Find("-X (left)").gameObject;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        inclineNodes = new GameObject[] {centerNode, forwardNode, backwardNode, rightNode, leftNode};
        inclineNodeHeights = new float[] {centerNodeHeight, forwardNodeHeight, backwardNodeHeight, rightNodeHeight, leftNodeHeight};
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_playerState.isGrounded) CalculateIncline();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void CalculateIncline()
    {
        for (int i = 0; i < inclineNodes.Length; i++)
        {
            inclineNodeHeights[i] = 0;
            Ray cameraLookRay = new Ray(inclineNodes[i].transform.position, -inclineNodes[i].transform.up);
            // CALCULATE HEIGHTS TO GROUND FROM NODES
            if (Physics.Raycast(cameraLookRay, out RaycastHit hit, inclineNodeRayRange, groundLayer))
            {
                inclineNodeHeights[i] = -hit.distance;
            }
            else inclineNodeHeights[i] = -transform.localPosition.y;
            inclineNodeHeights[i] += transform.localPosition.y;
        }
        // FIND ANGLE BETWEEN NODE AND CENTER NODE
        forwardAngle = Mathf.Atan((inclineNodeHeights[1] - inclineNodeHeights[2]) / (nodeDistance * 2)) * Mathf.Rad2Deg;
        rightAngle = Mathf.Atan((inclineNodeHeights[3] - inclineNodeHeights[4]) / (nodeDistance * 2)) * Mathf.Rad2Deg;
        // CONVERT TO 2 DECIMALS
        forwardAngle = RyanMethod.RoundToDecimalPlaces(forwardAngle, 2);
        rightAngle = RyanMethod.RoundToDecimalPlaces(rightAngle, 2);
        // CLAMP ANGLE
        forwardAngle = Mathf.Clamp(forwardAngle, -30, 30);
        rightAngle = Mathf.Clamp(rightAngle, -30, 30);
        // MAKE INCLINE REPRESENTATION OBJECT REFLECT INCLINE ANGLE
        inclineRepresentationObject.transform.localEulerAngles = new Vector3(-forwardAngle, 0, rightAngle);
    }

    //void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    // DRAW RETICLE WITH LINE
    //    for (int i = 0; i < inclineNodes.Length; i++)
    //    {
    //        Gizmos.DrawLine(inclineNodes[i].transform.position, (inclineNodes[i].transform.position + inclineNodes[i].transform.up * (inclineNodeHeights[i] - transform.localPosition.y)));
    //    }
    //}
}