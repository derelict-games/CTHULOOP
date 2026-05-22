using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CursorScript : RyanBehaviour
{
    public Vector2 cursorPositionResolutionDependent;
    public Vector2 cursorPositionResolutionIndependent;
    public AudioSource cursorAudioSource;
    public AudioClip cursorClickSound;
    public bool mouseFree;
    public bool mouseConfined;
    public bool mouseLocked;
    public bool mouseVisible;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        //cursorAudioSource = GetComponent<AudioSource>();
        //cursorClickSound = Resources.Load("Sounds/cursorClickSound");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        cursorPositionResolutionDependent.x = Input.mousePosition.x - Screen.width / 2;
        cursorPositionResolutionDependent.y = Input.mousePosition.y - Screen.height / 2;
        cursorPositionResolutionIndependent.x = cursorPositionResolutionDependent.x / Screen.width;
        cursorPositionResolutionIndependent.y = cursorPositionResolutionDependent.y / Screen.height;
        if (_dev != null) if (_dev.disableMouseInput) return;
        if (_gameState != null) if(_gameState.isInMainMenu)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) FreeTheCursor();
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) ConfineTheCursor();
        }
        else
        {
            if (_gameState.isPaused)
            {
                FreeTheCursor();
            }
            else LockTheCursor();
        }
        ControlCursorVisibility();
        mouseFree = (Cursor.lockState == CursorLockMode.None);
        mouseConfined = (Cursor.lockState == CursorLockMode.Confined);
        mouseLocked = (Cursor.lockState == CursorLockMode.Locked);
        mouseVisible = (Cursor.visible);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void FreeTheCursor()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void ConfineTheCursor()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void LockTheCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ControlCursorVisibility()
    {
        if (_input == null || _menu == null) return;
        Cursor.visible = (!_input.GamepadUsed() && !(Cursor.lockState == CursorLockMode.Locked) && _menu.canButtons) ? true : false;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void PlayMouseClickSound()
    {
        //cursorAudioSource.PlayOneShot(cursorClickSound);
    }
}