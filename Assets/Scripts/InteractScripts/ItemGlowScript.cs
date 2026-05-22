using UnityEngine;

public class ItemGlowScript : MonoBehaviour
{
    public bool isLookedAt;
    public bool wasLookedAt;
    public float timeSinceLookedAt;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        wasLookedAt = isLookedAt;
        if (!isLookedAt && !wasLookedAt) gameObject.SetActive(false);
        timeSinceLookedAt += Time.deltaTime;
        if (timeSinceLookedAt > Time.deltaTime) isLookedAt = false;
    }
}