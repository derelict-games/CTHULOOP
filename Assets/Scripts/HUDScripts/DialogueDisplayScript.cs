using System;
using System.Collections;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class DialogueDisplayScript : RyanBehaviour
{
    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject dialoguePanelObject;
    Image dialoguePanelImage;
    GameObject dialogueTextObject;
    TextMeshProUGUI dialogueText;
    GameObject speakerPanelObject;
    Image speakerPanelImage;
    GameObject speakerTextObject;
    TextMeshProUGUI speakerText;
    #endregion

    #region PARAMETERS
    [Header("PARAMETERS")]
    [Range(0, 1)] public float charactersPerFrame;
    #endregion

    #region STATES
    [Header("STATES")]
    public bool isShowingDialogue;
    public bool isAtDialogueEnd;
    public bool isTyping;
    public bool isSkippingDialogue;
    public bool isHurryingDialogue;
    public bool dialogueAdvanceInput;
    public bool isOnLastDialogueScreen;
    public string speakerCurrent;
    public string dialogueLineCurrent;
    public string dialogueDisplayingCurrent;
    public int dialogueSpeedCurrent = 1;
    public bool isFadingDialogue;
    #endregion

    #region FONTS
    [Header("FONTS")]
    public TMP_FontAsset[] fonts;
    public TMP_FontAsset dialogueFontCthulhu;
    public TMP_FontAsset dialogueFontDefault;
    public TMP_FontAsset dialogueFontCurrent;
    public TMP_FontAsset speakerFontDefault;
    public float fontSizeDefault = 50;
    public float fontSizeCthulhu = 120;
    public float fontSizeDialogueCurrent;
    public float fontSizeSpeakerCurrent;
    #endregion

    #region OTHER
    [Header("OTHER")]
    float dialoguePanelAlphaInitial;
    float speakerPanelAlphaInitial;
    [Range(0, 5)] public int hurryingDialogueMultiplier = 2;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        // FIND DIALOGUE OBJECTS
        dialoguePanelObject = transform.Find("DialoguePanel").gameObject;
        dialoguePanelImage = dialoguePanelObject.GetComponent<Image>();
        dialoguePanelAlphaInitial = dialoguePanelImage.color.a;
        dialogueTextObject = dialoguePanelObject.transform.Find("DialogueText").gameObject;
        dialogueText = dialogueTextObject.GetComponent<TextMeshProUGUI>();
        // FIND SPEAKER OBJECTS
        speakerPanelObject = dialoguePanelObject.transform.Find("SpeakerPanel").gameObject;
        speakerPanelImage = speakerPanelObject.GetComponent<Image>();
        speakerPanelAlphaInitial = speakerPanelImage.color.a;
        speakerTextObject = speakerPanelObject.transform.Find("SpeakerText").gameObject;
        speakerText = speakerTextObject.GetComponent<TextMeshProUGUI>();
        // FIND FONTS
        //string folderName = "Fonts/SpookyFonts/";
        //fonts = new TMP_FontAsset[RyanMethod.CountFiles(folderName)];/// this Method itself causes the infamous CTHULOOP error of 2025!!!
        //fonts = Resources.LoadAll<TMP_FontAsset>(folderName);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        ClearSpeakerText();
        ClearDialogueText();
        DisableSpeakerAndDialoguePanels();
        if (charactersPerFrame == 0) charactersPerFrame = 0.5f;
        fontSizeDialogueCurrent = fontSizeDefault;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (isTyping)
        {
            CheckIfHurryingDialogue();
            CheckIfSkipDialogue();
            CheckIfOnLastDialogueScreen();
        }
        isAtDialogueEnd = (isShowingDialogue && !isTyping && dialogueDisplayingCurrent == dialogueLineCurrent);
        dialogueAdvanceInput = (_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputPressed());
        if (isAtDialogueEnd && dialogueAdvanceInput)
        {
            if (isOnLastDialogueScreen && !isFadingDialogue) StartCoroutine(FadeDialogueCoroutine());
            else ClearDialogueText();
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    
    public void DisplayDialogue(string dialogue, bool typingEffect)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, typingEffect = {typingEffect}");
        DisplayDialogueConsolidator(dialogue, null, typingEffect, dialogueFontDefault, fontSizeDefault, speakerFontDefault);
    }
    public void DisplayDialogue(string dialogue, bool typingEffect, TMP_FontAsset font)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, typingEffect = {typingEffect}, {font}");
        DisplayDialogueConsolidator(dialogue, null, typingEffect, font, fontSizeDefault, null);
    }
    public void DisplayDialogue(string dialogue, string speaker, bool typingEffect)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, {speaker}, typingEffect = {typingEffect}");
        DisplayDialogueConsolidator(dialogue, speaker, typingEffect, dialogueFontDefault, fontSizeDefault, speakerFontDefault);
    }
    public void DisplayDialogue(string dialogue, string speaker, bool typingEffect, TMP_FontAsset font)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, {speaker}, typingEffect = {typingEffect},  {font}");
        DisplayDialogueConsolidator(dialogue, speaker, typingEffect, font, fontSizeDefault, speakerFontDefault);
    }
    public void DisplayDialogue(string dialogue, string speaker, bool typingEffect, TMP_FontAsset font, float dialogueFontSize)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, {speaker}, typingEffect = {typingEffect}, {font}, {dialogueFontSize}");
        DisplayDialogueConsolidator(dialogue, speaker, typingEffect, font, dialogueFontSize, speakerFontDefault);
    }
    public void DisplayDialogue(string dialogue, string speaker, bool typingEffect, TMP_FontAsset dialogueFont, float dialogueFontSize, TMP_FontAsset speakerFont)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogue({dialogue}, {speaker}, typingEffect = {typingEffect}, {dialogueFont}, {dialogueFontSize}, {speakerFont}");
        DisplayDialogueConsolidator(dialogue, speaker, typingEffect, dialogueFont, dialogueFontSize, speakerFont);
    }
    public void DisplayDialogueConsolidator(string dialogue, string speaker, bool typingEffect, TMP_FontAsset dialogueFont, float dialogueFontSize, TMP_FontAsset speakerFont)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisplayDialogueConsolidator({dialogue}, {speaker}, typingEffect = {typingEffect}, {dialogueFont}, {dialogueFontSize}, {speakerFont}");
        if (isShowingDialogue) return;
        StopAllCoroutines();
        dialogueLineCurrent = dialogue;
        dialogueFontCurrent = dialogueFont;
        fontSizeDialogueCurrent = dialogueFontSize;
        //ClearSpeakerText();
        ClearDialogueText();
        if (speaker == null) DisableSpeakerPanel();
        else
        {
            speakerCurrent = speaker;
            EnableSpeakerPanel();
            speakerText.font = speakerFont;
            ShowSpeakerText(speaker);
        }
        // CHANGE FONT AND FONT SIZE
        dialogueText.font = dialogueFont;
        dialogueText.fontSize = dialogueFontSize;
        EnableDialoguePanel();
        if (!typingEffect) ShowDialogueText(dialogue);
        else StartCoroutine(TypeDialogueCoroutine(dialogue));
    }

    void EnableSpeakerPanel()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: EnableSpeakerPanel()");
        speakerPanelObject.SetActive(true);
        speakerPanelImage.enabled = true;
        if (speakerPanelImage.color.a < speakerPanelAlphaInitial) StartCoroutine(new PanelFadeScriptableObject().Fade(speakerPanelObject, speakerPanelAlphaInitial, 0.125f));
    }

    void EnableDialoguePanel()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: EnableDialoguePanel()");
        StartCoroutine(new PanelFadeScriptableObject().Fade(dialoguePanelObject, dialoguePanelAlphaInitial, 0.125f));
        dialoguePanelImage.enabled = true;
        dialoguePanelObject.SetActive(true);
        isShowingDialogue = true;
    }

    void DisableSpeakerPanel()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisableSpeakerPanel()");
        speakerCurrent = null;
        speakerPanelObject.SetActive(false);
        StartCoroutine(new PanelFadeScriptableObject().Fade(speakerPanelObject, 0, 1));
    }

    void DisableDialoguePanel()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisableDialoguePanel()");
        dialoguePanelObject.SetActive(false);
        isShowingDialogue = false;
    }

    void DisableSpeakerAndDialoguePanels()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: DisableSpeakerAndDialoguePanels()");
        DisableSpeakerPanel();
        DisableDialoguePanel();
    }

    void ClearDialogueText()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: ClearDialogueText()");
        dialogueText.text = "";
        isShowingDialogue = false;
    }

    void ClearSpeakerText()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: ClearSpeakerText()");
        speakerText.text = "";
    }

    void ShowDialogueText(string text)
    {
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: ShowDialogueText({text})");
        dialogueText.enabled = true;
        StartCoroutine(new PanelFadeScriptableObject().Fade(dialogueTextObject, 1, 0.125f));
        dialogueText.text = text;
    }

    void ShowSpeakerText(string text)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: ShowSpeakerText({text})");
        speakerText.enabled = true;
        StartCoroutine(new PanelFadeScriptableObject().Fade(speakerTextObject, 1, 0.125f));
        speakerText.text = text;
    }

    IEnumerator TypeDialogueCoroutine(string dialogue)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: TypeDialogueCoroutine({dialogue})");
        yield return null;
        // UPDATE STATE
        isTyping = true;
        float count = 0;
        int dialogueLength = dialogue.Length;
        while (count < dialogueLength + 1)
        {
            yield return new WaitForEndOfFrame();
            dialogueDisplayingCurrent = dialogue.Substring(0, Mathf.FloorToInt(count));
            ShowDialogueText(dialogueDisplayingCurrent);
            count += charactersPerFrame * dialogueSpeedCurrent;
            if (dialogueDisplayingCurrent != "" && count > 1)
            {
                char currentCharacter = dialogueDisplayingCurrent[dialogueDisplayingCurrent.Length - 1];
                if (currentCharacter.ToString() == "." || currentCharacter.ToString() == "?") yield return new WaitForSeconds(0.05f * dialogueSpeedCurrent);
                if (currentCharacter.ToString() == ",") yield return new WaitForSeconds(0.05f * dialogueSpeedCurrent);
            }
        }
        ShowDialogueText(dialogue.Substring(0, dialogueLength));
        isTyping = false;
        isHurryingDialogue = false;
    }

    void CheckIfHurryingDialogue()
    {
        isHurryingDialogue = (_input.FaceButtonSouthInputHeld() || _input.MouseClickLeftInputHeld());
        if (isHurryingDialogue) dialogueSpeedCurrent = hurryingDialogueMultiplier;
        else dialogueSpeedCurrent = 1;
    }

    void CheckIfSkipDialogue()
    {
        if (_input.FaceButtonEastInputPressed() || Input.GetKeyDown(KeyCode.Space)) SkipDialogue();
    }

    void CheckIfOnLastDialogueScreen()
    {
        isOnLastDialogueScreen = (_dialogueDump.dialogueIndexCurrent == _dialogueDump.dialogueArrayCurrent.Length - 1);
    }

    void SkipDialogue()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: SkipDialogue()");
        StopAllCoroutines();
        isTyping = false;
        isShowingDialogue = false;
        isHurryingDialogue = false;
        DisplayDialogue(dialogueLineCurrent, speakerCurrent, false, dialogueFontCurrent , fontSizeDialogueCurrent, speakerFontDefault);
        dialogueDisplayingCurrent = dialogueLineCurrent;
        if (speakerCurrent == null)
        {
            DisableSpeakerPanel();
            DisplayDialogue(dialogueLineCurrent, false);
        }
        else DisplayDialogue(dialogueLineCurrent, speakerCurrent, false);
    }

    IEnumerator FadeDialogueCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDisplayScript: FadeDialogueCoroutine()");
        isFadingDialogue = true;
        yield return new WaitForEndOfFrame();
        float fadeSpeed = 0.1f;
        StartCoroutine(new PanelFadeScriptableObject().Fade(dialoguePanelObject, 0, fadeSpeed));
        StartCoroutine(new PanelFadeScriptableObject().Fade(dialogueTextObject, 0, fadeSpeed));
        StartCoroutine(new PanelFadeScriptableObject().Fade(speakerPanelObject, 0, fadeSpeed));
        StartCoroutine(new PanelFadeScriptableObject().Fade(speakerTextObject, 0, fadeSpeed));
        while (dialogueText.color.a > 0.1f) yield return new WaitForEndOfFrame();
        DisableSpeakerAndDialoguePanels();
        isOnLastDialogueScreen = false;
        isFadingDialogue = false;
    }
}