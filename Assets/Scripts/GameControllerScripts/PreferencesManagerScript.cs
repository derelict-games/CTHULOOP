using UnityEngine;
using UnityEngine.UI;

public class PreferencesManagerScript : RyanBehaviour
{
    #region PLAYER-SET PREFERENCES
    [Header("PLAYER-SET PREFERENCES")] 
    [HideInInspector] public bool headerHolder;
    public enum CameraInversionPreference { NORMAL, INVERTED }
    [SerializeField] public CameraInversionPreference cameraInversionHorizontalPreference;
    [SerializeField] public CameraInversionPreference cameraInversionVerticalPreference;

    public float cameraSensitivityHorizontalPreference;
    public float cameraSensitivityVerticalPreference;
    public enum HUDTypePreference { USEFUL, IMMERSIVE }
    [SerializeField] public HUDTypePreference HUDType;

    public enum WindowModePreference { FULLSCREEN, WINDOWED }
    [SerializeField] public WindowModePreference windowModePreference;

    public enum ScreenResolutionPreference { _4K, HD }
    [SerializeField] public ScreenResolutionPreference screenResolutionPreference;

    public enum GraphicsQualityPreference { MODERN, RETRO }
    [SerializeField] public GraphicsQualityPreference graphicsQualityPreference;

    public enum CrouchInputModePreference { HOLD, TOGGLE }
    [SerializeField] public CrouchInputModePreference crouchInputModePreference;

    public enum HeadBobPreference { ON, OFF }
    [SerializeField] public HeadBobPreference headBobPreference;

    public enum SprintModePreference { HOLD, TOGGLE }
    [SerializeField] public SprintModePreference sprintModePreference;
    #endregion
    
    #region SCREEN SIZE
    [Header("SCREEN SIZE")]
    public bool can4K;
    public Vector2 resolutionHD;
    public Vector2 resolution4K;
    public Vector2 resolutionCurrent;
    #endregion

    #region GRAPHICS QUALITY
    [Header("GRAPHICS QUALITY")]
    public RenderTexture highResolutionRenderTexture;
    public RenderTexture lowResolutionRenderTexture;
    public RenderTexture currentResolutionRenderTexture;
    GameObject resolutionFilter;
    RawImage resolutionfilterRawImage;
    #endregion

    public bool webGLBuild;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
        SetDefaults();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void FindStuff()
    {
        // GET GAMEOBJECT WHICH THE CAMERA WILL BE RENDERED UPON
        resolutionFilter = RyanMethod.FindGameObjectWithString("ResolutionFilter");
        // GET RAW IMAGE COMPONENT WHICH THE CAMERA WILL BE RENDERED UPON
        resolutionfilterRawImage = RyanMethod.GetComponentFromGameObject<RawImage>(resolutionFilter);
        // GET THE RESOLUTION TEXTURES
        highResolutionRenderTexture = Resources.Load<RenderTexture>("RenderTextures/HighResolutionRenderTexture");
        lowResolutionRenderTexture = Resources.Load<RenderTexture>("RenderTextures/LowResolutionRenderTexture");
    }

    void SetDefaults()
    {
        // CAMERA
        cameraSensitivityHorizontalPreference = 100;
        cameraSensitivityVerticalPreference = 100;
        // RESOLUTION
        if (!CheckIfCan4K()) screenResolutionPreference = ScreenResolutionPreference.HD;
        resolutionHD = new Vector2(1920, 1080);
        resolution4K = new Vector2(3840, 2160);
        UpdateResolution();
        // GRAFFIX
        //currentResolutionRenderTexture = highResolutionRenderTexture;
        UpdateGraphicsQuality();
    }

    public bool CheckIfCan4K()
    {
        Resolution[] resolutionsAvailable = Screen.resolutions;
        for (int i = 0; i < resolutionsAvailable.Length; i++)
        {
            if (resolutionsAvailable[i].ToString().Substring(0, 11) == "3840 x 2160")//string
            can4K = true;
        }
        return can4K;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void UpdateResolution()
    {
        resolutionCurrent = (screenResolutionPreference is ScreenResolutionPreference._4K) ? resolution4K : resolutionHD;
        if (Screen.currentResolution.width != resolutionCurrent.x) Screen.SetResolution((int)resolutionCurrent.x, (int)resolutionCurrent.y, (windowModePreference is WindowModePreference.FULLSCREEN));
        //if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PreferencesManagerScript: UpdateResolution({(int)resolutionCurrent.x}, {(int)resolutionCurrent.y})");
    }

    public void UpdateGraphicsQuality()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"PreferencesManagerScript: UpdateGraphicsQuality()");
        if (graphicsQualityPreference is GraphicsQualityPreference.MODERN && resolutionfilterRawImage == highResolutionRenderTexture) return;
        if (graphicsQualityPreference is GraphicsQualityPreference.RETRO && resolutionfilterRawImage == lowResolutionRenderTexture) return;
        currentResolutionRenderTexture = (graphicsQualityPreference is GraphicsQualityPreference.RETRO) ? lowResolutionRenderTexture : highResolutionRenderTexture;
        //currentResolutionRenderTexture = (graphicsQualityPreference is GraphicsQualityPreference.RETRO) ? lowResolutionRenderTexture : null;
        //past here everything is messed tf up??? or nah???
        resolutionfilterRawImage.texture = currentResolutionRenderTexture;
        foreach (Camera camera in Camera.allCameras) camera.targetTexture = currentResolutionRenderTexture;
    }
}