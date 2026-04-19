using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class Glowstick : MonoBehaviour
{
    [Header("Light")]
    public Light glowLight;
    public float lifetime = 15f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip impactClip;

    [Header("Impact Settings")]
    public float minImpact = 0.5f;
    public float maxImpact = 10f;
    public float minVolume = 0.1f;

    [Header("Pickup")]
    public bool canBePickedUp = false;
    public float pickupDelay = 0.5f;

    Rigidbody rb;
    float startLightIntensity;

    Renderer rend;
    Material mat;
    Color baseEmission;

    float lastImpactTime;
    public float impactCooldown = 0.05f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // AudioSource setup (from CubeBounceSound from Week5)
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 25f;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;

        // Cache light
        if (glowLight != null)
            startLightIntensity = glowLight.intensity;

        // Cache material + emission
        rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            mat = rend.material;
            if (mat.HasProperty("_EmissionColor"))
                baseEmission = mat.GetColor("_EmissionColor");
        }

        StartCoroutine(FadeOut());
        StartCoroutine(EnablePickupAfterDelay());
    }

    IEnumerator EnablePickupAfterDelay()
    {
        yield return new WaitForSeconds(pickupDelay);
        canBePickedUp = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (impactClip == null || audioSource == null)
            return;

        if (Time.time - lastImpactTime < impactCooldown)
            return;

        float impact = collision.relativeVelocity.magnitude;
        if (impact < minImpact)
            return;

        lastImpactTime = Time.time;

        // Volume scaling (CubeBounceSound style)
        float volume = Mathf.Clamp(impact / maxImpact, minVolume, 1f);

        // Base pitch + surface adjustment
        float pitch = Random.Range(0.9f, 1.1f);

        if (collision.collider.CompareTag("Stone"))
            pitch *= 0.9f;
        else if (collision.collider.CompareTag("Metal"))
            pitch *= 1.3f;
        else if (collision.collider.CompareTag("Wood"))
            pitch *= 1.1f;

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(impactClip, volume);
    }

    IEnumerator FadeOut()
    {
        float t = 0f;

        while (t < lifetime)
        {
            t += Time.deltaTime;
            float normalized = t / lifetime;

            if (glowLight != null)
                glowLight.intensity = Mathf.Lerp(startLightIntensity, 0f, normalized);

            if (mat != null && mat.HasProperty("_EmissionColor"))
            {
                Color emission = baseEmission * (1f - normalized);
                mat.SetColor("_EmissionColor", emission);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}


