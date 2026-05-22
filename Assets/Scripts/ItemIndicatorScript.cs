using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemIndicatorScript : RyanBehaviour
{
    public enum IndicatorType { TwoD, ThreeD, HUD}
    [SerializeField] public IndicatorType indicatorType;

    public enum IndicatorOrientationType { FaceCamera, Spin, Static }
    [SerializeField] public IndicatorOrientationType indicatorOrientationType;

    public bool canShowIndicator = true;
    public bool isShowingIndicator;

    #region AMPLITUDE
    [Header("AMPLITUDE")]
    [Range(0, 1f)] public float floatAmplitude = 0.25f;
    float yPositionCurrent;
    #endregion

    #region FREQUENCY
    [Header("FREQUENCY")]
    [Range(0, 10)] public float floatFrequency = 5;
    #endregion

    #region SPIN SPEED
    [Header("SPIN SPEED")]
    [Range(0, 100)] public float spinSpeed = 50;
    #endregion

    #region SCALE
    [Header("SCALE")]
    [Range(0, 2)] public float minScale = 0.05f;
    [Range(0, 2)] public float maxScale = 1;
    [Range(0, 10)] public float distanceMin = 1;
    [Range(0, 100)] public float distanceMax = 20;
    Vector3 initialScale;
    #endregion

    #region POP IN
    [Header("POP IN")]
    [Range(0, 100)] public float popInDistance;
    public float distanceFromPlayerCurrent;
    Color defaultColor;
    MeshRenderer meshRenderer;
    #endregion

    InteractableItemScript _interact;
    GameObject parentObject;
    GameObject indicatorContainer;
    GameObject indicator;
    GameObject indicator3D;
    GameObject indicator2D;
    public Image indicator2DImage;
    public bool showOnHUDPeripherals = true;
    public float initialDistanceFromParent;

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
        initialScale = transform.localScale;
        SetDefaults();
        FindStuff();
        this.tag = (showOnHUDPeripherals) ? "IndicatorTag" : "Untagged";
    }

    void SetDefaults()
    {
        if (popInDistance == 0) popInDistance = distanceMax;
    }

    void FindStuff()
    {
        _interact = RyanMethod.GetComponentFromGameObject<InteractableItemScript>(transform.parent.gameObject);
        indicator = transform.Find("Indicator").gameObject;
        indicator3D = indicator.transform.Find("Indicator3D").gameObject;
        indicator2D = indicator.transform.Find("Indicator2D").gameObject;
        indicator3D.GetComponent<MeshRenderer>().material.EnableKeyword("_EMISSION");
        indicator2DImage = indicator2D.GetComponent<Image>();
        meshRenderer = indicator3D.GetComponent<MeshRenderer>();
        defaultColor = meshRenderer.material.GetColor("_EmissionColor");
        parentObject = transform.parent.gameObject;
        initialDistanceFromParent = transform.localPosition.magnitude;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        UpdateSprite();
        StayInPosition();
        Float();
        if (indicatorOrientationType is IndicatorOrientationType.Spin) Spin();
        if (indicatorOrientationType is IndicatorOrientationType.FaceCamera) indicator.transform.LookAt(cameraObject.transform.position);
        FindDistanceFromPlayerCurrent();
        ScaleToPlayerDistance();
        FadeToPlayerDistance();
        PopInAndOut();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void UpdateSprite()
    {
        if (_interact != null) indicator.SetActive(!_interact.blockInteractionOverride);
        if (indicatorType is IndicatorType.TwoD) indicator2DImage.sprite = _symbol.interactInputSprite;
    }
    void StayInPosition()
    {
        //transform.localPosition = new Vector3(0, initialDistanceFromParent, 0);
        transform.position = transform.parent.position + initialDistanceFromParent * Vector3.up;
        transform.up = Vector3.up;
    }

    void Float()
    {
        //yPositionCurrent = floatAmplitude * Mathf.Sin(floatFrequency * Time.time);
        yPositionCurrent = floatAmplitude * Mathf.Sin(floatFrequency * Time.time) * parentObject.transform.localScale.y;
        indicator.transform.localPosition = new Vector3(0, yPositionCurrent, 0) * transform.localScale.y;
    }

    void Spin()
    {
        indicator.transform.Rotate(transform.up, spinSpeed * Time.deltaTime);
    }

    void FindDistanceFromPlayerCurrent()
    {
        distanceFromPlayerCurrent = (playerObject.transform.position - transform.position).magnitude;
    }

    void ScaleToPlayerDistance()
    {
        float scaleCurrent = Mathf.Clamp(Mathf.InverseLerp(distanceMin, distanceMax, distanceFromPlayerCurrent), minScale, maxScale);
        transform.localScale = initialScale * scaleCurrent;
    }

    void FadeToPlayerDistance()
    {
        float fadeCurrent = Mathf.Clamp(Mathf.InverseLerp(distanceMax, distanceMin, distanceFromPlayerCurrent), 0, 1);
        // FADE 3D INDICATOR
        if (indicatorType is IndicatorType.ThreeD)
        {
            meshRenderer.material.SetColor("_EmissionColor", new Color(defaultColor.r, defaultColor.g, defaultColor.b, fadeCurrent));
            meshRenderer.material.color = new Color(defaultColor.r, defaultColor.g, defaultColor.b, fadeCurrent);
        }
        // FADE 2D INDICATOR
        if (indicatorType is IndicatorType.TwoD) indicator2DImage.color = new Color(indicator2DImage.color.r, indicator2DImage.color.g, indicator2DImage.color.b, fadeCurrent);
    }

    void PopInAndOut()
    {
        isShowingIndicator = (canShowIndicator && (distanceFromPlayerCurrent < popInDistance && !_dialogueDisplay.isShowingDialogue && !_gameState.isPaused));
        indicator3D.SetActive(indicatorType is IndicatorType.ThreeD && isShowingIndicator);
        indicator2D.SetActive(indicatorType is IndicatorType.TwoD && isShowingIndicator);
    }

    public void CanShowIndicator(bool value)
    {
        canShowIndicator = value;
    }
}