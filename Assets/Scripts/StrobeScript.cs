using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrobeScript : MonoBehaviour
{
    [Range(0.1f, 50)] public float strobeFrequency;
    [Range(0.1f, 500)] public float intensityMin;
    [Range(0.1f, 500)] public float intensityMax;
    Light strobeLight;
    float intensityPhaseShift;
    float intensityAmplitude;
    float intensityAverage;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        strobeLight = GetComponent<Light>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        intensityPhaseShift = Random.Range(0, 1);
        intensityAmplitude = (intensityMax - intensityMin) / 2;
        intensityAverage = (intensityMax + intensityMin) / 2;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //strobeLight.range = Mathf.Clamp((player.transform.position - transform.position).magnitude / 100, 2, 50);
        intensityAmplitude = (intensityMax - intensityMin) / 2;
        intensityAverage = (intensityMax + intensityMin) / 2;
        strobeLight.intensity = intensityAverage + intensityAmplitude * Mathf.Sin(strobeFrequency * (Time.time - intensityPhaseShift));
    }
}
