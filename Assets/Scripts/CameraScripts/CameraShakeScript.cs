using System.Collections;
using UnityEditor;
using UnityEngine;

public class CameraShakeScript : RyanBehaviour
{
    public AnimationCurve cameraShakeCurve;
    Quaternion startLocalRotation;
    public bool cameraShaking;
    public GameObject cameraNominalPositionObject;
    public Transform cameraShakeTransform;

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
        startLocalRotation = transform.localRotation;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //if (!_camera.cameraSnapping && !_camera.cameraSnapped && !cameraShaking) SetCameraShakerToOriginalRotation();////////////////this is messing us up, yo
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void StopCameraShake() // THIS IS NEEDED TO RETURN CAMERA BACK TO STARTING POSITION AFTER A CONTINUOUS SHAKE
    {
        StopAllCoroutines();
        SetCameraShakerToOriginalRotation();
    }

    public void CameraShakeInstantaneous(float shakeStrength, float shakeDuration)
    {
        
        //StopCoroutine(CameraShakeCoroutineInstantaneous(0, 0));
        StartCoroutine(CameraShakeCoroutineInstantaneous(shakeStrength, shakeDuration));
    }

    public IEnumerator CameraShakeCoroutineInstantaneous(float shakeStrength, float shakeDuration)
    {
        cameraShaking = true;
        float elapsedTime = 0;
        // DO THE SHAKE
        while (elapsedTime < shakeDuration)
        {
            float shakeCurveProgress = cameraShakeCurve.Evaluate(elapsedTime / shakeDuration);
            cameraShakeTransform.localRotation = Quaternion.Euler(startLocalRotation.eulerAngles + Random.insideUnitSphere * shakeCurveProgress * shakeStrength);
            yield return new WaitForEndOfFrame();
            elapsedTime += Time.deltaTime;
        }
        // RETURN CAMERA SHAKER TO ORIGINAL LOCAL POSITION
        SetCameraShakerToOriginalRotation();
    }

    public void CameraShakeContinuous(float shakeStrength)
    {
        StopCoroutine(CameraShakeCoroutineInstantaneous(0, 0));
        CameraShakeCoroutineContinuous(shakeStrength);
    }

    public void CameraShakeCoroutineContinuous(float shakeStrength)
    {
        //Debug.Log("camera shaking: " + shakeStrength);
        cameraShaking = true;
        // DO THE SHAKE
        cameraShakeTransform.localRotation = Quaternion.Euler(startLocalRotation.eulerAngles + Random.insideUnitSphere * shakeStrength);
    }

    public void SetCameraShakerToOriginalRotation()
    {
        cameraShakeTransform.localRotation = startLocalRotation;
    }

    //IEnumerator HardLanding()
    //{
    //    _cameraShake.shakeDuration  = _cameraShake.hardLandShakeDuration;
    //    _cameraShake.shakeAmplitude = _cameraShake.hardLandShakeAmplitude;
    //    _cameraShake.screenShakeTrigger = true;
    //    yield return null;
    //}
}