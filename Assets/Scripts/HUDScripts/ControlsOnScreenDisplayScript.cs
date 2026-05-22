using UnityEngine;
using UnityEngine.UI;

public class ControlsOnScreenDisplayScript : RyanBehaviour
{
    public GameObject pcControlsW;
    public GameObject pcControlsA;
    public GameObject pcControlsS;
    public GameObject pcControlsD;
    public GameObject pcControlsArrowLeft;
    public GameObject pcControlsArrowRight;
    public GameObject pcControlsArrowUp;
    public GameObject pcControlsArrowDown;
    public GameObject pcControlsSpace;
    public GameObject pcControlsLine;
    public GameObject dPadControlsImage;
    public GameObject faceButtonControlsUp;
    public GameObject faceButtonControlsDown;
    public GameObject faceButtonControlsLeft;
    public GameObject faceButtonControlsRight;
    public GameObject analogStickControlsLeft;
    public GameObject analogStickControlsRight;
    public GameObject pcControlsMouse;
    public bool isFading;
    public Image[] allImages;
    [Range(0, 0.1f)] public float fadeSpeed; // 0.005f
    public GameObject[] pcControlsObject;
    public GameObject[] controllerControlsObject;
    public GameObject[] pcControlsCenterPlanetObject;
    public GameObject[] controllerControlsCenterPlanetObject;
    public GameObject[] textObject;
    public GameObject[] dPadControlsArray;
    public GameObject[] LControlsArray;
    public GameObject[] RControlsArray;
    public GameObject[] faceButtonsControlsArray;
    public GameObject dPadControls;
    public GameObject LControls;
    public GameObject RControls;
    public GameObject faceButtonsControls;
    float targetAlpha;
    public bool showControls;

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
        pcControlsObject = new GameObject[] { pcControlsW, pcControlsA, pcControlsS, pcControlsD, pcControlsSpace, pcControlsLine, pcControlsMouse, pcControlsArrowLeft, pcControlsArrowRight, pcControlsArrowUp, pcControlsArrowDown };
        controllerControlsObject = new GameObject[] { dPadControlsImage, faceButtonControlsUp, faceButtonControlsDown, faceButtonControlsLeft, faceButtonControlsRight, analogStickControlsLeft, analogStickControlsRight };
        dPadControls = GameObject.Find("ShrinkGrow");
        LControls = GameObject.Find("Rotate");
        RControls = GameObject.Find("Move");
        faceButtonsControls = GameObject.Find("Embark");
        FadeStuff(0, 1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        CaterToControlScheme();
        if (showControls)
        {
            // IF LATCHED PLANET IS NOT THE CENTER PLANET, SHOW ALL PLANET MOVE CONTROLS
            dPadControls.SetActive(true);
            RControls.SetActive(true);
            FadeStuff(0.5f, fadeSpeed);
        }
        else FadeStuff(0, 1);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void CaterToControlScheme()
    {
        foreach (GameObject g in controllerControlsObject)
        {
            g.SetActive(_input.GamepadUsed());
        }

        foreach (GameObject g in pcControlsObject)
        {
            g.SetActive(!_input.GamepadUsed());
        }
    }
    
    void FadeStuff(float targetAlpha, float fadeSpeed)
    {
        foreach (Transform childTransform in transform)
        {
            //Debug.LogWarning(childTransform);
            StartCoroutine(new PanelFadeScriptableObject().Fade(childTransform.gameObject, targetAlpha, fadeSpeed));
            foreach (Transform grandchildhildTransform in childTransform)
            {
                //Debug.Log(grandchildhildTransform);
                StartCoroutine(new PanelFadeScriptableObject().Fade(grandchildhildTransform.gameObject, targetAlpha, fadeSpeed));
                foreach (Transform greatGrandchildhildTransform in grandchildhildTransform)
                {
                    //Debug.Log(greatGrandchildhildTransform);
                    StartCoroutine(new PanelFadeScriptableObject().Fade(greatGrandchildhildTransform.gameObject, targetAlpha, fadeSpeed));
                    foreach (Transform greatGreatGrandchildhildTransform in greatGrandchildhildTransform)
                    {
                        //Debug.Log(greatGreatGrandchildhildTransform);
                        StartCoroutine(new PanelFadeScriptableObject().Fade(greatGreatGrandchildhildTransform.gameObject, targetAlpha, fadeSpeed));
                    }
                }
            }
        }
    }
}