using UnityEngine;
using UnityEngine.InputSystem;

public class Spinner : MonoBehaviour
{
    [SerializeField] private Transform targetObject;
    [SerializeField] private float rotateSpeed = 0.3f;

    private bool isRotating;

    void Update()
    {
        if (Camera.main == null || targetObject == null)
            return;


#if UNITY_EDITOR
        HandleMouse();
#else
        HandleTouch();
#endif
    }

    void HandleMouse()
    {
        if (Mouse.current == null)
            return;

        var mouse = Mouse.current;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            CheckHit(mouse.position.ReadValue());
        }

        if (isRotating && mouse.leftButton.isPressed)
        {
            RotateObject(mouse.delta.ReadValue());
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            isRotating = false;
        }
    }

    void HandleTouch()
    {
        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            CheckHit(touch.position.ReadValue());
        }

        if (isRotating && touch.press.isPressed)
        {
            RotateObject(touch.delta.ReadValue());
        }

        if (touch.press.wasReleasedThisFrame)
        {
            isRotating = false;
        }
    }

    void CheckHit(Vector2 position)
    {
        Ray ray = Camera.main.ScreenPointToRay(position);

        isRotating = Physics.Raycast(
            ray, out RaycastHit hit
        ) && hit.collider.gameObject == gameObject;
    }

    void RotateObject(Vector2 delta)
    {
        targetObject.Rotate(
            Vector3.up,
            -delta.x * rotateSpeed,
            Space.World
        );
    }
}



