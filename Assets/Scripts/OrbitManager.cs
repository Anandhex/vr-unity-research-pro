using UnityEngine;

public class OrbitManager : MonoBehaviour
{
    [System.Serializable]
    public class OrbitingSphere
    {
        public Transform sphere;

        // Orbit parameters
        [HideInInspector] public float a, b;           // ellipse axes
        [HideInInspector] public float newA, newB;
        [HideInInspector] public float rotatingAngleY; // horizontal rotation
        [HideInInspector] public float rotatingAngleX; // vertical tilt
        [HideInInspector] public float t;             // lerp factor
        [HideInInspector] public float phaseOffset;   // starting angle
        [HideInInspector] public float theta;         // independent orbit angle
        [HideInInspector] public float yAmplitude;    // vertical motion height
        [HideInInspector] public float yFrequency;    // vertical motion speed
    }

    public Transform center;
    public OrbitingSphere[] orbitingSpheres;

    public float orbitSpeed = 1f;      // speed multiplier
    public float changeInterval = 5f;  // how often orbit changes

    private float timer = 0f;

    void Start()
    {
        foreach (var s in orbitingSpheres)
        {
            GenerateNewEllipse(s);
            s.a = s.newA;
            s.b = s.newB;
            s.theta = Random.Range(0f, Mathf.PI * 2f);
            s.phaseOffset = Random.Range(0f, Mathf.PI * 2f);
            s.t = 0f;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        // if (timer >= changeInterval)
        // {
        //     timer = 0f;
        //     foreach (var s in orbitingSpheres)
        //     {
        //         GenerateNewEllipse(s);
        //     }
        // }

        foreach (var s in orbitingSpheres)
        {
            // Advance individual orbit angle
            s.theta += orbitSpeed * Time.deltaTime;

            // Smoothly transition ellipse parameters
            s.t += Time.deltaTime / changeInterval;
            s.a = Mathf.Lerp(s.a, s.newA, s.t);
            s.b = Mathf.Lerp(s.b, s.newB, s.t);
            s.rotatingAngleY = Mathf.Lerp(s.rotatingAngleY, s.rotatingAngleY, s.t);
            s.rotatingAngleX = Mathf.Lerp(s.rotatingAngleX, s.rotatingAngleX, s.t);

            // Calculate orbit position
            float x = s.a * Mathf.Cos(s.theta + s.phaseOffset);
            float z = s.b * Mathf.Sin(s.theta + s.phaseOffset);

            // Vertical (Y) motion
            float y = s.yAmplitude * Mathf.Sin(s.theta * s.yFrequency + s.phaseOffset);

            Vector3 pos = new Vector3(x, y, z);

            // Apply rotation to tilt the orbit in 3D
            pos = Quaternion.Euler(s.rotatingAngleX, s.rotatingAngleY, 0) * pos;

            s.sphere.position = center.position + pos;
        }
    }

    private void GenerateNewEllipse(OrbitingSphere s)
    {
        s.newA = Random.Range(0.25f, 0.5f);
        s.newB = Random.Range(0.15f, 0.5f);

        s.rotatingAngleY = Random.Range(0f, 360f); // horizontal rotation
        s.rotatingAngleX = Random.Range(-20f, 20f); // vertical tilt
        s.yAmplitude = Random.Range(0.5f, 2f);     // vertical motion height
        s.yFrequency = Random.Range(0.5f, 2f);     // vertical motion speed
        s.t = 0f;
    }
}
