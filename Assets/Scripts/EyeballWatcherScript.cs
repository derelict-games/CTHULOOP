using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static SpawnScript;

public class EyeballWatcherScript : RyanBehaviour
{
    public GameObject[] eyeballWatcherObjectArray;
    public Light[] eyeballWatcherLightArray;
    public bool[] eyeballWatcherActive;
    float[] scaleFactor;
    [Range(0, 100)] public float eyeballLightIntensityOverride;
    [Range(0, 100)] public float eyeballLightIntensityCurrent;
    [Range(0, 180)] public float eyeballLightSpotAngle; // 90
    //[Range(0, 180)] public float eyeballLightSpotAngleInner; // 0-60
    [Range(0, 1000)] public float eyeballLightRange; // 1000
    //[Range(0, 1000)] public float eyeballLightRangeScalar;
    public int eyeballWatcherActiveCount;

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
        eyeballWatcherObjectArray = new GameObject[transform.childCount];
        eyeballWatcherLightArray = new Light[transform.childCount];
        eyeballWatcherActive = new bool[transform.childCount];
        scaleFactor = new float[transform.childCount];
        for (int i = 0; i < eyeballWatcherObjectArray.Length; i++)
        {
            eyeballWatcherObjectArray[i] = transform.GetChild(i).gameObject;
            eyeballWatcherLightArray[i] = eyeballWatcherObjectArray[i].transform.Find("EyeballSpotlight").GetComponent<Light>();
            scaleFactor[i] = Mathf.Sqrt(eyeballWatcherObjectArray[i].transform.localScale.x / 1000);
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        HandleEyeballWatcherProgression();
        ShowEyeballWatchers();
    }

    void HandleEyeballWatcherProgression()
    {
        switch (_spawn.checkpointCurrent)
        {
            case (Checkpoint.Dream1End):
                {
                    eyeballWatcherActiveCount = 0;
                    eyeballLightIntensityCurrent = 0;
                    break;
                }
            case (Checkpoint.Dream2End):
                {
                    eyeballWatcherActiveCount = 1;
                    eyeballLightIntensityCurrent = 1;
                    break;
                }
            case (Checkpoint.Dream3End):
                {
                    eyeballWatcherActiveCount = 4;
                    eyeballLightIntensityCurrent = 2f;
                    break;
                }
            case (Checkpoint.Dream4End):
                {
                    eyeballWatcherActiveCount = 8;
                    eyeballLightIntensityCurrent = 3.75f;
                    break;
                }
            case (Checkpoint.Dream5End):
                {
                    eyeballWatcherActiveCount = 12;
                    eyeballLightIntensityCurrent = 5f;
                    break;
                }
            case (Checkpoint.Loop6):
                {
                    eyeballWatcherActiveCount = 19;
                    eyeballLightIntensityCurrent = 7.5f;
                    break;
                }
            case (Checkpoint.Dream6End):
                {
                    eyeballWatcherActiveCount = 19;
                    eyeballLightIntensityCurrent = 10;
                    break;
                }
            case (Checkpoint.Loop6End):
                {
                    eyeballWatcherActiveCount = 19;
                    eyeballLightIntensityCurrent = 11;
                    break;
                    }
            case (Checkpoint.LoopFinal):
                {
                    eyeballWatcherActiveCount = 19;
                    eyeballLightIntensityCurrent = 12;
                    break;
                }
            case (Checkpoint.GameEnd):
                {
                    eyeballWatcherActiveCount = 19;
                    eyeballLightIntensityCurrent = 12;
                    break;
                }
            default: break;
        }
    }

    void ShowEyeballWatchers()
    {
        for (int i = 0; i < eyeballWatcherObjectArray.Length; i++)
        {
            if (i <= eyeballWatcherActiveCount - 1) eyeballWatcherActive[i] = true;
            eyeballWatcherObjectArray[i].SetActive(eyeballWatcherActive[i]);
            //eyeballLightIntensityOverride *= eyeballLightIntensityScalar;
            //eyeballWatcherLightArray[i].intensity = eyeballLightIntensityOverride;
            //

            if (eyeballLightIntensityOverride == 0) eyeballWatcherLightArray[i].intensity = eyeballLightIntensityCurrent / scaleFactor[i];
            else eyeballWatcherLightArray[i].intensity = eyeballLightIntensityOverride;
            //
            //
            //eyeballWatcherLightArray[i].intensity = eyeballLightIntensityUnadjusted * Mathf.Pow(eyeballWatcherObjectArray[i].transform.localScale.x / 2000, 5);
            //
            //
            eyeballWatcherLightArray[i].range = eyeballLightRange;
            //eyeballWatcherLightArray[i].innerSpotAngle = eyeballLightSpotAngleInner;
            eyeballWatcherLightArray[i].spotAngle = eyeballLightSpotAngle;
            //
            //1500 - 75
            //5500 - 350
            //
            //
            //
            //
        }
    }
}