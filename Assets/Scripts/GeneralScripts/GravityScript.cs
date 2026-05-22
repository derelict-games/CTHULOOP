//using UnityEngine;

//public class GravityScript : MonoBehaviour
//{
//    #region REFERENCE SCRIPTS
//    [Header("REFERENCE SCRIPTS")]
//    PlayerStateCollectorScript _playerState;
//    public PlayerJumpController _jump;
//    #endregion

//    #region REFERENCE OBJECTS
//    [Header("REFERENCE OBJECTS")]
//    GameObject playerObject;
//    public GameObject playerFeet;
//    public GameObject currentPlanet;
//    #endregion


//    [Range(0, 10)] public float gravityForceBaseline;
//    public float gravityForce;
//    public Vector3 gravityDirection;
//    public float playerDistFromGravityObjectInPreviousFrame;
//    public float playerDistFromGravityObject;
//    public float playerDistanceFromPlanetSurface;
//    [Range(0, 1)] public float gravityRotationLerp; // 1
//    public bool isGravitying;

//    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
//    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
//    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

//    void Awake()
//    {
//        playerObject = GameObject.FindWithTag("Player");
//        _playerState = playerObject.GetComponent<PlayerStateCollectorScript>();
//        _jump = playerObject.GetComponentInChildren<PlayerJumpController>();
//        playerFeet = playerObject.transform.Find("PlayerFeet").gameObject;
//    }

//    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

//    void FixedUpdate()
//    {
//        CalculateGravityDistance();
//        CalculateGravityForce();
//        CalculateGravityDirection();
//        //BeChildOfPlanet(currentPlanet);
//        AdjustPlayerRotation(gravityRotationLerp);
//        if (_jump.timeSinceJump > 0.15f) isGravitying = true;
//        //if (!_playerState.isGrapplingToPlanet) isGravitying = true;
//        else isGravitying = false;
//        if (isGravitying) PullPlayerDown();
//    }

//    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

//    public void CalculateGravityDistance()
//    {
//        playerDistFromGravityObjectInPreviousFrame = playerDistFromGravityObject;
//        playerDistFromGravityObject = (playerObject.transform.position - transform.position).magnitude;
//    }

//    public void CalculateGravityForce()
//    {
//        //gravityForce = gravityForceBaseline * Mathf.Sqrt(currentPlanet.transform.lossyScale.y);
//        gravityForce = gravityForceBaseline;
//    }

//    public void CalculateGravityDirection()
//    {
//        gravityDirection = (transform.position - playerObject.transform.position).normalized;
//    }

//    public void BeChildOfPlanet(GameObject newPlanet)
//    {
//        transform.parent = newPlanet.transform;
//        transform.position = newPlanet.transform.position;
//        currentPlanet = newPlanet;
//    }

//    public void AdjustPlayerRotation(float gravityLerpValue)
//    {
//        // CALCULATE QUATERNION WHICH WILL MAKE PLAYER STAND UPRIGHT ON PLANET
//        Quaternion targetRotation = Quaternion.FromToRotation(playerObject.transform.up, -gravityDirection) * playerObject.transform.rotation;
//        // ADJUST LERP VALUE FOR ROTATION TRANSITION BASED ON WHETHER LATCHED ONTO PLANET OR NOT
//        //float gravityRotationLerp;
//        //if (_playerState.isGrapplingToPlanet)
//        //{
//        //    gravityRotationLerp = Mathf.Clamp(Mathf.Pow((playerDistanceFromPlanetSurface + 1), -1), 0, 1);
//        //}
//        //if (_playerState.isLatched) gravityRotationLerp = gravityRotationLerpLatched;
//        //else gravityRotationLerp = gravityLerpValue;
//        // LERP PLAYER TO UPRIGHT POSITION
//        playerObject.transform.rotation = Quaternion.Slerp(playerObject.transform.rotation, targetRotation, gravityLerpValue);
//        //playerObject.transform.rotation = Quaternion.Slerp(playerObject.transform.rotation, targetRotation, 1 / (playerDistanceFromPlanetSurface + 1));
//    }

//    public bool CheckIfPlayerAboutToHitPlanet()
//    {
//        if (Physics.Raycast(playerFeet.transform.position, gravityDirection, out RaycastHit hit, playerObject.GetComponent<Rigidbody>().velocity.magnitude * Time.fixedDeltaTime / 2))
//        {
//            //Debug.Log("hit = " + hit);
//            //Debug.Log("hit = " + hit.collider.gameObject.tag);
//            if (hit.collider.gameObject.tag == "Ground" && !_playerState.isGrounded)
//            {
//                //Debug.Log("ABOUT TO HIT PLANET");
//                return true;
//            }
//            else return false;
//        }
//        else return false;
//    }

//    public void PullPlayerDown()
//    {
//        // ONLY PULL PLAYER TOWARD PLANET IF PLAYER IS NOT GROUNDED
//        //if (!_playerState.isGrounded || _playerState.isJumping)
//            //{
//            // POSITION METHOD
//            //playerObject.transform.position += gravityDirection * gravityForce * Time.fixedDeltaTime;
//            // FORCE METHOD (REQUIRES RIGID BODY)
//            //playerObject.GetComponent<Rigidbody>().AddForce(gravityDirection * gravityForce);
//            // VELOCITY METHOD (REQUIRES RIGID BODY)
//            float velocityMagnitudeMax = 25;
//            Vector3 velocityAddition = gravityDirection * gravityForce * Time.fixedDeltaTime;
//            Vector3 newVelocity = playerObject.GetComponent<Rigidbody>().velocity + velocityAddition;
//            if (newVelocity.magnitude < velocityMagnitudeMax) playerObject.GetComponent<Rigidbody>().velocity += velocityAddition;
//            else playerObject.GetComponent<Rigidbody>().velocity += Vector3.zero;
//        //Debug.Log("velocity = " + playerObject.GetComponent<Rigidbody>().velocity.magnitude);
//        //}
//        //if (_playerState.isGrounded) playerObject.GetComponent<Rigidbody>().velocity += -gravityDirection * gravityForce * Time.fixedDeltaTime;
//        if (CheckIfPlayerAboutToHitPlanet()) playerObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
//    }

//    private void OnDrawGizmos()
//    {
//        Gizmos.color = Color.green;
//        //float lineLength = (playerObject.GetComponent<Rigidbody>().velocity.magnitude * Time.fixedDeltaTime);
//        float lineLength = 100;
//        Gizmos.DrawLine(playerFeet.transform.position, playerFeet.transform.position + gravityDirection * lineLength);
//    }
//}