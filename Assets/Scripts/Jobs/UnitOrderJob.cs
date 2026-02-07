using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
partial struct UnitOrderJob : IJobEntity
{
    [ReadOnly] public ComponentLookup<LocalToWorld> L2WLookup;
    public void Execute(in LocalTransform transform, in TargetFinder targetFinder, ref UnitMovement movement, ref UnitOrder order)
    {
        if (order.IsReachedDestinationPoint == false)
        {
            if (math.distance(order.DestinationPoint, transform.Position) <= order.DistanceToReachPoint)
            {
                order.IsReachedDestinationPoint = true;
            }
            else
            {
                movement.DestinationPoint = order.DestinationPoint;
            }
        }
        else if (targetFinder.Target != Entity.Null)
        {
            if (L2WLookup.HasComponent(targetFinder.Target))
            {
                float3 targetPos = L2WLookup[targetFinder.Target].Position;
                movement.DestinationPoint = targetPos;
            }
        }

    }
}
