using System.Collections;
using UnityEngine;

public class BridgeScript : RyanBehaviour
{
    public AudioSource audioSource;
    public AudioClip slamWithReverbSound;
    public GameObject[] bridgeSteps;
    public GameObject KOZ;
    public GameObject stairwayMaker;
    public Collider KOZCollider;
    public Vector3[] stepPositionDefault;
    public GameObject stepDust;
    public LayerMask groundLayer;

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
        audioSource = GetComponent<AudioSource>();
        slamWithReverbSound = Resources.Load<AudioClip>("Sounds/slamWithReverbSound");
        KOZ = RyanMethod.FindGameObjectWithString(transform, "KOZ");
        if (KOZ != null)  KOZCollider = KOZ.GetComponent<Collider>();
        stairwayMaker = RyanMethod.FindGameObjectWithString(transform, "StairwayMaker");
        MoveStepsOffScreen();
        stepDust = RyanMethod.FindGameObjectWithString(transform, "StepDust");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.O)) MoveStepsOffScreen();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DeployBridge()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning("BridgeScript: DeployBridge()");
        audioSource.pitch = 0.25f;
        StartCoroutine(DeployBridgeCoroutine(15));/////
        //if (transform.GetChild(0).name == "StairwayMaker")
    }

    IEnumerator DeployBridgeCoroutine(int framesPerStep)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"BridgeScript: DeployBridgeCoroutine({framesPerStep})");
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject currentStep = transform.GetChild(i).gameObject;
            if (currentStep != null && currentStep.layer == 6)
            {
                GameObject stepKOZ = null;
                if (currentStep.transform.childCount > 0) stepKOZ = (currentStep.transform.GetChild(0).gameObject.name == "StepKOZ") ? currentStep.transform.GetChild(0).gameObject : null;
                if (stepKOZ != null) stepKOZ.SetActive(false);
                Vector3 initialPosition = currentStep.transform.localPosition;
                Vector3 targetPosition = stepPositionDefault[i];
                float distanceToTravel = Mathf.Abs(stepPositionDefault[i].y - currentStep.transform.localPosition.y);
                float distancePerFrame = distanceToTravel / (float)framesPerStep;
                _task.MoveObjectToPosition(currentStep, transform.position + targetPosition, framesPerStep);
                while ((targetPosition - currentStep.transform.localPosition).magnitude >= (targetPosition - initialPosition).magnitude / 2) yield return new WaitForEndOfFrame();
                audioSource.PlayOneShot(slamWithReverbSound);
                while ((targetPosition - currentStep.transform.localPosition).magnitude >= 0.01f) yield return new WaitForEndOfFrame();
                CreateDustOnStep(currentStep);
            }
        }
        if (KOZCollider != null) KOZCollider.enabled = false;
    }

    public void MoveStepsOffScreen()
    {
        bridgeSteps = new GameObject[transform.childCount];
        stepPositionDefault = new Vector3[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            bridgeSteps[i] = transform.GetChild(i).gameObject;
            if (bridgeSteps[i] == KOZ || bridgeSteps[i] == stairwayMaker) bridgeSteps[i] = null;
            if (bridgeSteps[i] != null)
            {
                stepPositionDefault[i] = bridgeSteps[i].transform.localPosition;
                bridgeSteps[i].transform.position -= Vector3.up * 25;
            }
        }
    }

    public void CreateDustOnStep(GameObject stepForDust)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"BridgeScript: CreateDustOnStep({stepForDust})");
        Instantiate(stepDust, stepForDust.transform.position, transform.rotation, stepForDust.transform);
    }
}