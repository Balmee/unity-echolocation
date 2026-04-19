using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReticleEchoDistortion : MonoBehaviour
{
    [Header("Distortion")]
    public float maxScale = 1.6f;
    public float distortionDuration = 0.2f;

    [Header("Visuals")]
    public Color echoColor = new Color(0.7f, 1f, 1f, 1f);
    public Color idleColor = new Color(1f, 1f, 1f, 0.3f);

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
        EchoReturnSystem.OnEchoReturn += OnEcho;
    }

    void OnDisable()
    {
        EchoReturnSystem.OnEchoReturn -= OnEcho;
    }

    void OnEcho(float proximity)
    {
        StopAllCoroutines();
        StartCoroutine(EchoDistort(proximity));
    }

    IEnumerator EchoDistort(float proximity)
    {
        float strength = Mathf.Lerp(1f, maxScale, proximity);
        image.color = echoColor;

        float t = 0f;
        while (t < distortionDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin((t / distortionDuration) * Mathf.PI);

            rect.localScale = Vector3.Lerp(
                baseScale,
                baseScale * strength,
                k
            );

            yield return null;
        }

        rect.localScale = baseScale;
        image.color = idleColor;
    }
}

