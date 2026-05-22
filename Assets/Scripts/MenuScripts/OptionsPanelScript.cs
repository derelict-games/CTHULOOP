using UnityEngine;
using UnityEngine.UI;
using static PreferencesManagerScript;
using TMPro;

public class OptionsPanelScript : RyanBehaviour
{
    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    GameObject cameraInversionHorizontalToggle;
    GameObject cameraInversionVerticalToggle;
    GameObject cameraSensitivityHorizontalSlider;
    GameObject cameraSensitivityVerticalSlider;
    GameObject HUDImmersionToggle;
    GameObject windowTypeToggle;
    GameObject screenResolutionToggle;
    GameObject graphicsQualityToggle;
    GameObject crouchInputModeToggle;
    GameObject headBobModeToggle;
    GameObject sprintModeToggle;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        //
        FindStuff();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        MakeMenuReflectInitialOptions();
        //DisplayCurrentOptionsOnButtons();
    }

    void FindStuff()
    {
        cameraInversionHorizontalToggle = GameObject.Find("CameraInversionHorizontalToggle");
        cameraInversionVerticalToggle = GameObject.Find("CameraInversionVerticalToggle");
        cameraSensitivityHorizontalSlider = GameObject.Find("CameraSensitivityHorizontalSlider");
        cameraSensitivityVerticalSlider = GameObject.Find("CameraSensitivityVerticalSlider");
        //HUDImmersionToggle = GameObject.Find("HUDToggle");
        windowTypeToggle = GameObject.Find("WindowTypeToggle");
        screenResolutionToggle = GameObject.Find("ScreenResolutionToggle");
        graphicsQualityToggle = GameObject.Find("GraphicsQualityToggle");
        //crouchInputModeToggle = GameObject.Find("CrouchInputModeToggle");
        headBobModeToggle = GameObject.Find("HeadBobModeToggle");
        sprintModeToggle = GameObject.Find("SprintModeToggle");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_gameState.isPaused && _pause.framesSincePaused < Time.deltaTime * 2) DisplayCurrentOptionsOnButtons();
    }

    void MakeMenuReflectInitialOptions()
    {
        if (_preferences.cameraSensitivityHorizontalPreference != 0) cameraSensitivityHorizontalSlider.GetComponent<Slider>().value = _preferences.cameraSensitivityHorizontalPreference;
        if (_preferences.cameraSensitivityVerticalPreference != 0) cameraSensitivityVerticalSlider.GetComponent<Slider>().value = _preferences.cameraSensitivityVerticalPreference;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DisplayCurrentOptionsOnButtons()
    {
        ChangeButtonText(cameraInversionHorizontalToggle, _preferences.cameraInversionHorizontalPreference.ToString());
        ChangeButtonText(cameraInversionVerticalToggle, _preferences.cameraInversionVerticalPreference.ToString());
        //ChangeButtonText(cameraSensitivityHorizontalSlider, _preferences.cameraSensitivityHorizontalPreference.ToString());
        //ChangeButtonText(cameraSensitivityVerticalSlider, _preferences.cameraSensitivityVerticalPreference.ToString());
        //ChangeButtonText(HUDImmersionToggle, _preferences.HUDType.ToString());
        ChangeButtonText(windowTypeToggle, _preferences.windowModePreference.ToString());
        if (_preferences.screenResolutionPreference is ScreenResolutionPreference._4K) ChangeButtonText(screenResolutionToggle, "4K");//string
        else ChangeButtonText(screenResolutionToggle, _preferences.screenResolutionPreference.ToString());
        ChangeButtonText(graphicsQualityToggle, _preferences.graphicsQualityPreference.ToString());
        //ChangeButtonText(crouchInputModeToggle, _preferences.crouchInputModePreference.ToString());
        ChangeButtonText(headBobModeToggle, _preferences.headBobPreference.ToString());
        ChangeButtonText(sprintModeToggle, _preferences.sprintModePreference.ToString());
    }

    void ChangeButtonText(GameObject button, string newText)
    {
        if ((bool)button) button.GetComponent<ButtonScript>().valueDisplay.GetComponent<TextMeshProUGUI>().text = newText;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public float Slider(GameObject sliderObject)
    {
        float sliderValue = sliderObject.GetComponent<Slider>().value;
        // DISPLAY SLIDER VALUE
        sliderObject.GetComponent<ButtonScript>().valueDisplay.GetComponent<TMPro.TextMeshProUGUI>().text = sliderValue.ToString();//string
        // RETURN VALUE
        return sliderValue;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void CameraSensitivityHorizontal()
    {
        if (_preferences != null) _preferences.cameraSensitivityHorizontalPreference = Slider(cameraSensitivityHorizontalSlider);
    }

    public void CameraSensitivityVertical()
    {
        if (_preferences != null) _preferences.cameraSensitivityVerticalPreference = Slider(cameraSensitivityVerticalSlider);
    }

    public void CameraInversionHorizontalToggle()
    {
        _preferences.cameraInversionHorizontalPreference = (_preferences.cameraInversionHorizontalPreference is CameraInversionPreference.NORMAL) ? CameraInversionPreference.INVERTED : CameraInversionPreference.NORMAL;
    }

    public void CameraInversionVerticalToggle()
    {
        _preferences.cameraInversionVerticalPreference = (_preferences.cameraInversionVerticalPreference is CameraInversionPreference.NORMAL) ? CameraInversionPreference.INVERTED : CameraInversionPreference.NORMAL;
    }

    public void HUDToggle()
    {
        _preferences.HUDType = (_preferences.HUDType is HUDTypePreference.IMMERSIVE) ? HUDTypePreference.USEFUL : HUDTypePreference.IMMERSIVE;
    }

    public void WindowTypeToggle()
    {
        _preferences.windowModePreference = (_preferences.windowModePreference is WindowModePreference.FULLSCREEN) ? WindowModePreference.WINDOWED : WindowModePreference.FULLSCREEN;
        Screen.fullScreen = (_preferences.windowModePreference is WindowModePreference.FULLSCREEN);
    }

    public void ScreenResolutionToggle()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"OptionsPanelScript: ScreenResolutionToggle()");
        _preferences.screenResolutionPreference = (_preferences.screenResolutionPreference is ScreenResolutionPreference._4K) ? ScreenResolutionPreference.HD : ScreenResolutionPreference._4K;
        _preferences.UpdateResolution();
    }

    public void GraphicsQualityToggle()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"OptionsPanelScript: GraphicsQualityToggle()");
        _preferences.graphicsQualityPreference = (_preferences.graphicsQualityPreference is GraphicsQualityPreference.MODERN) ? GraphicsQualityPreference.RETRO : GraphicsQualityPreference.MODERN;
        _preferences.UpdateGraphicsQuality();
    }

    public void CrouchInputModeToggle()
    {
        _preferences.crouchInputModePreference = (_preferences.crouchInputModePreference is CrouchInputModePreference.HOLD) ? CrouchInputModePreference.TOGGLE : CrouchInputModePreference.HOLD;
    }

    public void HeadBobModeToggle()
    {
        _preferences.headBobPreference = (_preferences.headBobPreference is HeadBobPreference.ON) ? HeadBobPreference.OFF : HeadBobPreference.ON;
        switch (_preferences.headBobPreference)
        {
            case (HeadBobPreference.ON): _headBob.SetHeadBobValuesToDefault(); break;
            case (HeadBobPreference.OFF): _headBob.DisableHeadBob(); break;
            default: break;
        }
    }

    public void SprintModeToggle()
    {
        _preferences.sprintModePreference = (_preferences.sprintModePreference is SprintModePreference.HOLD) ? SprintModePreference.TOGGLE : SprintModePreference.HOLD;
    }
}