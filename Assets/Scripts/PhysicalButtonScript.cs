using System.Collections;
using UnityEngine;

public class PhysicalButtonScript : MonoBehaviour
{
    InteractableItemScript _interact;
    bool buttonPressing;
    [Range(0, 1f)] public float buttonPressSpeed = 0.1f;
    AudioSource buttonAudioSource;
    AudioClip buttonPressSound;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _interact = GetComponent<InteractableItemScript>();
        buttonAudioSource = GetComponent<AudioSource>();
        buttonPressSound = Resources.Load("Sounds/buttonPressSound") as AudioClip;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
    void Update()
    {
        if (_interact.isInteracted && !buttonPressing)
        {
            StopAllCoroutines();
            StartCoroutine(ButtonPress(buttonPressSpeed));
        }
    }

    IEnumerator ButtonPress(float buttonPressSpeed)
    {
        // UPDATE STATE
        buttonPressing = true;
        // GET VALUES
        Vector3 buttonPositionUnpressed = transform.localPosition;
        Vector3 buttonPositionPressed = new Vector3(0.005f, transform.localPosition.y, transform.localPosition.z);
        // PLAY SOUND
        buttonAudioSource.Stop();
        buttonAudioSource.PlayOneShot(buttonPressSound);
        // ADJUST BUTTON PRESS SPEED
        buttonPressSpeed = Mathf.Pow(buttonPressSpeed, 2);
        // PRESS BUTTON
        while ((transform.localPosition - buttonPositionPressed).magnitude >= buttonPressSpeed)
        {
            yield return new WaitForEndOfFrame();
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, buttonPositionPressed, buttonPressSpeed * 60 * Time.deltaTime);
        }
        transform.localPosition = buttonPositionPressed;
        // UNPRESS BUTTON
        while ((transform.localPosition - buttonPositionUnpressed).magnitude >= buttonPressSpeed)
        {
            yield return new WaitForEndOfFrame();
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, buttonPositionUnpressed, buttonPressSpeed * 60 * Time.deltaTime);
        }
        transform.localPosition = buttonPositionUnpressed;
        // UPDATE STATE
        buttonPressing = false;
    }
}