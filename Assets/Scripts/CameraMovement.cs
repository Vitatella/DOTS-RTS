using System;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private InputManager _input;
    [SerializeField] private float _moveSpeed;
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
    }
    
    void Update()
    {
        _camera.transform.position += _moveSpeed * Time.deltaTime * new Vector3(_input.MoveDirection.x, 0, _input.MoveDirection.y);
    }
}
