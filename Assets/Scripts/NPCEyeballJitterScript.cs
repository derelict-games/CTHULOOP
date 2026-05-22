using UnityEngine;

public class NPCEyeballJitterScript : RyanBehaviour
{
    #region JITTER
    [Header("JITTER")]
    public bool doJitter;
    [Range(0, 1f)] public float jitterRadius = 0.025f;
    [Range(0, 600)] public int framesPerJitterTarget = 120;
    int framesOnCurrentJitterTarget;
    Vector3 jitterTargetLocalPosition;
    GameObject jitterRandomPositionTarget;
    GameObject jitterLookTarget;
    bool jitterTargetSet;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        FindStuff();
    }

    void FindStuff()
    {
        jitterRandomPositionTarget = RyanMethod.FindGameObjectWithString("EyeballJitterRandomPositionTarget");
        jitterLookTarget = RyanMethod.FindGameObjectWithString("EyeballJitterLookTarget");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (doJitter) MoveEyeballJitterTarget();
        else
        {
            jitterRandomPositionTarget.transform.localPosition = Vector3.zero;
            jitterLookTarget.transform.localPosition = Vector3.zero;
        }
    }

    void MoveEyeballJitterTarget()
    {
        if (!jitterTargetSet)
        {
            // CENTER JITTER TARGET ON PLAYER HEAD
            jitterRandomPositionTarget.transform.localPosition = Vector3.zero;
            // FIND A RANDOM SPOT FOR THE NPC EYES TO LOOK NEXT
            jitterTargetLocalPosition = Random.insideUnitSphere;
            jitterTargetLocalPosition = new Vector3(jitterTargetLocalPosition.x, jitterTargetLocalPosition.y, 0);
            jitterTargetLocalPosition = jitterTargetLocalPosition.normalized;
            jitterTargetLocalPosition *= jitterRadius;
            // PLACE JITTER TARGET IN ITS NEW POSITION
            jitterRandomPositionTarget.transform.localPosition = jitterTargetLocalPosition;
            // UPDATE STATE
            jitterTargetSet = true;
        }
        if (jitterTargetSet)
        {
            // LERP LOOK TARGET TO POSITION
            jitterLookTarget.transform.position = Vector3.Lerp(jitterLookTarget.transform.position, jitterRandomPositionTarget.transform.position, jitterRadius / 10);
            // COUNT DOWN FRAMES UNTIL IT IS TIME FOR A NEW JITTER TARGET
            framesOnCurrentJitterTarget++;
            if (framesOnCurrentJitterTarget >= framesPerJitterTarget)
            {
                framesOnCurrentJitterTarget = 0;
                jitterTargetSet = false;
            }
        }
    }
}