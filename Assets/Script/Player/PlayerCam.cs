using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerCam : MonoBehaviour
{
    public Transform head;
    public Transform cam;
    public Transform playerBody;

    [ReadOnly] public float sensX = 0.2f;
    [ReadOnly] public float sensY = 0.2f;
    [ReadOnly] public float maxVertAngle = 90;

    float xRot;
    float yRot;

    [ReadOnly] public bool focused = true;

    void Update()
    {
        if (focused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Look();
        } else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void Look()
    {
        Vector2 mouseDelta = Pointer.current.delta.ReadValue();

        float mouseX = mouseDelta.x * sensX;
        float mouseY = mouseDelta.y * sensY;

        yRot += mouseX;

        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -maxVertAngle, maxVertAngle);

        transform.localRotation = Quaternion.Euler(xRot, yRot, 0f);
    }
}
