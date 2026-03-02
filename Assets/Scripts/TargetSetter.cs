using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;
using UnityEngine.Windows;

public class TargetSetter : MonoBehaviour
{
    [SerializeField] private UnitsSelector _selector;
    [SerializeField] private UnitsManager _unitsManager;
    [SerializeField] private InputManager _input;
    [SerializeField] private GroundMousePositionFinder _groundMouseFinder;


    private World _world;

    private void Start()
    {
        _world = World.DefaultGameObjectInjectionWorld;
    }

    public void SetTargetPosition()
    {
        if (TrySetTargetToAttack() == false)
        {
            SetDestinationPoint(_groundMouseFinder.GetGroundMousePosition());
        }
    }

    private bool TrySetTargetToAttack()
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
        if (collisionWorld.CastRay(raycastInput, out Unity.Physics.RaycastHit hit))
        {
            if (entityManager.HasComponent<Unit>(hit.Entity) && entityManager.GetComponentData<Unit>(hit.Entity).FractionIndex != _unitsManager.FractionIndex)
            {
                SetTarget(hit.Entity);
                return true;
            }
            return false;
        }
        else
        {
            return false;
        }
    }

    public void SetDestinationPoint(Vector3 targetPoint)
    {
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<UnitOrder, Selection>().Build(entityManager);

        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        NativeArray<UnitOrder> unitMovementArray = query.ToComponentDataArray<UnitOrder>(Allocator.Temp);
        var destinationPoints = GenerateDestinationPoints(targetPoint, entityArray.Length);
        for (int i = 0; i < unitMovementArray.Length; i++)
        {
            UnitOrder unitOrder = unitMovementArray[i];
            unitOrder.DestinationPoint = destinationPoints[i];
            unitOrder.IsReachedDestinationPoint = false;
            unitMovementArray[i] = unitOrder;
            entityManager.SetComponentData(entityArray[i], unitOrder);
        }
        entityArray.Dispose();
        unitMovementArray.Dispose();
    }

    public void SetTarget(Entity target)
    {
        Debug.Log("trySetTarget");
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<UnitOrder, Selection, TargetFinder>().Build(entityManager);

        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        NativeArray<UnitOrder> unitMovementArray = query.ToComponentDataArray<UnitOrder>(Allocator.Temp);
        NativeArray<TargetFinder> targetFinderArray = query.ToComponentDataArray<TargetFinder>(Allocator.Temp);
        for (int i = 0; i < unitMovementArray.Length; i++)
        {
            Debug.Log("trySetTargetwherhehrgwe");
            UnitOrder unitOrder = unitMovementArray[i];
            unitOrder.IsReachedDestinationPoint = true;
            var targetFinder = targetFinderArray[i];
            targetFinder.ForceTarget = target;
            unitMovementArray[i] = unitOrder;
            entityManager.SetComponentData(entityArray[i], unitOrder);
            entityManager.SetComponentData(entityArray[i], targetFinder);
        }
        entityArray.Dispose();
        unitMovementArray.Dispose();
        targetFinderArray.Dispose();
    }

    private NativeArray<float3> GenerateDestinationPoints(float3 targetPosition, int unitsCount)
    {
        NativeArray<float3> positions = new NativeArray<float3>(unitsCount, Allocator.Temp);
        positions[0] = targetPosition;
        if (unitsCount == 1)
        {
            return positions;
        }
        else
        {
            float ringRadius = 1.5f;
            int positionsOnRing = 4;
            int positionIndex = 1;
            int currentRing = 1;
            float ringUnitsIncreaseMultiplier = 1.5f;
            while (positionIndex < unitsCount)
            {
                float anglePerRing = positionsOnRing < (unitsCount - positionIndex) ? 360f / positionsOnRing : 360f / (unitsCount - positionIndex);
                for (int i = 0; i < positionsOnRing; i++)
                {
                    float3 position = targetPosition + math.rotate(quaternion.RotateY(math.radians(anglePerRing * i)), new float3(ringRadius * currentRing, 0, 0));
                    positions[positionIndex] = position;
                    positionIndex++;
                    if (positionIndex == unitsCount) break;
                }
                currentRing++;
                positionsOnRing = (int)(positionsOnRing * ringUnitsIncreaseMultiplier);
            }
            return positions;
        }
    }
}
