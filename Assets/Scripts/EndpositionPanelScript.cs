using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PreferencesManagerScript;

public class EndpositionPanelScript : RyanBehaviour
{
    public Transform endpositionPanel1Transform;
    public Transform endpositionPanel2Transform;
    public RectTransform endpositionPanel1RectTransform;
    public RectTransform endpositionPanel2RectTransform;
    public RectTransform endpositionPanelRectTransform;
    [Range (1, 10)] public float scale;
    [Range (0, 45)] public float angle;
    public bool _override;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
        endpositionPanel1Transform = transform.Find("EndpositionPanel1");
        endpositionPanel2Transform = transform.Find("EndpositionPanel2");
        endpositionPanel1RectTransform = endpositionPanel1Transform.gameObject.GetComponent<RectTransform>();
        endpositionPanel2RectTransform = endpositionPanel2Transform.gameObject.GetComponent<RectTransform>();
        endpositionPanelRectTransform = GetComponent<RectTransform>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (!_override)
        {
            switch (_preferences.graphicsQualityPreference)
            {
                default: break;
                case (GraphicsQualityPreference.MODERN):
                    {
                        scale = 1.25f;
                        angle = 25;
                        break;
                    }
                case (GraphicsQualityPreference.RETRO):
                    {
                        scale = 1.625f;
                        angle = 30;
                        break;
                    }
            }
        }
        endpositionPanel1RectTransform.localRotation = Quaternion.Euler(0, -angle, 0);
        endpositionPanel2RectTransform.localRotation = Quaternion.Euler(0, angle, 0);
        transform.localScale = Vector3.one * scale;
    }
}