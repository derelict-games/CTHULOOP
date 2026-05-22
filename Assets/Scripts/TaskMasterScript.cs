using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskMasterScript : MonoBehaviour
{
    public void MoveObjectToPosition(GameObject objectToMove, Vector3 targetPosition, int framesForMovement)
    {
        //Debug.LogWarning($"TaskMasterScript: MoveObjectToPosition({objectToMove}, {targetPosition}, {framesForMovement})");
        StartCoroutine(MoveObjectToPositionCoroutine(objectToMove, targetPosition, framesForMovement));
    }

    IEnumerator MoveObjectToPositionCoroutine(GameObject objectToMove, Vector3 targetPosition, int framesForMovement)
    {
        float distanceToTravel = (targetPosition - objectToMove.transform.position).magnitude;
        float distancePerFrame = distanceToTravel / (float)framesForMovement;
        while (distanceToTravel >= distancePerFrame)
        {
            objectToMove.transform.position = Vector3.MoveTowards(objectToMove.transform.position, targetPosition, distancePerFrame * 60 * Time.deltaTime);
            distanceToTravel = (targetPosition - objectToMove.transform.position).magnitude;
            yield return new WaitForEndOfFrame();
        }
        objectToMove.transform.position = targetPosition;
    }

    public void LerpObjectToPosition(GameObject objectToMove, Vector3 targetPosition, float lerpSpeed)
    {
        StartCoroutine(LerpObjectToPositionCoroutine(objectToMove, targetPosition, lerpSpeed));
    }

    IEnumerator LerpObjectToPositionCoroutine(GameObject objectToMove, Vector3 targetPosition, float lerpSpeed)
    {
        float distanceToTravel = (targetPosition - objectToMove.transform.position).magnitude;
        while (distanceToTravel >= 0.1f)
        {
            objectToMove.transform.position = Vector3.Lerp(objectToMove.transform.position, targetPosition, lerpSpeed * 60 * Time.deltaTime);
            distanceToTravel = (targetPosition - objectToMove.transform.position).magnitude;
            yield return new WaitForEndOfFrame();
        }
        objectToMove.transform.position = targetPosition;
    }

    public void Fade(GameObject gameObjectWithStuffToFade, float alphaTarget, float framesForFade)
    {
        foreach (Transform childTransform in gameObjectWithStuffToFade.transform)
        {
            Image[] images = gameObjectWithStuffToFade.GetComponentsInChildren<Image>();
            if (images.Length > 0) foreach (Image image in images)
                {
                    if (framesForFade > 1) StartCoroutine(FadeCoroutine(image.gameObject, alphaTarget, framesForFade));
                    else FadeImageInstantaneous(image, alphaTarget);
                }
            TextMeshProUGUI[] texts = gameObjectWithStuffToFade.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0) foreach (TextMeshProUGUI text in texts)
                {
                    if (framesForFade > 1) StartCoroutine(FadeCoroutine(text.gameObject, alphaTarget, framesForFade));
                    else FadeTextInstantaneous(text, alphaTarget);
                }
        }
    }

    public void Fade(Image imageToFade, float targetAlpha, float framesForFade)
    {
        if (framesForFade > 1) StartCoroutine(FadeCoroutine(imageToFade.gameObject, targetAlpha, framesForFade));
        else FadeImageInstantaneous(imageToFade, targetAlpha);
    }

    public void Fade(TextMeshProUGUI textToFade, float targetAlpha, float framesForFade)
    {
        if (framesForFade > 1) StartCoroutine(FadeCoroutine(textToFade.gameObject, targetAlpha, framesForFade));
        else FadeTextInstantaneous(textToFade, targetAlpha);
    }

    public IEnumerator FadeCoroutine(GameObject gameObject, float alphaTarget, float framesForFade)
    {
        Image[] images = gameObject.GetComponentsInChildren<Image>();
        TextMeshProUGUI[] texts = gameObject.GetComponentsInChildren<TextMeshProUGUI>();
        // CORRECT BAD INPUT
        if (framesForFade <= 0) framesForFade = 1;
        // GET IMAGE AND/OR TEXT
        Image image = RyanMethod.GetComponentFromGameObject<Image>(gameObject);
        TextMeshProUGUI text = RyanMethod.GetComponentFromGameObject<TextMeshProUGUI>(gameObject);
        // GET CURRENT ALPHA
        float alphaCurrentImage = 0;
        float alphaCurrentText = 0;
        if (image != null) alphaCurrentImage = image.color.a;
        if (text != null) alphaCurrentText = text.color.a;
        float alphaCurrent = Mathf.Max(alphaCurrentImage, alphaCurrentText);
        // FIND ALPHA CHANGE PER FRAME
        float alphaChangePerFrame = Mathf.Abs(alphaCurrent - alphaTarget) / framesForFade;
        // FADE IMAGE/TEXT
        while (Mathf.Abs(alphaCurrent - alphaTarget) >= alphaChangePerFrame)
        {
            alphaCurrent = Mathf.MoveTowards(alphaCurrent, alphaTarget, alphaChangePerFrame * 60 * Time.deltaTime);
            if (image != null) FadeImageInstantaneous(image, alphaCurrent);
            if (text != null) FadeTextInstantaneous(text, alphaCurrent);
            yield return new WaitForEndOfFrame();
        }
        if (image != null) FadeImageInstantaneous(image, alphaTarget);
        if (text != null) FadeTextInstantaneous(text, alphaTarget);
    }

    public void FadeImageInstantaneous(Image image, float alphaTarget)
    {
        // FADE IMAGE
        image.color = new Color(image.color.r, image.color.g, image.color.b, alphaTarget);
    }

    public void FadeImageInstantaneous(RawImage image, float alphaTarget)
    {
        // FADE IMAGE
        image.color = new Color(image.color.r, image.color.g, image.color.b, alphaTarget);
    }

    public void FadeTextInstantaneous(TextMeshProUGUI text, float alphaTarget)
    {
        // FADE TEXT
        text.color = new Color(text.color.r, text.color.g, text.color.b, alphaTarget);
    }
}