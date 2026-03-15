using Unity.Entities;
using Unity.Mathematics;

public struct UnitOrder : IComponentData
{
    public float DistanceToReachPoint { get; set; }
    public float3 DestinationPoint { get; set; }
    public bool IsReachedDestinationPoint { get; set; }
    public bool IsAttack { get; set; }
}
