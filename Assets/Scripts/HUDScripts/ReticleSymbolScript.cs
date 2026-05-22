using UnityEngine;
using UnityEngine.UI;
using static CameraControllerScript;

public class ReticleSymbolScript : RyanBehaviour
{
    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject reticlePrimaryObject;
    GameObject reticleSecondaryObject;
    #endregion

    #region SPRITES
    [Header("SPRITES")]
    public Sprite indicator2DImageDotSprite;
    public Sprite indicator2DImageRingSprite;
    public Sprite indicator2DImageInteractSprite;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool reticleDotShown;
    public bool reticleRingShown;
    public bool reticleInteractSymbolShown;
    #endregion

    Image reticlePrimaryImage;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
    }

    void FindStuff()
    {
        reticlePrimaryObject = GameObject.Find("ReticlePrimary");
        reticleSecondaryObject = GameObject.Find("ReticleSecondary");
        reticlePrimaryImage = reticlePrimaryObject.GetComponent<Image>();
        indicator2DImageDotSprite = Resources.Load<Sprite>("Images/ReticleImages/DotReticleImage");
        indicator2DImageRingSprite = Resources.Load<Sprite>("Images/ReticleImages/WhiteRingImage");
        indicator2DImageInteractSprite = Resources.Load<Sprite>("Images/ReticleImages/InteractReticleImage");
        //gamePadIndexStale = _input.gamePadIndex;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_camera.cameraMode is CameraControllerScript.CameraMode.FirstPerson || _camera.cameraMode is CameraMode.ThirdPerson && _camera.cameraSubMode is CameraSubMode.Limited)
        {
            // IF PLAYER IS LOOKING AT AN OBJECT RIGHT IN FRONT OF THEM, SHOW INTERACT SYMBOL AND HIDE ALL ELSE
            if (_playerState.isLookingAtInteractableObject && !_gameState.isGameOver && !_madness.goneLoopy)
            {
                reticleDotShown = false;
                reticleRingShown = false;
                reticleInteractSymbolShown = true;
            }
            else reticleInteractSymbolShown = false;
            // SHOW CENTER DOT
            if (!_playerState.isLookingAtInteractableObject && !_gameState.isPaused && !_dialogueDisplay.isShowingDialogue && !_gameState.isInMainMenu && !_gameState.isGameOver && !_madness.goneLoopy && !_gameState.isRespawning && !_gameState.isCutscene && !_gameState.isGameIntro)
            {
                reticleDotShown = true;
            }
            else reticleDotShown = false;
            // SHOW RING
            // ^^^not implemented until needed
            UpdateReticle();
        }
        else ShowReticle(false);
    }

    void UpdateReticle()
    {
        ShowReticle(true);
        reticlePrimaryImage.enabled = (reticleDotShown || reticleRingShown || reticleInteractSymbolShown);
        if (reticleDotShown) reticlePrimaryImage.sprite = indicator2DImageDotSprite;
        if (reticleRingShown) reticlePrimaryImage.sprite = indicator2DImageRingSprite;
        if (reticleInteractSymbolShown) reticlePrimaryImage.sprite = indicator2DImageInteractSprite;
        //gamePadIndexStale = _input.gamePadIndex;
    }

    void ShowReticle(bool value)
    {
        reticlePrimaryImage.enabled = value;
    }
}