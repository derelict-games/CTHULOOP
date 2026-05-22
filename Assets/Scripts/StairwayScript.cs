using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairwayScript : RyanBehaviour
{
    #region PARAMETERS
    //[Header("PARAMETERS")]
    public enum StairwayType { Solid, Hollow, Ramp }
    public StairwayType stairwayType;
    public enum MovementType { Smooth, Steppy }
    public MovementType movementType;
    #endregion

    #region STAIRWAY
    [Header("STAIRWAY")]
    float stairwayHeight;
    float stairwayWidth;
    float stairwayLength;
    float stairwayAngle;
    float stairwayHighOnPotenuse;
    #endregion

    #region STEPS
    [Header("STEPS")]
    float stepDepth;
    float stepHeight;
    float stepHeightAdjusted;
    GameObject[] steps;
    [SerializeField] int numberOfSteps;
    #endregion

    #region GAME OBJECTS
    [Header("GAME OBJECTS")]
    public Material stepMaterial;
    GameObject stairwayMaker;
    GameObject stairwayPlane;
    GameObject step;
    GameObject rectRep;
    #endregion


    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        FindStuff();
        DefaultValues();
        InterpretStairwayMaker();
        GenerateStairway();
        // HIDE PLANE
        if (stairwayType != StairwayType.Ramp) stairwayPlane.GetComponent<MeshRenderer>().enabled = false;

    }

    void FindStuff()
    {
        stairwayMaker = transform.Find("StairwayMaker").gameObject;
        stairwayPlane = stairwayMaker.transform.Find("StairwayPlane").gameObject;
        rectRep = stairwayMaker.transform.Find("RectRep").gameObject;
        step = transform.Find("Step").gameObject;
    }

    void DefaultValues()
    {
        if (stepDepth == 0) stepDepth = 0.5f;
        if (stepHeight == 0) stepHeight = 0.25f;
    }
    
    void InterpretStairwayMaker()
    {
        // STAIRWAY
        stairwayWidth = stairwayPlane.transform.localScale.x * 10;
        stairwayHighOnPotenuse = stairwayPlane.transform.lossyScale.z * 10;
        stairwayHeight = stairwayMaker.transform.localScale.y;
        stairwayLength = stairwayMaker.transform.localScale.z;
        stairwayAngle = Mathf.Atan(stairwayHeight / stairwayLength);
        // STEPS
        numberOfSteps = Mathf.RoundToInt(stairwayHeight / stepHeight) - 1;
        stepHeightAdjusted = stairwayHeight / (numberOfSteps +1);
        stepDepth = stairwayLength / (numberOfSteps);
    }

    void GenerateStairway()
    {
        // APPLY MATERIAL
        if (stepMaterial != null) step.GetComponent<MeshRenderer>().material = new Material(stepMaterial);
        steps = new GameObject[numberOfSteps];
        if (movementType is MovementType.Smooth) step.GetComponent<Collider>().enabled = false;
        if (movementType is MovementType.Steppy && stairwayType != StairwayType.Ramp) stairwayPlane.GetComponent<Collider>().enabled = false;
        if (stairwayType is StairwayType.Solid)
        {
            for (int i = 0; i < steps.Length; i++)
            {
                steps[i] = Instantiate(step, step.transform.position, step.transform.rotation, this.transform);
                //steps[i].transform.localScale = new Vector3(stairwayWidth, stepHeightAdjusted, stairwayLength - stepDepth * i);
                steps[i].transform.localScale = new Vector3(step.transform.localScale.x, stepHeightAdjusted, stairwayLength - stepDepth * i);
                steps[i].transform.localPosition = new Vector3(0, stepHeightAdjusted / 2 + stepHeightAdjusted * i, -steps[i].transform.localScale.z / 2);
                steps[i].GetComponent<MeshRenderer>().material.mainTextureOffset += new Vector2(RyanMethod.RandomSign() * Random.value, RyanMethod.RandomSign() * Random.value);
            }
        }
        if (stairwayType is StairwayType.Hollow)
        {
            for (int i = 0; i < steps.Length; i++)
            {
                steps[i] = Instantiate(step, step.transform.position, step.transform.rotation, this.transform);
                //steps[i].transform.localScale = new Vector3(stairwayWidth, stepHeightAdjusted, stepDepth);
                steps[i].transform.localScale = new Vector3(step.transform.localScale.x, stepHeightAdjusted, 0.25f);
                steps[i].transform.localPosition = new Vector3(0, stepHeightAdjusted / 2 + stepHeightAdjusted * i, stepDepth / 2 - stepDepth * (steps.Length - i));
                steps[i].GetComponent<MeshRenderer>().material.mainTextureOffset += new Vector2(RyanMethod.RandomSign() * Random.value, RyanMethod.RandomSign() * Random.value);
            }
        }
        DestroyImmediate(step);
        DestroyImmediate(rectRep);
        if (TryGetComponent<BridgeScript>(out BridgeScript _bridge)) _bridge.MoveStepsOffScreen();
    }
}