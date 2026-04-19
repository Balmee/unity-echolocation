using UnityEngine;
using UnityEngine.InputSystem;

public class GlowstickThrower : MonoBehaviour
{
    public GameObject glowstickPrefab;
    public Transform throwPoint;

    public float throwForce = 12f;
    public float upwardForce = 4f;

    [Header("Inventory")]
    public int glowstickCount = 3;

    void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            TryThrow();
        }
    }

    void TryThrow()
    {
        if (glowstickCount <= 0 || glowstickPrefab == null || throwPoint == null)
            return;

        glowstickCount--;

        GameObject g = Instantiate(
            glowstickPrefab,
            throwPoint.position,
            Random.rotation
        );

        Rigidbody rb = g.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 force =
                transform.forward * throwForce +
                Vector3.up * upwardForce;

            rb.AddForce(force, ForceMode.Impulse);
        }
    }
}
