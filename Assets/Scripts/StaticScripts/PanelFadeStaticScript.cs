using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public struct PanelFadeScriptableObject
{
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public IEnumerator Fade(GameObject g, float alpha, float fadeSpeed)
    {
        float lerpedAlpha = 0;
        // GET PANEL IMAGE TO USE FOR WHILE LOOP
        Image image = g.GetComponent<Image>();
        TextMeshProUGUI text = g.GetComponent<TextMeshProUGUI>();
        // LERP THE ALPHA HERE SINCE "COLOR" HAS NO "MOVE TOWARDS" FUNCTIONALITY
        if (image != null) lerpedAlpha = image.color.a;
        if (text != null) lerpedAlpha = text.color.a;
        while (lerpedAlpha != alpha)
        {
            lerpedAlpha = Mathf.MoveTowards(lerpedAlpha, alpha, fadeSpeed);
            if (image != null) FadeImage(image, lerpedAlpha);
            if (text != null) FadeText(text, lerpedAlpha);
            yield return new WaitForFixedUpdate();
        }
    }

    public void FadeImage(Image image, float alpha)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
    }

    public void FadeText(TextMeshProUGUI text, float alpha)
    {
        text.color = new Color(text.color.r, text.color.g, text.color.b, alpha);
    }
}