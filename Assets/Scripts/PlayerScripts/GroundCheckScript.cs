using System;
using UnityEngine;

public class GroundCheckScript : RyanBehaviour
{
    public enum GroundType { Stone, Grass };
    [SerializeField] public GroundType groundTypeCurrent;

    //public GameObject rayCastObject;
    //public GameObject rayCastObject;

    public LayerMask groundLayer;
    [Range(0f, 1f)] float groundCheckRadius; //0.15f
    [SerializeField] bool isGrounded;
    AudioSource playerFeetAudioSource;
    AudioClip landedAudioClip;
    public Material groundMaterial;
    public string groundTagCurrent;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        groundCheckRadius = GetComponent<SphereCollider>().radius;
        playerFeetAudioSource = GetComponent<AudioSource>();
        landedAudioClip = Resources.Load<AudioClip>("Sounds/slamWithReverbSound");
        groundTypeCurrent = DetectGroundMaterialTag();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        GroundCheck();
        if (_playerState.JustLanded() && !_playerState.isClimbing && playerRigidBody.velocity.y < -7.5f) DoJustLandedStuff();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public GroundType DetectGroundMaterialTag()
    {
        if (Physics.Raycast(playerObject.transform.position + Vector3.up * 0.1f, -transform.up, out RaycastHit hit, 1, groundLayer))
        {
            //rayCastObject = hit.transform.gameObject;
            groundTagCurrent = hit.transform.gameObject.tag;//string
            if (groundTagCurrent == "Stone") groundTypeCurrent = GroundType.Stone;
            if (groundTagCurrent == "Grass") groundTypeCurrent = GroundType.Grass;
            else groundTagCurrent = null;
        }
        else groundTagCurrent = null;
        return groundTypeCurrent;
    }

    public void GroundCheck()
    {
        isGrounded = false;
        isGrounded = Physics.CheckSphere(transform.position, groundCheckRadius, groundLayer);
        //collidingObjects = Physics.OverlapSphere(transform.position, groundCheckRadius, groundLayer);
        //for (int i = 0; i < collidingObjects.Length; i++)
        //{
        //    if (collidingObjects[i].CompareTag("Untagged"))//string
        //    {
        //        collidingObjects[i] = null;
        //    }
        //}
        _playerState.IsGrounded(isGrounded);
    }

    void DoJustLandedStuff()
    {
        //Debug.Log("JUST LANDED: " + playerRigidBody.velocity.y);
        _cameraShake.CameraShakeInstantaneous(0.5f, 0.5f);
        playerFeetAudioSource.pitch = 0.85f;
        playerFeetAudioSource.volume = 1f;
        playerFeetAudioSource.PlayOneShot(landedAudioClip);
    }

    //void OnTriggerEnter(Collider other)
    //{
    //    MeshRenderer meshRenderer;
    //    if (other.gameObject.TryGetComponent<MeshRenderer>(out meshRenderer)) groundMaterial = meshRenderer.material;
    //}

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    //private void OnDrawGizmos()
    //{
    //    //DRAW GROUND CHECK SPHERE:
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, groundCheckRadius);
    //}
}