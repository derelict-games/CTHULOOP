using System.Collections;
using UnityEngine;

public class Flashlight : RyanBehaviour
{
    #region FLASHLIGHT OBJECTS
    [Header("FLASHLIGHT OBJECTS")]
    public Light flashlightBeamInner;
    public Light flashlightBeamOuter;
    //GameObject playerObject;
    GameObject textPrompt;
    #endregion

    #region FLASHLIGHT AUDIO
    [Header("FLASHLIGHT AUDIO")]
    public AudioSource flashlightAudioSource;
    public AudioClip flashlightClickAudioClip;
    #endregion

    #region FLASHLIGHT POWER
    [Header("FLASHLIGHT POWER")]
    public bool startPoweredOn;
    [Range(2, 10)] public int flashlightPowerOnFlickerMax;
    [Range(2, 10)] public int flashlightPowerOffFlickerMax;
    //[Range(1, 120)] public int secondsUntilPowerOutageMin;
    //[Range(1, 120)] public int secondsUntilPowerOutageMax;
    //public float timeUntilPowerOutage;
    #endregion

    #region FLASHLIGHT STATES
    [Header("FLASHLIGHT STATES")]
    public bool flashlightPowerInput;
    public bool flashlightPoweredOn;
    public bool flashlightPoweringOn;
    public bool flashlightPoweringOff;
    #endregion

    private string flashlightPowerPrompt;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        //timeUntilPowerOutage = Random.Range(secondsUntilPowerOutageMin, secondsUntilPowerOutageMax);
        FlashlightPower(startPoweredOn);
        CheckIfPoweredOn();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_input.AnalogStickButtonRightInputPressed()) StartCoroutine(FlashlightPowerInput());
        //CalculateFlashlightRandomPowerOutage();
        //FlashlightPowerPrompt();
    }

    void CheckIfPoweredOn()
    {
        flashlightPoweredOn = (flashlightBeamInner.enabled && flashlightBeamOuter.enabled);
    }

    IEnumerator FlashlightPowerInput()
    {
        flashlightAudioSource.PlayOneShot(flashlightClickAudioClip);
        CheckIfPoweredOn();
        if (!flashlightPoweredOn)
        {
            flashlightPoweringOn = true;
            int flickerCount = Random.Range(1, flashlightPowerOnFlickerMax); //select a random amount of times to flicker flashlight
            for (int i = 0; i < flickerCount * 2 - 1; i++)
            {
                FlashlightPower(!flashlightPoweredOn);
                yield return new WaitForSeconds(0.0625f);
            }
            FlashlightPower(true); //ensure flashlight is on when flickers are finished
        }
        else FlashlightPower(false); //if flashlight is on, turn it off immediately
        //RESET RANDOM POWER OUTAGE TIME
        //if (flashlightPoweredOn) timeUntilPowerOutage = Random.Range(timeUntilPowerOutage, secondsUntilPowerOutageMax);
        flashlightPoweringOn = false;
    }

    //IEnumerator ExecuteFlashlightRandomPowerOutage()
    //{
    //    flashlightPoweringOff = true;
    //    //RESET RANDOM POWER OUTAGE TIME
    //    if (flashlightPoweredOn) timeUntilPowerOutage = Random.Range(secondsUntilPowerOutageMin, secondsUntilPowerOutageMax);
    //    int flickerCount = Random.Range(2, flashlightPowerOffFlickerMax); //select a random amount of times to flicker flashlight
    //    for (int i = 0; i < flickerCount * 2 - 1; i++)
    //    {
    //        FlashlightPower(!flashlightPoweredOn);
    //        if (_input.flashlightPowerInput) StopCoroutine(ExecuteFlashlightRandomPowerOutage()); //allow player to cut off power outage prematurely
    //        yield return new WaitForSeconds(0.0625f);
    //    }
    //    FlashlightPower(false); //ensure flashlight is off when flickers are finished
    //    flashlightPoweringOff = false;
    //}

    //private void CalculateFlashlightRandomPowerOutage()
    //{
    //    if (flashlightPoweredOn && !flashlightPoweringOff) timeUntilPowerOutage -= Time.deltaTime;
    //    if (timeUntilPowerOutage < 0) StartCoroutine(ExecuteFlashlightRandomPowerOutage());
    //}

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    private void FlashlightPower(bool value)
    {
        flashlightBeamInner.enabled = value;
        flashlightBeamOuter.enabled = value;
        flashlightPoweredOn = value;
    }
}