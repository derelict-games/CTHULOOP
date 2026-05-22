// This is an Editor script, place it in an Editor folder
using UnityEditor;
using UnityEngine;
using TMPro;

public class FindBrokenTextMeshPro : EditorWindow
{
    [MenuItem("Tools/Find Broken TextMeshPro")]
    public static void ShowWindow()
    {
        GetWindow<FindBrokenTextMeshPro>("Find Broken TextMeshPro");
    }

    void OnGUI()
    {
        if (GUILayout.Button("Find Broken TMPro Objects"))
        {
            FindObjectsWithMissingMaterials();
        }
    }

    void FindObjectsWithMissingMaterials()
    {
        TMP_Text[] textMeshes = FindObjectsOfType<TMP_Text>();
        Debug.Log($"Checking {textMeshes.Length} TextMeshPro objects...");

        foreach (TMP_Text tmProText in textMeshes)
        {
            if (tmProText == null) continue; // Skip if the object itself is destroyed

            // Check the main Font Asset
            if (tmProText.font == null)
            {
                //Debug.LogError($"TextMeshPro object '{tmProText.name}' ({tmProText.transform.GetHierarchyPath()}) has a missing Font Asset.", tmProText.gameObject);
            }
            else
            {
                // Check the Material assigned to the font asset
                if (tmProText.fontSharedMaterial == null)
                {
                    //Debug.LogError($"TextMeshPro object '{tmProText.name}' ({tmProText.transform.GetHierarchyPath()}) has a missing Shared Material on its Font Asset.", tmProText.gameObject);
                }
                else if (tmProText.fontSharedMaterial.shader == null)
                {
                    //Debug.LogError($"TextMeshPro object '{tmProText.name}' ({tmProText.transform.GetHierarchyPath()}) has a missing Shader on its Font Asset's Material.", tmProText.gameObject);
                }
            }

            // --- REVISED SECTION FOR SUBMESHES ---
            // TextMeshProUGUI manages submeshes internally and might not expose 'subMeshUIs' directly
            // Instead, the subMesh components that are children of the main text object can be checked.
            // This is less direct than accessing a property, but more robust.

            // Get all TMP_SubMeshUI components that are children of this GameObject
            TMP_SubMeshUI[] subMeshes = tmProText.GetComponentsInChildren<TMP_SubMeshUI>(true); // include inactive children

            foreach (TMP_SubMeshUI subMesh in subMeshes)
            {
                if (subMesh != null && subMesh.material == null)
                {
                    //Debug.LogError($"TextMeshProUGUI object '{tmProText.name}' ({tmProText.transform.GetHierarchyPath()}) has a missing SubMesh Material.", subMesh.gameObject);
                }
            }
            // --- END REVISED SECTION ---
        }
        Debug.Log("Finished checking TextMeshPro objects.");
    }
}

// Extension method to get hierarchy path (useful for debugging)
public static class TransformExtensions
{
    public static string GetHierarchyPath(this Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }
        return path;
    }
}
