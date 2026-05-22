using System.Collections;
using UnityEngine;
using TMPro;

public class TextPromptScript : RyanBehaviour
{
    public TextMeshProUGUI textComponent;
    //bool isDisplayingPrompt;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        // START OUT WITH TEXT CLEARED
        textComponent.text = "";
        _task.FadeTextInstantaneous(textComponent, 0);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    // DISPLAY TEXT PROMPT IMMEDIATELY AND INDEFINITELY
    public void DisplayPrompt(string promptTextInput)
    {
        textComponent.enabled = true;
        textComponent.text = promptTextInput;
        //TextStrobe(textComponent, 3);
        _task.Fade(textComponent, 1, 1);
    }

    // DISPLAY TEXT PROMPT IMMEDIATELY AND SUDDENLY DISAPPEAR AFTER A SPECIFIED TIME
    public void DisplayPrompt(string promptTextInput, float timeToPromptClear)
    {
        textComponent.enabled = true;
        textComponent.text = promptTextInput;
        //TextStrobe(textComponent, 3);
        _task.Fade(textComponent, 1, 1);
        StartCoroutine((PromptClearTimer(timeToPromptClear, 1)));
    }

    // DISPLAY TEXT PROMPT GRADUALLY AND GRADUALLY DISAPPEAR AFTER A SPECIFIED TIME
    public void DisplayPrompt(string promptTextInput, float timeToPromptClear, float framesForFadeIn, float framesForFadeOut)
    {
        textComponent.enabled = true;
        StopAllCoroutines();
        textComponent.text = promptTextInput;
        //TextStrobe(textComponent, 3);
        _task.Fade(textComponent, 1, framesForFadeIn);
        StartCoroutine((PromptClearTimer(timeToPromptClear, framesForFadeOut)));
    }

    // REMOVE TEXT FROM PROMPT
    public void ClearPrompt()
    {
        textComponent.text = "";
        //isDisplayingPrompt = false;
    }

    // MAKE THE PROMPT STROBE IN AND OUT
    public static float TextStrobe(TextMeshProUGUI text, float strobeSpeed)
    {
        float cycleTimeCurrent = Mathf.Cos(Time.time * strobeSpeed) * 0.25f + 0.75f;
        if (text != null)
        {
            Color textColorTemporary = new Color(0, 0, 0, 0);
            textColorTemporary = text.color;
            textColorTemporary.a = cycleTimeCurrent;
            text.color = textColorTemporary;
        }
        return cycleTimeCurrent;
    }

    // CLEAR THE PROMPT AFTER A CERTAIN TIME (IMMEDIATE CLEAR)
    IEnumerator PromptClearTimer(float timeToPromptClear)
    {
        yield return new WaitForSeconds(timeToPromptClear);
        ClearPrompt();
    }

    // CLEAR THE PROMPT AFTER A CERTAIN TIME (GRADUAL CLEAR)
    IEnumerator PromptClearTimer(float timeToPromptClear, float framesForFade)
    {
        yield return new WaitForSeconds(timeToPromptClear);
        _task.Fade(textComponent, 0, framesForFade);
    }
}