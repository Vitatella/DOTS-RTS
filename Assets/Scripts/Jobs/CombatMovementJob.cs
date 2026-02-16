using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WithNone(typeof(IsDeadTag))]
[BurstCompile]
partial struct CombatMovementJob : IJobEntity
{
    [ReadOnly] public ComponentLookup<LocalTransform> LocalTransformLookup;

    public void Execute(in LocalTransform localTransform, in TargetFinder targetFinder, ref UnitMovement movement, ref UnitOrder order, in UnitAttack attack)
    {
        if (order.IsReachedDestinationPoint == false) return;
        if (targetFinder.Target != Entity.Null)
        {
            if (LocalTransformLookup.TryGetComponent(targetFinder.Target, out var targetTransform))
            {
                float distance = math.distance(localTransform.Position, targetTransform.Position);
                movement.DestinationPoint = targetTransform.Position;
                if (distance <= attack.Range * 0.8f || (order.IsAttack && distance <= attack.Range))
                {
                    order.IsAttack = true;
                    movement.CanRotate = true;
                    movement.CanMove = false;
                }
                else
                {
                    movement.CanMove = true;
                    movement.CanRotate = true;
                    order.IsAttack = false;
                }
            }
        }
        else
        {
            movement.CanMove = false;
            movement.CanRotate = true;
            order.IsAttack = false;
        }
    }
}
