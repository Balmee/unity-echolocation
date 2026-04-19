using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReticlePulse : MonoBehaviour
{
    [Header("Pulse Settings")]
    public float pulseScale = 1.8f;
    public float pulseDuration = 0.25f;

    [Header("Visuals")]
    public Color pulseColor = new Color(0.7f, 1f, 1f, 1f);
    public Color idleColor = new Color(1f, 1f, 1f, 0.4f);

    RectTransform rect;
    Image image;
    Vector3 baseScale;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        baseScale = rect.localScale;
    }

    void OnEnable()
    {
        EcholocationPulse.OnPulse += Pulse;
    }

    void OnDisable()
    {
        EcholocationPulse.OnPulse -= Pulse;
    }

    void Pulse()
    {
        StopAllCoroutines();
        StartCoroutine(PulseRoutine());
    }

    IEnumerator PulseRoutine()
    {
        float t = 0f;

        image.color = pulseColor;

        while (t < pulseDuration)
        {
            t += Time.deltaTime;
            float k = t / pulseDuration;

            rect.localScale = Vector3.Lerp(
                baseScale,
                baseScale * pulseScale,
                Mathf.SmoothStep(0, 1, k)
            );

            yield return null;
        }

        rect.localScale = baseScale;
        image.color = idleColor;
    }
}
