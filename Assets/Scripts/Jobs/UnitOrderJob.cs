using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
partial struct UnitOrderJob : IJobEntity
{
    public void Execute(in LocalTransform transform, in TargetFinder targetFinder, ref UnitMovement movement, ref UnitOrder order)
    {
        if (order.IsReachedDestinationPoint == false)
        {
            order.IsAttack = false;
            if (math.distance(order.DestinationPoint, transform.Position) <= order.DistanceToReachPoint)
            {
                order.IsReachedDestinationPoint = true;
            }
            else
            {
                movement.DestinationPoint = order.DestinationPoint;
                movement.CanRotate = true;
                movement.CanMove = true;
            }
        }
        else
        {
            movement.CanMove = false;
        }
    }
}
