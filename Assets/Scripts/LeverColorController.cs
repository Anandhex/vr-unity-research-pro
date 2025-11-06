using UnityEngine;

public class LeverColorController : MonoBehaviour
{
    [Header("Materials & Renderer")]
    public Renderer sphereRenderer;
    public ParticleSystem particleSystem;
    public TrailRenderer trailRenderer;

    private ParticleSystem.MainModule particleMain;

    void Start()
    {
        if (particleSystem != null)
            particleMain = particleSystem.main;
    }

    public void SetColor(Color targetColor)
    {
        // --- Mesh Renderer ---
        if (sphereRenderer != null)
        {
            sphereRenderer.material.color = Color.Lerp(
                sphereRenderer.material.color,
                targetColor,
                Time.deltaTime * 5f
            );
        }

        // --- Particle System ---
        if (particleSystem != null)
        {
            var col = particleSystem.colorOverLifetime;
            col.enabled = true;
            col.color = new ParticleSystem.MinMaxGradient(targetColor);
        }

        // --- Trail Renderer ---
        if (trailRenderer != null)
        {
            trailRenderer.material.color = Color.Lerp(
                trailRenderer.material.color,
                targetColor,
                Time.deltaTime * 5f
            );
        }
    }
}
