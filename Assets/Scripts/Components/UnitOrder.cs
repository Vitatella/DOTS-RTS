using Unity.Entities;
using Unity.Mathematics;

public struct UnitOrder : IComponentData
{
    public float DistanceToReachPoint;
    public float3 DestinationPoint;
    public bool IsReachedDestinationPoint;
    public bool IsAttack;
}
