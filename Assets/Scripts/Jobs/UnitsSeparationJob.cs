using System.Diagnostics;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WithNone(typeof(IsDeadTag))]
[BurstCompile]
public partial struct UnitsSeparationJob : IJobEntity
{
    public float MaxRepulsionSpeed;
    [ReadOnly] public float DeltaTime;
    [ReadOnly] public NativeArray<LocalToWorld> AllUnitsTransforms;
    void Execute(ref LocalToWorld localToWorld, ref LocalTransform transform, in UnitsSeparationShape separationShape)
    {
        float3 repulsionVector = float3.zero;
        float squareDistance = separationShape.Radius * separationShape.Radius;
        foreach (var unitLocalToWorld in AllUnitsTransforms)
        {
            if (unitLocalToWorld.Position.Equals(localToWorld.Position)) continue;
            float distanceSq = math.distancesq(unitLocalToWorld.Position, transform.Position);
            if (distanceSq <= squareDistance)
            {
                float3 direction = math.normalize(transform.Position - unitLocalToWorld.Position);
                float repulsionPower = 1 - distanceSq / (squareDistance);
                repulsionVector += MaxRepulsionSpeed * repulsionPower * direction;
            }
        }
        repulsionVector.y = 0;
        transform.Position += repulsionVector * DeltaTime;
    }
}
