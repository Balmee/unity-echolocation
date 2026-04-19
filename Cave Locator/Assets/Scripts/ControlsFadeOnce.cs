using UnityEngine;

public class ControlsFadeOnce : MonoBehaviour
{
    [Header("Timing")]
    public float visibleDuration = 8f;
    public float fadeDuration = 1.5f;

    CanvasGroup canvasGroup;
    bool hasFaded = false;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
    }

    void Start()
    {
        Invoke(nameof(BeginFade), visibleDuration);
    }

    void BeginFade()
    {
        if (!hasFaded)
            StartCoroutine(FadeOut());
    }

    System.Collections.IEnumerator FadeOut()
    {
        hasFaded = true;

        float t = 0f;
        float startAlpha = canvasGroup.alpha;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
