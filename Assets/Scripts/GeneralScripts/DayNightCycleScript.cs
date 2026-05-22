using UnityEngine;

public class DayNightCycleScript : MonoBehaviour
{
    [Range(0, 1)] public float lightSpeed;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FixedUpdate()
    {
        transform.rotation = transform.rotation * Quaternion.Euler(0, lightSpeed, 0);
    }
}