using UnityEngine;
using System;
using System.Collections;

public class EchoReturnSystem : MonoBehaviour
{
    public static Action<float> OnEchoReturn; 
    // float = normalized proximity (0 = far, 1 = close)

    [Header("Echo Settings")]
    public Camera playerCamera;
    public float maxEchoDistance = 15f;
    public float speedOfSound = 20f; // gameplay-scaled

    public LayerMask environmentLayer;

    public void EmitEcho()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, maxEchoDistance, environmentLayer))
        {
            float distance = hit.distance;
            float delay = distance / speedOfSound;

            float proximity = 1f - Mathf.Clamp01(distance / maxEchoDistance);
            StartCoroutine(EchoReturn(delay, proximity));
        }
    }

    IEnumerator EchoReturn(float delay, float proximity)
    {
        yield return new WaitForSeconds(delay);
        OnEchoReturn?.Invoke(proximity);
    }
}
