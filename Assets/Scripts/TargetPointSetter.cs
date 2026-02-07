using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using VContainer;

public class TargetPointSetter : MonoBehaviour
{
    [SerializeField] private GroundMousePositionFinder _groundMousePositionFinder;
    [SerializeField] private GameObject _targetPoint;
    [SerializeField] private UnitsSelector _selector;

    private IInputService _input;

    [Inject]
    public void Construct (IInputService input)
    {
        _input = input;
    }
    private void OnEnable()
    {
        _input.MouseButtonUp += OnMouseButtonUp;
    }

    private void OnDisable()
    {
        _input.MouseButtonUp -= OnMouseButtonUp;
    }

    private void OnMouseButtonUp()
    {
        if (_selector.IsUnitsSelected)
            SetTargetPosition();
    }

    public void SetTargetPosition()
    {
        SetTarget(_groundMousePositionFinder.GetGroundMousePosition());
        Debug.Log(_groundMousePositionFinder.GetGroundMousePosition().ToString());
    }

    public void SetTarget(Vector3 targetPoint)
    {
        Debug.Log("targetSet");
        _targetPoint.transform.position = targetPoint;
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<UnitMovement, Selection>().Build(entityManager);

        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        NativeArray<UnitMovement> unitMovementArray = query.ToComponentDataArray<UnitMovement>(Allocator.Temp);
        var destinationPoints = GenerateDestinationPoints(targetPoint, entityArray.Length);
        for (int i = 0; i < unitMovementArray.Length; i++)
        {
            UnitMovement unitMovement = unitMovementArray[i];
            unitMovement.DestinationPoint = destinationPoints[i];
            unitMovementArray[i] = unitMovement;
            entityManager.SetComponentData(entityArray[i], unitMovement);
        }
        entityArray.Dispose();
        unitMovementArray.Dispose();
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
            Debug.Log(positions[0]);
            while (positionIndex < unitsCount)
            {
                float anglePerRing = positionsOnRing < (unitsCount - positionIndex) ? 360f / positionsOnRing : 360f / (unitsCount - positionIndex);
                for (int i = 0; i < positionsOnRing; i++)
                {
                    float3 position = targetPosition + math.rotate(quaternion.RotateY(math.radians(anglePerRing * i)), new float3(ringRadius * currentRing, 0, 0));
                    positions[positionIndex] = position;
                    positionIndex++;
                    Debug.Log(position);
                    if (positionIndex == unitsCount) break;
                }
                currentRing++;
                positionsOnRing = (int)(positionsOnRing * ringUnitsIncreaseMultiplier);
            }
            return positions;
        }
    }
}
