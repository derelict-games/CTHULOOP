using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatAndSpinScript : MonoBehaviour
{
    #region AMPLITUDE
    [Header("AMPLITUDE")]
    [Range(0, 5f)] public float floatAmplitudeXMin;
    [Range(0, 5f)] public float floatAmplitudeXMax;
    public float floatXAmplitude;
    [Range(0, 5f)] public float floatAmplitudeYMin;
    [Range(0, 5f)] public float floatAmplitudeYMax;
    public float floatYAmplitude;
    [Range(0, 5f)] public float floatAmplitudeZMin;
    [Range(0, 5f)] public float floatAmplitudeZMax;
    public float floatZAmplitude;
    #endregion

    #region FREQUENCY
    [Header("FREQUENCY")]
    [Range(0, 1)] public float floatFrequencyMin;
    [Range(0, 2)] public float floatFrequencyMax;
    public float floatFrequency;
    #endregion

    #region SPIN SPEED
    [Header("SPIN SPEED")]
    [Range(0, 100)] public float spinSpeedMin;
    [Range(0, 100)] public float spinSpeedMax;
    public float spinSpeed;
    public bool spinInRandomDirections;
    public bool spinX;
    public bool spinY;
    public bool spinZ;
    public bool spinToHome;
    #endregion

    float xPosition;
    float yPosition;
    float zPosition;
    public Vector3 initialLocalPosition;
    public Quaternion initialLocalRotation;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;
        floatXAmplitude = Mathf.Sign(Random.Range(-1, 1)) * Random.Range(floatAmplitudeXMin, floatAmplitudeXMax);
        floatYAmplitude = Mathf.Sign(Random.Range(-1, 1)) * Random.Range(floatAmplitudeYMin, floatAmplitudeYMax);
        floatZAmplitude = Mathf.Sign(Random.Range(-1, 1)) * Random.Range(floatAmplitudeZMin, floatAmplitudeZMax);
        floatFrequency = Random.Range(floatFrequencyMin, floatFrequencyMax);
        spinSpeed = Random.Range(spinSpeedMin, spinSpeedMax);
        if (spinInRandomDirections) spinSpeed *= Mathf.Sign(Random.Range(-1, 1));
    }

    void Update()
    {
        if (floatXAmplitude != 0 || floatYAmplitude != 0 || floatZAmplitude != 0) Float();
        if (!spinToHome) Spin();
        if (spinToHome) StartCoroutine(SpinToHomeCoroutine(0.125f));
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Float()
    {
        xPosition = floatXAmplitude * Mathf.Sin(floatFrequency * Time.time);
        yPosition = floatYAmplitude * Mathf.Sin(floatFrequency * Time.time);
        zPosition = floatZAmplitude * Mathf.Sin(floatFrequency * Time.time);
        transform.localPosition = initialLocalPosition + new Vector3(xPosition, yPosition, zPosition) * transform.localScale.y;
    }

    void Spin()
    {
        if (spinX) transform.RotateAround(transform.position, transform.right, spinSpeed * Time.deltaTime);
        if (spinY) transform.RotateAround(transform.position, transform.up, spinSpeed * Time.deltaTime);
        if (spinZ) transform.RotateAround(transform.position, transform.forward, spinSpeed * Time.deltaTime);
    }

    public IEnumerator SpinToHomeCoroutine(float spinSpeed)
    {
        spinX = false;
        spinY = false;
        spinZ = false;
        spinToHome = false;
        while (Quaternion.Angle(transform.localRotation, initialLocalRotation) >= 0.1f)
        {
            SpinTowardHome(spinSpeed);
            yield return new WaitForEndOfFrame();
        }
        transform.localRotation = initialLocalRotation;
    }

    void SpinTowardHome(float spinSpeed)
    {
        transform.localRotation = Quaternion.Slerp(transform.localRotation, initialLocalRotation, spinSpeed * Time.deltaTime);

    }

    public void ResumeSpinning()
    {
        spinX = true;
        spinY = true;
        spinZ = true;
    }
}