using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using VContainer;

public class UnitsSelector : MonoBehaviour
{
    [SerializeField] private float _multipleSelectionMinRectSize = 50;
    [SerializeField] UnitsManager _unitsManager;
    [SerializeField] private InputManager _input;
    public event Action<Vector2> SelectionStarted;
    public event Action<Vector2> SelectionAreaChanged;
    public event Action SelectionEnd;
    public bool IsNewUnitsSelected { get; private set; }

    private bool _isSelection;
    public Vector2 SelectionStartPoint {  get; private set; }
    public Vector2 SelectionEndPoint { get; private set; }

    public bool IsUnitsSelected { get; private set; }

    private World _world;


    private void Start()
    {
        _world = World.DefaultGameObjectInjectionWorld;
    }

    public void StartSelection()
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

    public void FinishSelection()
    {
        _isSelection = false;
        SelectionEnd?.Invoke();
        if (Vector2.Distance(SelectionStartPoint, SelectionEndPoint) >= _multipleSelectionMinRectSize)
            SelectUnitsInsideArea();
        else
            SelectSingleUnit();
    }

    private void SelectUnitsInsideArea()
    {
        Rect selectionArea = new Rect(
            Mathf.Min(SelectionStartPoint.x, SelectionEndPoint.x),
            Mathf.Min(SelectionStartPoint.y, SelectionEndPoint.y),
            Mathf.Abs(SelectionStartPoint.x - SelectionEndPoint.x),
            Mathf.Abs(SelectionStartPoint.y - SelectionEndPoint.y)
        );

        IsNewUnitsSelected = false;

        EntityManager entityManager = _world.EntityManager;

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<LocalTransform, Unit>().WithNone<IsDeadTag>().Build(entityManager);
        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);

       NativeArray<LocalTransform> transforms = query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        
        if (transforms.Length == 0)
        {
            IsUnitsSelected = false;
            return;
        }
        for (int i = 0; i < transforms.Length; i++)
        {
            Vector2 screenUnitPosition = Camera.main.WorldToScreenPoint(transforms[i].Position);
            if (selectionArea.Contains(screenUnitPosition))
            {


                if (entityManager.GetComponentData<Unit>(entityArray[i]).FractionIndex == _unitsManager.FractionIndex)
                {
                    if (IsNewUnitsSelected == false)
                    {
                        ClearSelection();
                        IsUnitsSelected = true;
                        IsNewUnitsSelected = true;
                    }
                    entityManager.SetComponentEnabled<Selection>(entityArray[i], true);
                }
            }
        }

    }

    private void SelectSingleUnit()
    {
        IsNewUnitsSelected = false;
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
            if (entityManager.HasComponent<Unit>(hit.Entity) && entityManager.GetComponentData<Unit>(hit.Entity).FractionIndex == _unitsManager.FractionIndex)
            {
                ClearSelection();
                entityManager.SetComponentEnabled<Selection>(hit.Entity, true);
                IsUnitsSelected = true;
                IsNewUnitsSelected = true;
            }
        }
    }

    public void ClearSelection()
    {
        EntityManager entityManager = _world.EntityManager;

        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<Selection>().Build(entityManager);
        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        for (int i = 0; i < entityArray.Length; i++)
        {
            entityManager.SetComponentEnabled<Selection>(entityArray[i], false);
        }
        IsUnitsSelected = false;
    }
}
