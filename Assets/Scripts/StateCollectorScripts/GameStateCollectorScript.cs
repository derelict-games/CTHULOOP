using UnityEngine;

public class GameStateCollectorScript : RyanBehaviour
{
    #region MOUSE STATUS
    [Header("MOUSE STATUS")]
    public bool isCursorVisible;
    public bool isCursorFree;
    public bool isCursorConfinedToScreen;
    public bool isCursorLocked;
    #endregion

    #region CURRENT VALUES
    [Header("CURRENT VALUES")]
    public bool isInMainMenu;
    public bool isPaused;
    public bool canPause;
    public bool canPauseBlock;
    public bool canInput = true;
    public bool isGameIntro;
    public bool isGameEnding;
    public bool isRadialMenu;
    public bool wasRadialMenu;
    public bool isCutscene;
    public bool isGameOver;
    public bool canRespawn = true;
    public bool isRespawning;
    public bool isJumpScareOnScreen;
    #endregion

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
        _screenEffects = RyanMethod.GetComponentFromGameObject<ScreenEffectsScript>(RyanMethod.FindGameObjectWithString("SCREEN EFFECTS"));
        //if (!isInMainMenu) _pause = RyanMethod.GetComponentFromGameObject<PauseScript>(RyanMethod.FindGameObjectWithString("PAUSE"));
        if (!isInMainMenu) _pause = RyanMethod.GetComponentFromGameObject<PauseScript>(RyanMethod.FindGameObjectWithString("MENU"));
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        //CanInput(true);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void CanInput(bool value)
    {
        if (isPaused || /*isGameEnding ||*/ isGameIntro || (!isInMainMenu && _pause.framesSincePaused < Time.deltaTime * 5)) canInput = false;/// will this mess up the menus?
        else canInput = value;
    }

    public bool CanPause()
    {
        if (isGameEnding || isGameIntro || isInMainMenu || _screenEffects.isFading || _dialogueDisplay.isShowingDialogue || _pause.framesSincePaused < 2 || isCutscene || canPauseBlock) canPause = false;
        else canPause = true;
        return canPause;
    }

    public void CanPauseBlock(bool value)
    {
        canPauseBlock = value;
    }

    public void IsPaused(bool value)
    {
        isPaused = value;
    }

    public bool CursorFree()
    {
        isCursorFree = (Cursor.lockState == CursorLockMode.None);
        return isCursorFree;
    }

    public bool CursorConfined()
    {
        isCursorConfinedToScreen = (Cursor.lockState == CursorLockMode.Confined);
        return isCursorConfinedToScreen;
    }

    public bool CursorLocked()
    {
        isCursorLocked = (Cursor.lockState == CursorLockMode.Locked);
        return isCursorLocked;
    }

    public bool CursorVisible()
    {
        isCursorVisible = (Cursor.visible == true);
        return isCursorVisible;
    }

    public bool IsRadialMenu()
    {
        return isRadialMenu;
    }

    public void IsRadialMenu(bool value)
    {
        isRadialMenu = value;
    }

    public bool CanRespawn()
    {
        if (isCutscene) canRespawn = false;
        return canRespawn;
    }

    public void CanRespawn(bool value)
    {
        canRespawn = value;
    }

    public bool IsRespawning()
    {
        return isRespawning;
    }

    public void IsRespawning(bool value)
    {
        isRespawning = value;
    }

    public void IsGameOver(bool value)
    {
        isGameOver = value;
    }

    public bool IsCutscene()
    {
        return isCutscene;
    }

    public bool IsCutscene(bool value)
    {
        isCutscene = value;
        return isCutscene;
    }

    public bool IsJumpScareOnScreen()
    {
        return isJumpScareOnScreen;
    }

    public bool IsJumpScareOnScreen(bool value)
    {
        isJumpScareOnScreen = value;
        return isJumpScareOnScreen;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void DebugLog(string s, bool b)
    {
        if (b == true) Debug.Log($"{s} = {b}");
    }
}