using UnityEngine;
using UnityEngine.UI;

public class PeripheralsLocationsIndicatorScript : RyanBehaviour
{
    public int itemIndicatorsCount;
    GameObject[] itemIndicatorObjectsWorld;
    GameObject itemIndicatorObjectHUD;
    GameObject[] itemIndicatorObjectsHUD;
    Vector2[] indicatorPositionsHUD;
    Vector3[] indicatorPositionsWorld;
    float angleWorldSpaceHorizontal;
    float angleWorldSpaceVertical;
    bool[] indicatorOnScreen;
    Image peripheralsImageDefault;
    Sprite peripheralsSpriteDefault;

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
        // FIND INDICATOR OBJECT TO CLONE FROM
        itemIndicatorObjectHUD = transform.GetChild(0).gameObject;
        peripheralsImageDefault = itemIndicatorObjectHUD.GetComponent<Image>();
        peripheralsSpriteDefault = peripheralsImageDefault.sprite;
        // FIND INDICATORS IN WORLD
        GetIndicatorsInWorld();
        // MAKE INDICATORS IN HUD
        MakeIndicatorsInHUD();
        // MAKE OTHER ARRAYS
        MakeArrays();
    }

    void GetIndicatorsInWorld()
    {
        // FIND INDICATORS EXISTING IN WORLD
        itemIndicatorObjectsWorld = GameObject.FindGameObjectsWithTag("IndicatorTag");//string
        // COUNT HOW MANY INDICATORS EXISTING IN WORLD
        itemIndicatorsCount = itemIndicatorObjectsWorld.Length;
    }

    void MakeIndicatorsInHUD()
    {
        if (itemIndicatorsCount == 0) return;
        // MAKE ARRAY OF ITEM INDICATORS IN HUD EQUAL TO THE AMOUNT OF INDICATORS IN THE WORLD
        itemIndicatorObjectsHUD = new GameObject[itemIndicatorsCount];
        // MAKE FIRST INDICATOR IN HUD INDICATOR ARRAY THE PRE-EXISTING ONE
        itemIndicatorObjectsHUD[0] = itemIndicatorObjectHUD;
        // ADD AS MANY EXTRA HUD INDICATORS AS NEEDED
        for (int i = 1; i < itemIndicatorObjectsWorld.Length; i++)
        {
            // ADD EXTRA HUD INDICATORS
            itemIndicatorObjectsHUD[i] = Instantiate(itemIndicatorObjectHUD, itemIndicatorObjectHUD.transform.position, itemIndicatorObjectHUD.transform.rotation, transform);
        }
    }

    void MakeArrays()
    {
        // MAKE ARRAYS EQUAL TO THE AMOUNT OF WORLD INDICATORS
        indicatorPositionsWorld = new Vector3[itemIndicatorsCount];
        indicatorPositionsHUD = new Vector2[itemIndicatorsCount];
        indicatorOnScreen = new bool[itemIndicatorsCount];
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        // HIDE PERIPHERALS HUD IMAGE IF THERE IS NOTHING TO PERIPHERALATE
        peripheralsImageDefault.enabled = ((itemIndicatorsCount > 0));
        // GET WORLD INDICATOR POSITIONS
        GetIndicatorWorldPositions();
        // POSITION THE HUD INDICATORS ON THE HUD ACCORDING TO THEIR WORLD SPACE WITH RESPECT TO THE CAMERA
        PositionIndicatorOnScreen();
        // HIDE INDICATORS WHEN THEY ARE NOT OUTSIDE PLAYER'S PERIPHERALS
        IndicatorVisibility();
    }

    void GetIndicatorWorldPositions()
    {
        for (int i = 0; i < itemIndicatorsCount; i++)
        {
            // FIND WORLD INDICATOR POSITION W.R.T. PLAYER HEAD POSITION
            indicatorPositionsWorld[i] = itemIndicatorObjectsWorld[i].transform.position - cameraObject.transform.position;
        }
    }

    void PositionIndicatorOnScreen()
    {
        for (int i = 0; i < itemIndicatorsCount; i++)
        {
            // FIND ANGLE OF INDICATOR WITH RESPECT TO CAMERA FORWARD
            angleWorldSpaceHorizontal = Vector3.Angle(cameraObject.transform.forward, Vector3.ProjectOnPlane(indicatorPositionsWorld[i], cameraObject.transform.up)) * Mathf.Sign(Vector3.Dot(indicatorPositionsWorld[i], cameraObject.transform.right));
            angleWorldSpaceVertical = Vector3.Angle(cameraObject.transform.forward, Vector3.ProjectOnPlane(indicatorPositionsWorld[i], cameraObject.transform.right)) * Mathf.Sign(Vector3.Dot(indicatorPositionsWorld[i], cameraObject.transform.up));
            // TRANSLATE WORLD COORDINATES INTO SCREEN COORDINATES
            indicatorPositionsHUD[i] = new Vector2(Mathf.Tan(angleWorldSpaceHorizontal * Mathf.Deg2Rad) / Mathf.Tan(_camera.GetCameraFOV().x / 2 * Mathf.Deg2Rad), Mathf.Tan(angleWorldSpaceVertical * Mathf.Deg2Rad) / Mathf.Tan(_camera.GetCameraFOV().y / 2 * Mathf.Deg2Rad));
            // CHECK IF INDICATOR IS ON SCREEN
            float dot = Vector3.Dot(indicatorPositionsWorld[0].normalized, cameraObject.transform.forward);
            indicatorOnScreen[i] = (indicatorPositionsHUD[i].magnitude < 1 && dot > 0);
            // KEEP INDICATORS FROM FLOATING OFF SCREEN
            if (!indicatorOnScreen[i]) indicatorPositionsHUD[i] = indicatorPositionsHUD[i].normalized;
            // PLACE HUD INDICATORS ON THOSE COORDINATES
            itemIndicatorObjectsHUD[i].transform.position = new Vector3(Screen.width / 2, Screen.height / 2, itemIndicatorObjectsHUD[i].transform.position.z);
            itemIndicatorObjectsHUD[i].transform.position += new Vector3(indicatorPositionsHUD[i].x * Screen.width / 2, indicatorPositionsHUD[i].y * Screen.height / 2, 0);
        }
    }

    void IndicatorVisibility()
    {
        for (int i = 0; i < itemIndicatorsCount; i++)
        {
            ItemIndicatorScript _indicator = itemIndicatorObjectsWorld[i].GetComponent<ItemIndicatorScript>();
            if (indicatorPositionsWorld[i].magnitude <= _indicator.popInDistance && _preferences.HUDType is  PreferencesManagerScript.HUDTypePreference.USEFUL)
            {
                // IF IT IS A HUD-TYPE INDICATOR, ALWAYS HAVE IT VISIBLE
                if (_indicator.indicatorType is ItemIndicatorScript.IndicatorType.HUD)
                {
                    // IF IT IS A HUD-TYPE INDICATOR, CHANGE THE SPRITE WHILE IT IS ON SCREEN
                    itemIndicatorObjectsHUD[i].GetComponent<Image>().sprite = (indicatorOnScreen[i]) ? _indicator.indicator2DImage.sprite : peripheralsSpriteDefault;
                }
                // IF IT IS NOT A HUD-TYPE INDICATOR, HIDE THE HUD INDICATOR WHEN IT WOULD OTHERWISE BE ON SCREEN
                else itemIndicatorObjectsHUD[i].SetActive(!indicatorOnScreen[i]);
            }
            else itemIndicatorObjectsHUD[i].SetActive(false);
        }
    }
}