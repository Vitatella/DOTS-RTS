using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class UnitMovementAuthoring : MonoBehaviour
{
    public float Speed;
    public float RotationSpeed;
}

class UnitMovementBaker : Baker<UnitMovementAuthoring>
{
    public override void Bake(UnitMovementAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new UnitMovement()
        {
            Speed = authoring.Speed,
            RotationSpeed = authoring.RotationSpeed,
        });
    }
}

struct UnitMovement : IComponentData
{
    public float Speed;
    public float RotationSpeed;
    public float3 DestinationPoint;

    public bool IsMoving;
    public bool CanMove;
    public bool CanRotate;
}
