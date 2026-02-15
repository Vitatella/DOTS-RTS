using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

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
                movement.DestinationPoint = targetTransform.Position;
                if (math.distance(localTransform.Position, targetTransform.Position) > attack.Range)
                {
                    movement.CanMove = true;
                    movement.CanRotate = true;
                    order.IsAttack = false;
                }
                else
                {
                    order.IsAttack = true;
                    movement.CanRotate = true;
                    movement.CanMove = false;
                }
            }
        }
    }
}
