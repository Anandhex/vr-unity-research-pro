using UnityEngine;

public class XRLeverNormalized : MonoBehaviour
{
    [Header("Reference")]
    public HingeJoint hinge;
    [Range(0, 1f)] public float value;

    [Header("Lever Type")]
    public LeverType leverType = LeverType.Private_Player1;

    [Header("Simulation")]
    public bool simulate = false;
    public float simulationSpeed = 0.5f;
    public float minSimValue = 0f;
    public float maxSimValue = 1f;
    private bool movingForward = true;

    private float minAngle;
    private float maxAngle;


    [Header("Color Settings")]
    public Color colorA = Color.red;
    public Color colorB = Color.green;

    [Header("Color Controller Reference")]
    public LeverColorController colorController;

    void Start()
    {
        if (hinge == null)
            hinge = GetComponent<HingeJoint>();

        minAngle = hinge.limits.min;
        maxAngle = hinge.limits.max;

        LeverManager.RegisterLever(this);
    }

    void OnDestroy()
    {
        LeverManager.UnregisterLever(this);
    }

    void Update()
    {
        if (simulate)
            SimulateLeverMotion();

        float currentAngle = hinge.angle;
        value = Mathf.InverseLerp(minAngle, maxAngle, currentAngle);
        value = Mathf.Clamp01(value);


    }

    private void SimulateLeverMotion()
    {
        if (movingForward)
        {
            value += simulationSpeed * Time.deltaTime;
            if (value >= maxSimValue)
                movingForward = false;
        }
        else
        {
            value -= simulationSpeed * Time.deltaTime;
            if (value <= minSimValue)
                movingForward = true;
        }

        float targetAngle = Mathf.Lerp(minAngle, maxAngle, value);
        transform.localRotation = Quaternion.Euler(0, 0, targetAngle);
    }
}
