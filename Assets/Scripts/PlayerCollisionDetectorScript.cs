using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class PlayerCollisionDetectorScript : RyanBehaviour
{
    Collider playerCollider;
    public bool[] collisions;
    bool collisionN;
    bool collisionNW;
    bool collisionW;
    bool collisionSW;
    bool collisionS;
    bool collisionSE;
    bool collisionE;
    bool collisionNE;
    public Vector3[] nodes;
    Vector3 nodeN;
    Vector3 nodeNW;
    Vector3 nodeW;
    Vector3 nodeSW;
    Vector3 nodeS;
    Vector3 nodeSE;
    Vector3 nodeE;
    Vector3 nodeNE;
    float radius = 0.5f;
    Vector3 nodeOrigin;
    Collider innerCollider;
    public bool innerColliderCollision;
    public bool innerColliderCollisionStale;
    public LayerMask collisionLayers;
    public float innerSphereRadius = 0.55f;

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
        playerCollider = GetComponent<Collider>();
        collisions = new bool[] { collisionN, collisionNW, collisionW, collisionSW, collisionS, collisionSE, collisionE, collisionNE };
        innerCollider = RyanMethod.GetComponentFromGameObject<Collider>(RyanMethod.FindGameObjectWithString("PlayerBodyInner"));
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        nodeOrigin = playerObject.transform.position + Vector3.up;
        DefineNodes();
    }

    void DefineNodes()
    {
        nodeN = playerObject.transform.forward;
        nodeS = -playerObject.transform.forward;
        nodeE = playerObject.transform.right;
        nodeW = -playerObject.transform.right;
        nodeNW = (nodeN + nodeW).normalized;
        nodeNE = (nodeN + nodeE).normalized;
        nodeSW = (nodeS + nodeW).normalized;
        nodeSE = (nodeS + nodeE).normalized;
        nodes = new Vector3[] { nodeN, nodeNW, nodeW, nodeSW, nodeS, nodeSE, nodeE, nodeNE };
        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i] *= radius;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void LateUpdate()
    {
        innerColliderCollisionStale = false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        if (_playerState.isMoving) GetCollisionsInnerSphere();
        //if (_playerState.isMoving) GetCollisionsNodes();
    }

    public void GetCollisionsInnerSphere()
    {
        innerColliderCollision = false;
        Collider[] foundcolliders = Physics.OverlapSphere(playerObject.transform.position + Vector3.up, innerSphereRadius, collisionLayers);
        if (foundcolliders.Length > 1)
        {
            foreach (Collider collider in foundcolliders)
            {
                if (!collider.isTrigger)
                {
                    //Debug.Log(collider.gameObject + ": " + collider.gameObject.tag);
                    innerColliderCollision = true;
                }
            }
        }
    }

    public void GetCollisionsNodes()
    {
        for (int i = 0; i < nodes.Length; i++)
        {
            // REMOVE ANY PREVIOUS TARGETS
            Collider externalCollider = null;
            if (Physics.Raycast(new Ray(nodeOrigin, nodes[i]), out RaycastHit hit, radius * 0.95f))
            {
                // GET COLLIDER OF THING POINTED AT
                externalCollider = hit.collider;
                if (!externalCollider.isTrigger) collisions[i] = true;
            }
            else collisions[i] = false;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        //for (int i = 0; i < nodes.Length; i++)
        //{
        //    Gizmos.DrawSphere(nodeOrigin + nodes[i], 0.1f);
        //}
        //Gizmos.DrawSphere(playerObject.transform.position + Vector3.up, innerSphereRadius);
        //Debug.Log("drawing sphere");
    }
}