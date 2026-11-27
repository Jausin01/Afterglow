using System;
using UnityEngine.InputSystem;
using UnityEngine;

public class SwipeInput : MonoBehaviour
{
    [SerializeField, Range(0.01f, 0.3f)] private float minSwipeFraction = 0.05f;

    public event Action<Vector2Int> Swiped;

    private Vector2 startPos;
    private bool isTracking;

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null)
        {
            return;
        }

        if (pointer.press.wasPressedThisFrame)
        {
            startPos = pointer.position.ReadValue();
            isTracking = true;
        }
        else if (pointer.press.wasReleasedThisFrame)
        {
            isTracking = false;
        }
        else if (isTracking && pointer.press.isPressed)
        {
            TryDetectSwipe(pointer.position.ReadValue());
        }

    }

    private void TryDetectSwipe(Vector2 currentPos)
    {
        Vector2 delta = currentPos - startPos;
        float minDistance = Mathf.Min(Screen.width, Screen.height) * minSwipeFraction;

        if (delta.magnitude < minDistance) return;

        isTracking = false;
        Swiped?.Invoke(GetDirection(delta));

    }

    private static Vector2Int GetDirection(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            return delta.x > 0f ? Vector2Int.right : Vector2Int.left;
        }

        return delta.y > 0f ? Vector2Int.up : Vector2Int.down;

    }

}
