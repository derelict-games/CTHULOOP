using UnityEngine;

public class SlopeDetectionScript : RyanBehaviour
{
    public LayerMask groundLayer;
    public float slopeForceRayLength;
    Ray slopeDetectionRay;
    public Vector3 groundAngle;
    public Vector3 up;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        slopeForceRayLength = 2;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        FindOutIfPlayerOnSlope();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    private void FindOutIfPlayerOnSlope()
    {
        // PLAYER IS NOT ON SLOPE UNTIL PROVEN OTHERWISE
        _playerState.IsOnSlope(false);
        // MAKE SLOPE DETECTION RAY
        slopeDetectionRay = new Ray(playerObject.transform.position, -Vector3.up); // use for flat gravity games
        if (Physics.Raycast(slopeDetectionRay, out RaycastHit hit, slopeForceRayLength, groundLayer))
        {
            if (hit.normal != Vector3.up) _playerState.IsOnSlope(true); // use for flat gravity games
            up = Vector3.up;
            groundAngle = hit.normal;
        }
        // IF PLAYER IS JUMPING, WE DO NOT CARE WHAT ANGLE THE GROUND BELOW IS. THE PLAYER IS NOT ON A SLOPE
        if (_playerState.isJumping) _playerState.IsOnSlope(false);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //private void OnDrawGizmos()
    //{
    //    Gizmos.DrawRay(slopeDetectionRay);
    //}
}