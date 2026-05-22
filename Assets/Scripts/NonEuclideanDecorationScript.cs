using System.Collections;
using UnityEngine;

public class NonEuclideanDecorationScript : MonoBehaviour
{
    [Range(0, 1)] public float t;
    public Transform convexDecoration;
    Transform[] convexDecorations;
    public Transform concaveDecoration;
    Transform[] concaveDecorations;
    int count;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        count = transform.childCount;
        convexDecorations = new Transform[count];
        concaveDecorations = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            convexDecorations[i] = transform.GetChild(i).GetChild(0);
            concaveDecorations[i] = transform.GetChild(i).GetChild(1);
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        t = 0.5f * Mathf.Sin(Time.time) + 0.5f;
        for (int i = 0; i < count; i++)
        {
            convexDecorations[i].localScale = new Vector3(1, 1, Mathf.Max(1 - t, 0.15f));
            concaveDecorations[i].localScale = new Vector3(1, 1, t / 2);
            //concaveDecoration.transform.localPosition = new Vector3(0, 0, Mathf.Lerp(0, -0.375f, t));
        }
    }
}
