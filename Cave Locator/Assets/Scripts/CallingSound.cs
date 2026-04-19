using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CallingSound : MonoBehaviour
{
    [Header("Drip Timing")]
    public Vector2 dripInterval = new Vector2(1.2f, 3.5f);

    [Header("Sound Variation")]
    public float pitchVariation = 0.15f;
    public float volume = 0.7f;

    AudioSource source;
    float timer;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.spatialBlend = 1f; // 3D sound
        source.loop = false;
        ResetTimer();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            PlayDrip();
            ResetTimer();
        }
    }

    void PlayDrip()
    {
        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        source.volume = volume;
        source.PlayOneShot(source.clip);
    }

    void ResetTimer()
    {
        timer = Random.Range(dripInterval.x, dripInterval.y);
    }
}
