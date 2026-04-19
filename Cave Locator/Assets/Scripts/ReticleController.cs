using UnityEngine;
using UnityEngine.UI;

public class ReticleController : MonoBehaviour
{
    public Image reticleImage;
    public Camera playerCamera;
    public float range = 5f;
    public LayerMask glowstickLayer;

    Color idleColor = new Color(1f, 1f, 1f, 0.4f);
    Color activeColor = new Color(0.5f, 1f, 0.5f, 0.9f);

    void Update()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, range, glowstickLayer))
            reticleImage.color = activeColor;
        else
            reticleImage.color = idleColor;
    }
}
