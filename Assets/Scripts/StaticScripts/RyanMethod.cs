using System.ComponentModel;
using System.IO;
using UnityEngine;

public struct RyanMethod
{
    static bool showWarningLogs = GetComponentFromGameObject<DevScript>(FindGameObjectWithString("DEV")).showRyanMethodWarningLogs;
    //
    // Summary:
    //     Returns y = -a * (x - h)^2 + k.
    public static float Parabola(float a, float x, float h, float k)
    {
        return a * Mathf.Pow((x - h), 2) + k;
    }

    //
    // Summary:
    //     Rounds number to the desired amount of decimal places.
    //
    public static float RoundToDecimalPlaces(float number, int decimalPlaces)
    {
        float pow = Mathf.Pow(10, decimalPlaces);
        return (float)Mathf.Round((number * pow)) / pow;
    }

    //
    // Summary:
    //     Rounds Vector2 to the desired amount of decimal places.
    //
    public static Vector2 RoundToDecimalPlaces(Vector2 vector2, int decimalPlaces)
    {
        float pow = Mathf.Pow(10, decimalPlaces);
        for (int i = 0; i < 2; i++)
        {
            vector2[i] = (float)Mathf.Round((vector2[i] * pow)) / pow;
        }
        return vector2;
    }

    //
    // Summary:
    //     Rounds Vector3 to the desired amount of decimal places.
    //
    public static Vector3 RoundToDecimalPlaces(Vector3 vector3, int decimalPlaces)
    {
        float pow = Mathf.Pow(10, decimalPlaces);
        for (int i = 0; i < 3; i++)
        {
            vector3[i] = (float)Mathf.Round((vector3[i] * pow)) / pow;
        }
        return vector3;
    }

    //
    // Summary:
    //     Finds child of a specified GameObject with a specified tag.
    //
    public static GameObject FindChildWithTag(GameObject parentGameObject, string tag)
    {
        GameObject childObject = null;
        foreach (Transform child in parentGameObject.transform)
        {
            if (child.gameObject.CompareTag(tag)) childObject = child.gameObject;
        }
        return childObject;
    }

    //
    // Summary:
    //     Adds HDR intensity to an inputted color
    //
    public static Color ColorIntensity(Color color, float intensity)
    {
        float intensityFactor = Mathf.Pow(2, intensity);
        Color newColor = color *= intensityFactor;
        return newColor;
    }

    //
    // Summary:
    //     Finds Arctangent of a given Vector2
    //
    public static float FindArctangent(Vector2 coordinates)
    {
        float angle = 0;
        if (coordinates.magnitude > 0) angle = Mathf.Rad2Deg * Mathf.Atan(coordinates.y / coordinates.x);
        angle = Mathf.Abs(angle);
        if (coordinates.x > 0 && coordinates.y > 0) angle += 0; // 1ST QUADRANT
        if (coordinates.x < 0 && coordinates.y >= 0) angle = 180 - angle; // 2ND QUADRANT
        if (coordinates.x <= 0 && coordinates.y < 0) angle += 180; // 3RD QUADRANT
        if (coordinates.x > 0 && coordinates.y < 0) angle = 360 - angle; // 4TH QUADRANT
        return angle;
    }

    //
    // Summary:
    //     Counts amount of files in a given Assets/Resources folder
    //
    public static int CountFiles(string filePathWithinResourcesFolder)
    {
        string location = "Assets/Resources/" + filePathWithinResourcesFolder;
        int fileCount = Directory.GetFiles(location).Length;
        return fileCount;
    }

    //
    // Summary:
    //     Finds a GameObject in the scene with a given name. Doesn't freak out if it cannot find it.
    //
    public static GameObject FindGameObjectWithString(string gameObjectName)
    {
        GameObject gameObject = GameObject.Find(gameObjectName);
        try
        {
            Transform transform = gameObject.transform;
        }
        catch
        {
            if (showWarningLogs) Debug.LogWarning($"GameObject \"{gameObjectName}\" was not found! Whoops!! Whoopsie!!!");
        }
        return gameObject;
    }

    public static GameObject FindGameObjectWithString(Transform parentTransform, string gameObjectName)
    {
        GameObject gameObject = null;
        try
        {
            gameObject = parentTransform.Find(gameObjectName).gameObject;
        }
        catch
        {
            if (showWarningLogs) Debug.LogWarning($"GameObject \"{gameObjectName}\" was not found within \"{parentTransform}\"'s transform! Whoops!! Whoopsie!!!");
        }
        return gameObject;
    }

    //
    // Summary:
    //     Finds a given component in a given GameObject. Doesn't freak out if it cannot find it.
    //
    public static T GetComponentFromGameObject<T>(GameObject gameObject)
    {
        try
        {
            return gameObject.GetComponent<T>();
        }
        catch
        {
            if (showWarningLogs)
            {
                if (gameObject == null) Debug.LogWarning($"Cannot find [\"{typeof(T)}\"] because its GameObject is null! Whoops!! Whoopsie!!!");
                else Debug.LogWarning($"[\"{typeof(T)}\"] on [\"{gameObject}\"] was not found! Whoops!! Whoopsie!!!");
            }
            return default;
        }
    }

    //
    // Summary:
    //     Provides either 1 or -1 at random
    //
    public static float RandomSign()
    {
        float randomSign = Mathf.Sign(Random.Range(-1, 1));
        return randomSign;
    }
}