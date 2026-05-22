using UnityEngine;
using UnityEngine.Rendering;

public class NonEuclideanScript : MonoBehaviour
{
    public bool nonEuclideanTexture;
    public bool nonEuclideanScale;
    float initialScaleX;
    float initialScaleY;
    float initialScaleZ;
    float randomScaleX;
    float randomScaleY;
    float randomScaleZ;
    [Range(0.1f, 10)] public float sizeMultiplierMax;
    [Range(0.1f, 10)] public float sizeMultiplierMin;
    MeshRenderer meshRenderer;
    float mainTextureOffset;
    Material material;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        if (nonEuclideanScale)
        {
            initialScaleX = transform.localScale.x;
            initialScaleY = transform.localScale.y;
            initialScaleZ = transform.localScale.z;
            randomScaleX = initialScaleX * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
            randomScaleY = initialScaleY * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
            randomScaleZ = initialScaleZ * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
        }
        if (nonEuclideanTexture)
        {
            meshRenderer = RyanMethod.GetComponentFromGameObject<MeshRenderer>(this.gameObject);
            if ((bool)meshRenderer) material = meshRenderer.material;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (nonEuclideanScale) AdjustScale();
        if ((bool)meshRenderer && nonEuclideanTexture) AdjustHeightMap();
    }

    void AdjustScale()
    {
        if (Mathf.Abs(transform.localScale.x - randomScaleX) < 0.01f) randomScaleX = initialScaleX * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
        if (Mathf.Abs(transform.localScale.y - randomScaleY) < 0.01f) randomScaleY = initialScaleY * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
        if (Mathf.Abs(transform.localScale.z - randomScaleZ) < 0.01f) randomScaleZ = initialScaleZ * Random.Range(sizeMultiplierMin, sizeMultiplierMax);
        float xScaleNew = Mathf.Lerp(transform.localScale.x, randomScaleX, Random.Range(0.1f, 0.25f));
        float yScaleNew = Mathf.Lerp(transform.localScale.y, randomScaleY, Random.Range(0.1f, 0.25f));
        float zScaleNew = Mathf.Lerp(transform.localScale.z, randomScaleZ, Random.Range(0.1f, 0.25f));
        transform.localScale = Vector3.Slerp(transform.localScale, new Vector3(xScaleNew, yScaleNew, zScaleNew), 0.1f);
    }

    void AdjustHeightMap()
    {
        mainTextureOffset = Mathf.Sin(Time.time) * 0.001f;
        meshRenderer.material.mainTextureOffset = Vector2.one * mainTextureOffset;
    }
}