using UnityEngine;

public class LagAboutTransformScript : RyanBehaviour
{
    public Transform leaderTransform;
    [Range(0, 1)] public float lagLerpSpeed = 0.25f;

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
        transform.parent = null;
        if (playerHeadObject != null) leaderTransform = playerHeadObject.transform;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (leaderTransform == null) return;
        LagAboutTransform(leaderTransform, this.transform);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void LagAboutTransform(Transform leaderTransform, Transform followerTransform)
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, leaderTransform.transform.rotation, lagLerpSpeed * 60 * Time.deltaTime);
    }
}