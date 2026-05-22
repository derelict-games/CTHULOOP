using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContextualPromptScript : RyanBehaviour
{
    GameObject contextualPromptTextObject;
    TextMeshProUGUI contextualPromptTextText;
    [Range(0, 60)] public float framesForFadeIn = 30;
    [Range(0, 60)] public float framesForFadeOut = 20;
    [Range(0, 1)] public float strobeAmplitude = 0.025f;
    [Range(0, 10)] public float strobeFrequency = 2f;
    Image contextualPromptSymbolImage;
    GameObject contextualPromptSymbolObject;

    Vector3 imagePositionDefault;
    Vector3 imageScaleDefault;
    RectTransform rectTransform;

    #region STATES
    [Header("STATES")]
    public bool isShowingPrompt;
    public enum PromptStatus { FadingIn, FadedIn, FadingOut, FadedOut }
    [SerializeField] public PromptStatus promptStatus;
    #endregion

    public float targetAlpha;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        contextualPromptTextObject = transform.Find("ContextualPromptText").gameObject;
        contextualPromptTextText = contextualPromptTextObject.GetComponent<TextMeshProUGUI>();
        FindStuff();
        FadeOut(1);
    }

    void FindStuff()
    {
        contextualPromptSymbolObject = transform.Find("ContextualPromptSymbolObject").gameObject;
        contextualPromptSymbolImage = RyanMethod.GetComponentFromGameObject<Image>(contextualPromptSymbolObject);
        rectTransform = GetComponent<RectTransform>();
        imagePositionDefault = new Vector3(0, 50, 0);
        imageScaleDefault = transform.localScale;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        UpdateHUD();
        if (promptStatus is PromptStatus.FadingIn || promptStatus is PromptStatus.FadingOut) UpdatePromptState();
        if (targetAlpha == 1 && (promptStatus is not PromptStatus.FadedIn)) FadeIn(framesForFadeIn);
        if (targetAlpha == 0 && (promptStatus is not PromptStatus.FadedOut)) FadeOut(framesForFadeOut);
    }

    void FadeIn(float framesForFadeIn)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ContextualPromptScript: FadeIn()");
        promptStatus = PromptStatus.FadingIn;
        float alphaCurrent = contextualPromptSymbolImage.color.a + (1 / framesForFadeIn);
        alphaCurrent = Mathf.Clamp(alphaCurrent, 0, 1);
        _task.Fade(this.gameObject, alphaCurrent, 1);
    }

    void FadeOut(float framesForFadeOut)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"ContextualPromptScript: FadeOut()");
        promptStatus = PromptStatus.FadingOut;
        float alphaCurrent = contextualPromptSymbolImage.color.a - (1 / framesForFadeOut);
        alphaCurrent = Mathf.Clamp(alphaCurrent, 0, 1);
        _task.Fade(this.gameObject, alphaCurrent, 1);
    }

    void UpdateHUD()
    {
        if (_playerState.isLookingAtInteractableObject && !_gameState.isGameOver && !_madness.goneLoopy && !_gameState.isCutscene && !_dialogueDisplay.isShowingDialogue)
        {
            // SHOW PLAYER CONTROLS
            UpdatePosition(imagePositionDefault);
            UpdateScale(imageScaleDefault);
            UpdateText("INTERACT");
            UpdateSprite();
            targetAlpha = 1;
        }
        else if (_dialogueDisplay.isAtDialogueEnd)
        {
            // SHOW PLAYER CONTROLS
            UpdatePosition(new Vector3(0, -5, 0));
            UpdateScale(Vector3.one * 0.5f);
            UpdateText("");
            UpdateSprite();
            targetAlpha = 1;
        }
        else if (_gameState.isGameOver)
        {
            // SHOW PLAYER CONTROLS
            UpdatePosition(imagePositionDefault);
            UpdateScale(imageScaleDefault);
            UpdateText("RESPAWN");
            UpdateSprite();
            targetAlpha = 1;
        }
        else targetAlpha = 0;
    }

    void UpdatePosition(Vector3 rectTransformAnchoredPositionTarget)
    {
        rectTransform.anchoredPosition = rectTransformAnchoredPositionTarget;
    }

    void UpdateScale(Vector3 rectTransformLocalScaleTarget)
    {
        rectTransform.localScale = rectTransformLocalScaleTarget + Vector3.one * strobeAmplitude * Mathf.Sin(Time.time * strobeFrequency);
    }

    void UpdateText(string textToDisplay)
    {
        contextualPromptTextText.text = textToDisplay;
    }

    void UpdateSprite()
    {
        // TURN ON IMAGE & LABEL
        contextualPromptSymbolImage.enabled = true;
        contextualPromptTextText.enabled = true;
        // CHANGE SPRITE ACCORDING TO APPROPRIATE CONTROL SCHEME
        contextualPromptSymbolImage.sprite = _symbol.interactInputSprite;
    }

    void UpdatePromptState()
    {
        isShowingPrompt = (contextualPromptSymbolImage.color.a > 0 || contextualPromptTextText.color.a > 0);
        if (contextualPromptSymbolImage.color.a == 1) promptStatus = PromptStatus.FadedIn;
        if (!isShowingPrompt) promptStatus = PromptStatus.FadedOut;
    }
}