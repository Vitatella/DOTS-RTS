using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class UnitsSelector : MonoBehaviour
{
    public event Action<Vector2> SelectionStarted;
    public event Action<Vector2> SelectionAreaChanged;
    public event Action SelectionEnd;

    private bool _isSelection;
    public Vector2 SelectionStartPoint {  get; private set; }
    public Vector2 SelectionEndPoint { get; private set; }
    

    private void Start()
    {
        Debug.Log(InputManager.Instance);
        InputManager.Instance.MouseButtonDown += OnMouseButtonDown;
        InputManager.Instance.MouseButtonUp += OnMouseButtonUp;
    }

    private void OnDestroy()
    {
        InputManager.Instance.MouseButtonDown -= OnMouseButtonDown;
        InputManager.Instance.MouseButtonUp -= OnMouseButtonUp;
    }


    private void OnMouseButtonDown()
    {
        Debug.Log("mouseDown");
        SelectionStartPoint = InputManager.Instance.MousePosition;
        SelectionStarted?.Invoke(SelectionStartPoint);
        _isSelection = true;
    }

    private void Update()
    {
        if (_isSelection)
        {
            SelectionEndPoint = InputManager.Instance.MousePosition;
            SelectionAreaChanged?.Invoke(SelectionEndPoint);
        }
    }

    private void OnMouseButtonUp()
    {
        Debug.Log("mouseUp");
        _isSelection = false;
        SelectionEnd?.Invoke();
        SelectUnitsInsideArea();
    }

    private void SelectUnitsInsideArea()
    {
        Vector2 leftBottomCorner = new Vector2(Mathf.Min(SelectionStartPoint.x, SelectionEndPoint.x), Mathf.Min(SelectionStartPoint.y, SelectionEndPoint.y));
        Vector2 rightTopCorner = new Vector2(Mathf.Max(SelectionStartPoint.x, SelectionEndPoint.x), Mathf.Max(SelectionStartPoint.y, SelectionEndPoint.y));
        Rect selectionArea = new Rect(leftBottomCorner, rightTopCorner - leftBottomCorner);
        Debug.Log($"{selectionArea.xMin}, {selectionArea.yMin},   {selectionArea.xMax}, {selectionArea.yMax}");

        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<Selection>().Build(entityManager);
        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        for (int i = 0; i < entityArray.Length; i++)
        {
            Debug.Log(i);
            entityManager.SetComponentEnabled<Selection>(entityArray[i], false);
        }

        query = new EntityQueryBuilder(Allocator.Temp).WithAll<LocalTransform, Unit>().Build(entityManager);
        entityArray = query.ToEntityArray(Allocator.Temp);

        NativeArray<LocalTransform> transforms = query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        for (int i = 0; i < transforms.Length; i++)
        {
            Vector2 screenUnitPosition = Camera.main.WorldToScreenPoint(transforms[i].Position);
            Debug.Log(screenUnitPosition);
            if (selectionArea.Contains(screenUnitPosition))
            {
                entityManager.SetComponentEnabled<Selection>(entityArray[i], true);
            }
        }
    }
}
