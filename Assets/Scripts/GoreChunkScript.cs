using UnityEngine;

public class GoreChunkScript : MonoBehaviour
{
    public float framesUntilDestroy = 60;
    public bool isGoreChunking;
    public MeshRenderer meshRenderer;
    public Rigidbody rb;
    public bool isGlass;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        if (!isGlass)
        {
            meshRenderer.enabled = false;
            rb.isKinematic = true;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (framesUntilDestroy < 0) Destroy(this.gameObject);
        if (isGoreChunking)
        {
            if (!meshRenderer.enabled) meshRenderer.enabled = true;
            framesUntilDestroy--;
        }
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void DoGoreChunkThings()
    {
        if (!(bool)rb) rb = GetComponent<Rigidbody>();
        if (!(bool)meshRenderer) meshRenderer = GetComponent<MeshRenderer>();
        isGoreChunking = true;
        rb.isKinematic = false;
        meshRenderer.enabled = true;
        transform.parent = null;
    }
}