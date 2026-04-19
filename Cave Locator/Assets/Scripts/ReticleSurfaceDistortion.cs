using UnityEngine;
using UnityEngine.UI;

public class ReticleSurfaceDistortion : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;

    [Header("Detection")]
    public float maxDistance = 8f;
    public LayerMask environmentLayer;

    [Header("Distortion")]
    public float maxStretch = 1.4f;
    public float wobbleAmount = 4f;

    [Header("Fade")]
    public float minAlpha = 0.25f;
    public float maxAlpha = 0.8f;

    RectTransform rect;
    Image image;
    Vector3 baseScale;
    float wobbleSeed;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        baseScale = rect.localScale;
        wobbleSeed = Random.value * 100f;
    }

    void Update()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        float proximity = 0f;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, environmentLayer))
        {
            proximity = 1f - Mathf.Clamp01(hit.distance / maxDistance);
        }

        ApplyDistortion(proximity);
    }

    void ApplyDistortion(float proximity)
    {
        // Stretch (feels like pressure)
        float stretch = Mathf.Lerp(1f, maxStretch, proximity);
        rect.localScale = new Vector3(
            baseScale.x * stretch,
            baseScale.y / stretch,
            baseScale.z
        );

        // Subtle wobble when close
        float wobble = Mathf.Sin(Time.time * wobbleAmount + wobbleSeed) * proximity;
        rect.localRotation = Quaternion.Euler(0f, 0f, wobble * 6f);

        // Alpha compression
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, proximity);
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
    }
}

