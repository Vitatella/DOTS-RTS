using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

[WithNone(typeof(IsDeadTag))]
[BurstCompile]
public partial struct UnitsSeparationJob : IJobEntity
{
    [ReadOnly] public CollisionFilter Filter;
    [ReadOnly] public CollisionWorld CollisionWorld;
    public float MaxRepulsionSpeed;
    [ReadOnly] public ComponentLookup<IsDeadTag> IsDeadTagLookup;
    [ReadOnly] public ComponentLookup<UnitsSeparationShape> SeparationShapeLookup;
    [ReadOnly] public float DeltaTime;
    void Execute(ref LocalTransform transform, in UnitsSeparationShape separationShape, Entity entity)
    {
        var input = new PointDistanceInput
        {
            Position = transform.Position,
            MaxDistance = separationShape.Radius,
            Filter = Filter
        };

        NativeList<DistanceHit> allHits = new NativeList<DistanceHit>(Allocator.TempJob);
        if (CollisionWorld.CalculateDistance(input, ref allHits))
        {
            float3 repulsionVector = float3.zero;
            foreach (var hit in allHits)
            {
                if (hit.Entity == entity) continue;

                if (IsDeadTagLookup.HasComponent(hit.Entity) == false && SeparationShapeLookup.HasComponent(hit.Entity))
                {
                        float distanceSq = math.distancesq(hit.Position, transform.Position);
                        float3 direction = math.normalize(transform.Position - hit.Position);
                        float repulsionPower = 1 - distanceSq / (separationShape.Radius * separationShape.Radius);
                        repulsionVector += direction * repulsionPower * MaxRepulsionSpeed;
                }
            }
            repulsionVector.y = 0;
            transform.Position += repulsionVector * DeltaTime;
        }
        allHits.Dispose();
    }
}
