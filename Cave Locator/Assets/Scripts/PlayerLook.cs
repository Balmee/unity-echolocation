using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Look Settings")]
    [Tooltip("Mouse sensitivity multiplier")]
    public float mouseSensitivity = 150f;

    [Tooltip("Maximum vertical look angle")]
    public float verticalClamp = 80f;

    float xRotation;
    bool isCursorLocked;

    Transform playerBody;

    void Awake()
    {
        playerBody = transform.parent;
        // Lock cursor immediately on Awake
        SetCursorLock(true);
    }

    void OnDisable()
    {
        SetCursorLock(false);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            SetCursorLock(true);
    }

    void Update()
    {
        HandleCursorToggle();

        if (!isCursorLocked || Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        // Vertical look (camera)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal look (player body)
        if (playerBody != null)
            playerBody.Rotate(Vector3.up * mouseX, Space.World);
        else
            transform.Rotate(Vector3.up * mouseX, Space.World);
    }

    void HandleCursorToggle()
    {
        // Unlock cursor with Escape
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetCursorLock(false);
        }
    }

    void SetCursorLock(bool locked)
    {
        isCursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

