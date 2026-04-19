using UnityEngine;
using UnityEngine.InputSystem;

public class GlowstickPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupRange = 3.5f;
    public LayerMask glowstickLayer;

    [Header("References")]
    public Camera playerCamera;
    public GlowstickThrower thrower;

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
            TryPickup();
    }

    void TryPickup()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Player camera not assigned!");
            return;
        }

        // Ray from exact center of screen
       

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
            {
                Debug.Log("Ray hit something, but wrong layer: " + hit.collider.gameObject.layer);
            }
            else
            {
                Debug.Log("Ray hit absolutely nothing");
            }


        Glowstick glowstick = hit.collider.GetComponentInParent<Glowstick>();

        if (glowstick == null)
        {
            Debug.Log("Hit object is not a glowstick");
            return;
        }

        if (!glowstick.canBePickedUp)
        {
            Debug.Log("Glowstick not ready for pickup");
            return;
        }

        thrower.glowstickCount++;
        Destroy(glowstick.gameObject);

        Debug.Log("Glowstick picked up!");
    }
}

