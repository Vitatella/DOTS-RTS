using System;
using UnityEngine;

public interface IInputService
{
    Vector2 MousePosition { get; }
    event Action MouseButtonDown;
    event Action MouseButtonUp;
    event Action RightMouseButtonUp;
}
