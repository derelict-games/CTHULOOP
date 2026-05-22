using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IconScript : MonoBehaviour
{
    #region INITIAL VALUES
    [Header("INITIAL VALUES")]
    Color initialImageColor;
    Vector3 initialPosition;
    Quaternion initialRotation;
    Vector3 initialScale;
    #endregion

    #region REFERENCE SCRIPTS
    [Header("REFERENCE SCRIPTS")]
    CursorScript _cursor;
    #endregion

    #region COMPONENTS
    [Header("COMPONENTS")]
    Image image;
    RectTransform rectTransform;
    #endregion

    #region MOUSE OVER
    [Header("MOUSE OVER")]
    public Color mouseOverColor;
    [Range(1, 2)] public float mouseOverScale;
    [Range(0, 10)] public float jiggleStrength;
    [Range(0, 10)] public float jiggleSpeed;
    #endregion

    #region MOUSE CLICK
    [Header("MOUSE CLICK")]
    public Color mouseClickColor;
    [Range(1, 2)] public float mouseClickScale;
    public bool snapToMousePositionOnClick;
    #endregion

    #region MOUSE DRAG
    [Header("MOUSE DRAG")]
    public bool isDraggable;
    public Vector3 positionWithRespectToMouseOnMouseClick;
    #endregion

    #region OTHER
    [Header("OTHER")]
    Vector3 targetScale;
    float lerpSpeed;
    Vector2 currentRes;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _cursor = GameObject.Find("MOUSE").GetComponent<CursorScript>();
        image = GetComponent<Image>();
        initialImageColor = image.color;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
        targetScale = initialScale;
        rectTransform = GetComponent<RectTransform>();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        lerpSpeed = (transform.localScale.magnitude < targetScale.magnitude) ? 0.25f : 0.05f;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, lerpSpeed * 60 * Time.deltaTime);
        currentRes = transform.parent.GetComponent<CanvasScaler>().referenceResolution;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void OnMouseEnter() // one-frame call
    {
        // IF MOUSE IS ALREADY HELD DOWN, DO NOTHING
        if (Input.GetMouseButton(0)) return;
        // MAKE OBJECT APPEAR IN FRONT OF ITS SIBLINGS
        transform.SetAsLastSibling();
        // CHANGE COLOR & SCALE
        image.color = mouseOverColor;
        targetScale = initialScale * mouseOverScale;
    }

    void OnMouseOver() // continuous call
    {
        // IF MOUSE IS ALREADY HELD DOWN, DO NOTHING
        if (Input.GetMouseButton(0)) return;
        float randomRotationAngle = jiggleStrength * Mathf.Sin(jiggleSpeed * Time.time);
        transform.rotation = Quaternion.Euler(0, 0, randomRotationAngle);
    }

    void OnMouseExit() // one-frame call
    {
        // CHANGE COLOR & SCALE & ROTATION BACK TO DEFAULT
        transform.rotation = initialRotation;
        targetScale = initialScale;
        image.color = initialImageColor;
    }

    void OnMouseDown() // one-frame call
    {
        // SNAP TO MOUSE POSITION
        if (snapToMousePositionOnClick) SnapIconToPosition(_cursor.cursorPositionResolutionDependent / 2);
        // GET ICON POSITION WITH RESPECT TO MOUSE
        positionWithRespectToMouseOnMouseClick = rectTransform.localPosition - Vector3.Scale(_cursor.cursorPositionResolutionIndependent, currentRes);
        _cursor.PlayMouseClickSound();
        // CHANGE COLOR & SCALE
        image.color = mouseClickColor;
        targetScale = initialScale * mouseClickScale;
    }

    void OnMouseDrag() // continuous call
    {
        // DRAG ICON WITH MOUSE
        if (isDraggable) FollowMouse();
        // CHANGE COLOR & SCALE
        image.color = mouseClickColor;
        targetScale = initialScale * mouseClickScale;
    }

    void OnMouseUp() // one-frame call
    {
        // CHANGE COLOR & SCALE
        image.color = mouseOverColor;
        targetScale = initialScale * mouseOverScale;
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void SnapIconToPosition(Vector2 targetPosition)
    {
        rectTransform.localPosition = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
    }

    public void SnapIconToPosition(Vector3 targetPosition)
    {
        rectTransform.localPosition = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
    }

    void FollowMouse()
    {
        rectTransform.localPosition = Vector3.Scale(_cursor.cursorPositionResolutionIndependent, currentRes) + positionWithRespectToMouseOnMouseClick;
    }
}