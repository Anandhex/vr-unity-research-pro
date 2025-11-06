using System.Collections.Generic;
using UnityEngine;

public class LeverManager : MonoBehaviour
{
    public static LeverManager Instance { get; private set; }
    private static readonly List<XRLeverNormalized> levers = new();

    [Header("Global Range Rule")]
    [Range(0f, 1f)] public float minRequired = 0.4f;
    [Range(0f, 1f)] public float maxRequired = 0.6f;

    [Header("Glow Settings")]
    public Renderer targetObject;
    public Color glowColor = Color.yellow;
    [Range(0f, 10f)] public float glowIntensity = 2f;
    [Range(0.1f, 5f)] public float glowFadeSpeed = 2f;

    private Color originalColor;
    private float currentGlow = 0f; // current emission intensity target

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (targetObject != null)
            originalColor = targetObject.material.color;
    }

    void Update()
    {
        // 1️⃣ Update lever colors (controlled by global range)
        foreach (var lever in levers)
        {
            UpdateLeverColorByGlobalRange(lever);
        }

        // 2️⃣ Smooth glow transition based on all-in-range state
        bool allInRange = CheckAllLeversInRange();
        float targetGlow = allInRange ? 1f : 0f;
        Debug.Log(allInRange);
        currentGlow = Mathf.Lerp(currentGlow, targetGlow, Time.deltaTime * glowFadeSpeed);
        ApplyGlow(currentGlow);
    }

    private void UpdateLeverColorByGlobalRange(XRLeverNormalized lever)
    {
        if (lever.colorController == null) return;

        float value = lever.value;
        Color targetColor;
        // --- Outside range ---
        if (value < minRequired || value > maxRequired)
        {
            targetColor = lever.colorA;
        }
        // --- Inside range (smooth transition) ---
        else
        {
            float t = Mathf.InverseLerp(minRequired, maxRequired, value);
            targetColor = Color.Lerp(lever.colorA, lever.colorB, t);
        }

        lever.colorController.SetColor(targetColor);
    }

    private bool CheckAllLeversInRange()
    {
        foreach (var lever in levers)
        {
            if (lever.value < minRequired || lever.value > maxRequired)
                return false;
        }
        return true;
    }

    private void ApplyGlow(float strength)
    {
        if (targetObject == null) return;

        Material mat = targetObject.material;
        Color baseColor = Color.Lerp(originalColor, glowColor, strength);

        mat.color = baseColor;

        if (strength > 0.01f)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", glowColor * glowIntensity * strength);
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
        }
    }

    // --- Lever registration ---
    public static void RegisterLever(XRLeverNormalized lever)
    {
        if (!levers.Contains(lever))
            levers.Add(lever);
    }

    public static void UnregisterLever(XRLeverNormalized lever)
    {
        if (levers.Contains(lever))
            levers.Remove(lever);
    }

    public XRLeverNormalized GetLever(int index)
    {
        if (index < 0 || index >= levers.Count) return null;
        return levers[index];
    }
}
