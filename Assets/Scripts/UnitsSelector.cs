using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using VContainer;

public class UnitsSelector : MonoBehaviour
{
    [SerializeField] private float _multipleSelectionMinRectSize = 50;
    public event Action<Vector2> SelectionStarted;
    public event Action<Vector2> SelectionAreaChanged;
    public event Action SelectionEnd;

    private bool _isSelection;
    public Vector2 SelectionStartPoint {  get; private set; }
    public Vector2 SelectionEndPoint { get; private set; }

    public bool IsUnitsSelected { get; private set; }


    private IInputService _input;
    private World _world;

    [Inject]
    public void Construct(IInputService input)
    {
        _input = input;
    }

    [Inject]
    public void Construct(World world)
    {
        _world = world;
    }

    private void Start()
    {
        _input.MouseButtonDown += OnMouseButtonDown;
        _input.MouseButtonUp += OnMouseButtonUp;
        _input.RightMouseButtonUp += ClearSelection;
    }

    private void OnDestroy()
    {
        _input.MouseButtonDown -= OnMouseButtonDown;
        _input.MouseButtonUp -= OnMouseButtonUp;
        _input.RightMouseButtonUp -= ClearSelection;
    }


    private void OnMouseButtonDown()
    {
        SelectionStartPoint = _input.MousePosition;
        SelectionStarted?.Invoke(SelectionStartPoint);
        _isSelection = true;
    }

    private void Update()
    {
        if (_isSelection)
        {
            SelectionEndPoint = _input.MousePosition;
            SelectionAreaChanged?.Invoke(SelectionEndPoint);
        }
    }

    private void OnMouseButtonUp()
    {
        _isSelection = false;
        SelectionEnd?.Invoke();
        Debug.Log(Vector2.Distance(SelectionStartPoint, SelectionEndPoint));
        if (Vector2.Distance(SelectionStartPoint, SelectionEndPoint) >= _multipleSelectionMinRectSize)
            SelectUnitsInsideArea();
        else
            SelectSingleUnit();
    }

    private void SelectUnitsInsideArea()
    {
        Vector2 leftBottomCorner = new Vector2(Mathf.Min(SelectionStartPoint.x, SelectionEndPoint.x), Mathf.Min(SelectionStartPoint.y, SelectionEndPoint.y));
        Vector2 rightTopCorner = new Vector2(Mathf.Max(SelectionStartPoint.x, SelectionEndPoint.x), Mathf.Max(SelectionStartPoint.y, SelectionEndPoint.y));



        Rect selectionArea = new Rect(leftBottomCorner, rightTopCorner - leftBottomCorner);
        Debug.Log($"{selectionArea.xMin}, {selectionArea.yMin},   {selectionArea.xMax}, {selectionArea.yMax}");

        EntityManager entityManager = _world.EntityManager;

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<LocalTransform, Unit>().Build(entityManager);
        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);

        NativeArray<LocalTransform> transforms = query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        for (int i = 0; i < transforms.Length; i++)
        {
            Vector2 screenUnitPosition = Camera.main.WorldToScreenPoint(transforms[i].Position);
            Debug.Log(screenUnitPosition);
            if (selectionArea.Contains(screenUnitPosition))
            {
                entityManager.SetComponentEnabled<Selection>(entityArray[i], true);
                IsUnitsSelected = true; 
            }
        }
    }

    private void SelectSingleUnit()
    {
        EntityManager entityManager = _world.EntityManager;
        EntityQuery entityQuery = entityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
        PhysicsWorldSingleton physicsWorldSingleton = entityQuery.GetSingleton<PhysicsWorldSingleton>();
        CollisionWorld collisionWorld = physicsWorldSingleton.CollisionWorld;
        UnityEngine.Ray ray = Camera.main.ScreenPointToRay(_input.MousePosition);
        int unitsLayer = 7;
        RaycastInput raycastInput = new()
        {
            Start = ray.GetPoint(0),
            End = ray.GetPoint(9999),
            Filter = new CollisionFilter()
            {
                BelongsTo = ~0u,
                CollidesWith = 1u << unitsLayer,
                GroupIndex = 0
            }
        };
        if (collisionWorld.CastRay(raycastInput,out Unity.Physics.RaycastHit hit))
        {
            entityManager.HasComponent<Unit>(hit.Entity);
            entityManager.SetComponentEnabled<Selection>(hit.Entity, true);
            IsUnitsSelected = true;
        }
    }

    private void ClearSelection()
    {
        EntityManager entityManager = _world.EntityManager;

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<Selection>().Build(entityManager);
        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        for (int i = 0; i < entityArray.Length; i++)
        {
            Debug.Log(i);
            entityManager.SetComponentEnabled<Selection>(entityArray[i], false);
        }
        IsUnitsSelected = false;
    }
}
