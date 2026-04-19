using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioLowPassFilter))]
public class OccludedAudioSource : MonoBehaviour
{
    [Header("Occlusion")]
    public LayerMask occlusionLayers;
    public float checkInterval = 0.1f;

    [Header("Low-pass settings")]
    public float clearCutoff = 22000f;
    public float occludedCutoff = 900f;
    public float transitionSpeed = 8f;

    AudioSource source;
    AudioLowPassFilter lowPass;
    Transform listener;

    float targetCutoff;
    float timer;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        lowPass = GetComponent<AudioLowPassFilter>();

        source.spatialBlend = 1f;
        lowPass.cutoffFrequency = clearCutoff;

        listener = Camera.main.transform;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            UpdateOcclusion();
            timer = checkInterval;
        }

        lowPass.cutoffFrequency = Mathf.Lerp(
            lowPass.cutoffFrequency,
            targetCutoff,
            Time.deltaTime * transitionSpeed
        );
    }

    void UpdateOcclusion()
    {
        if (listener == null)
            return;

        Vector3 dir = listener.position - transform.position;
        float dist = dir.magnitude;

        if (Physics.Raycast(transform.position, dir.normalized, dist, occlusionLayers))
        {
            targetCutoff = occludedCutoff;
        }
        else
        {
            targetCutoff = clearCutoff;
        }
    }
}
