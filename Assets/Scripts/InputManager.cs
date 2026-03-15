using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Vector2 MousePosition { get; private set; }
    public Vector2 MoveDirection { get; private set; }

    public event Action<bool> ClearSelectionButtonPressed;
    public event Action<bool> SelectionButtonPressed;


    public void OnMouseMove(InputValue inputValue)
    {
        MousePosition = inputValue.Get<Vector2>();
    }

    public void OnSelect(InputValue inputValue)
    {
        SelectionButtonPressed?.Invoke(inputValue.isPressed);
    }

    public void OnClearSelection(InputValue inputValue)
    {
        ClearSelectionButtonPressed?.Invoke(inputValue.isPressed);
    }

    public void OnMove(InputValue inputValue)
    {
        MoveDirection = inputValue.Get<Vector2>();
    }
}
