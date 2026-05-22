using UnityEngine;

public class ArmillarySphereScript : RyanBehaviour
{
    public GameObject[] armillaryRings;
    public int armillaryRingCount;
    public bool spinToHomeTrigger;
    public Light armillarySphereLight;
    public StrobeScript _strobe;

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
        if (armillaryRingCount == 0) armillaryRingCount = 6;
        armillaryRings = new GameObject[armillaryRingCount];
        for (int i = 0; i < armillaryRingCount; i++)
        {
            armillaryRings[i] = transform.GetChild(i).gameObject;
        }
        armillarySphereLight = transform.Find("ArmillarySphereLight").GetComponent<Light>();
        _strobe = armillarySphereLight.gameObject.GetComponent<StrobeScript>();
        //KOZObject = RyanMethod.FindGameObjectWithString(transform, "KOZ");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (spinToHomeTrigger) SpinRingsToHome(0.125f);
    }

    public void SpinRingsToHome(float spinSpeed)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ArmillarySphereScript: SpinRingToHome()");
        foreach (GameObject armillaryRing in armillaryRings) SpinRingToHome(armillaryRing, spinSpeed);
    }

    public void SpinRingToHome(GameObject armillaryRing, float spinSpeed)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ArmillarySphereScript: SpinRingsToHome({ring})");
        spinToHomeTrigger = false;
        StartCoroutine(armillaryRing.GetComponent<FloatAndSpinScript>().SpinToHomeCoroutine(spinSpeed));
    }

    public void MakeRingsResumeSpinning()
    {
        foreach (GameObject armillaryRing in armillaryRings)
        {
            if (armillaryRing.TryGetComponent<FloatAndSpinScript>(out FloatAndSpinScript _spin) && armillaryRing.transform.GetSiblingIndex() != 0) _spin.ResumeSpinning();
        }
    }
}