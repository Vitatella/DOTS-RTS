using System;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

public class InputService : IInputService, ITickable
{
    public Vector2 MousePosition => Mouse.current.position.ReadValue();
    public event Action MouseButtonDown;
    public event Action MouseButtonUp;
    public event Action RightMouseButtonUp;

    public void Tick()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            MouseButtonDown?.Invoke();

        if (Mouse.current.leftButton.wasReleasedThisFrame)
            MouseButtonUp?.Invoke();

        if (Mouse.current.rightButton.wasReleasedThisFrame)
            RightMouseButtonUp?.Invoke();
    }
}
