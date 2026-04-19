using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class Echolocation : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pingClip;
    public AudioClip echoClip;

    [Header("Echolocation Settings")]
    public float maxDistance = 500f;
    public int rayCount = 64;
    public float baseEchoVolume = 0.8f;

    [Header("Surface Pitch Modifiers")]
    public float stonePitch = 0.85f;
    public float metalPitch = 1.35f;
    public float woodPitch  = 1.1f;

    [Header("Surface Volume Modifiers")]
    public float stoneVolume = 0.9f;
    public float metalVolume = 1.2f;
    public float woodVolume  = 0.8f;

    void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            EmitPing();
        }
    }

    void EmitPing()
    {
        // Main ping from player
        audioSource.PlayOneShot(pingClip, 1f);

        for (int i = 0; i < rayCount; i++)
        {
            float angle = (360f / rayCount) * i;
            Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;

            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, maxDistance))
            {
                StartCoroutine(PlayEcho(hit));
            }
        }
    }

    IEnumerator PlayEcho(RaycastHit hit)
    {
        float distance = hit.distance;

        // Speed of sound ≈ 343 m/s
        float delay = distance / 343f;
        yield return new WaitForSeconds(delay);

        // Distance-based shaping
        float volume = Mathf.Lerp(baseEchoVolume, 0.1f, distance / maxDistance);
        float pitch  = Mathf.Lerp(1.2f, 0.7f, distance / maxDistance);

        //  TAG-BASED SURFACE RESPONSE 
        if (hit.collider.CompareTag("Stone"))
        {
            pitch *= stonePitch;
            volume *= stoneVolume;
        }
        else if (hit.collider.CompareTag("Metal"))
        {
            pitch *= metalPitch;
            volume *= metalVolume;
        }
        else if (hit.collider.CompareTag("Wood"))
        {
            pitch *= woodPitch;
            volume *= woodVolume;
        }

        // Clamp safety
        volume = Mathf.Clamp01(volume);

        // Spawn echo at hit location
        AudioSource.PlayClipAtPoint(
            echoClip,
            hit.point,
            volume
        );
    }
}

