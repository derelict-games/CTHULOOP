using System.Collections;
using UnityEngine;

public class PlayerTelekinesisScript : RyanBehaviour
{
    Collider heldObjectCollider;
    Rigidbody heldObjectRigidBody;
    [Range(0, 1)] public float telekinesisSpeed;
    [HideInInspector] public bool inputStale;
    bool itemPickupInputPressed;
    bool itemPickupInputReleased;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        itemPickupInputPressed = (_input.MouseClickLeftInputPressed() || _input.FaceButtonNorthInputPressed());
        itemPickupInputReleased = (_input.MouseClickLeftInputReleased() || _input.FaceButtonNorthInputReleased());
        if (inputStale && itemPickupInputReleased) inputStale = false;
        if (_playerState.isHoldingPhysicsObject) HoldItem(_playerState.heldPhysicsObject);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public IEnumerator PickUpItem(GameObject targetObject)
    {
        // MAKE OBJECT A CHILD OF PLAYER
        targetObject.transform.parent = playerTelekinesisObject.transform;
        // MOVE OBJECT TOWARDS TARGET POSITION
        while ((targetObject.transform.position - transform.position).magnitude >= telekinesisSpeed)
        {
            yield return new WaitForEndOfFrame();
            targetObject.transform.position = Vector3.MoveTowards(targetObject.transform.position, transform.position, telekinesisSpeed);
        }
        // MOVE OBJECT TO TARGET POSITION
        targetObject.transform.position = transform.position;
        // TELL OBJECT IT IS BEING HELD
        targetObject.GetComponent<EquippableItemScript>().isTelekinesised = true;
        // TELL PLAYER OBJECT THEY ARE HOLDING ITEM
        _playerState.IsHoldingPhysicsObject(true, targetObject);
    }

    public void HoldItem(GameObject targetObject)
    {
        targetObject.transform.localPosition = Vector3.zero;
        if (itemPickupInputPressed) StartCoroutine(DropItem(_playerState.heldPhysicsObject));
    }

    public IEnumerator DropItem(GameObject targetObject)
    {
        _playerHandRight.PlayItemPickupSound();
        inputStale = true;
        // HANDLE COLLIDERS AND RIGID BODIES
        targetObject.GetComponent<EquippableItemScript>().DropPhysicsObject();
        GetComponent<Collider>().enabled = false;
        // TELL PLAYER OBJECT THEY ARE NOT HOLDING ITEM
        _playerState.IsHoldingPhysicsObject(false, null);
        yield return null;
    }
}