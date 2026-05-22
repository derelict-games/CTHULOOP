using UnityEngine;

public class FaceTowardCthulhuScript : RyanBehaviour
{
    void Awake()
    {
        base.FindAllTheThings();
    }

    void Update()
    {
        transform.LookAt(cthulhuHeadObject.transform);
    }
}
