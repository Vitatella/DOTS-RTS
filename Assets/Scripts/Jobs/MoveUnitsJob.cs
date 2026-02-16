using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

[WithNone(typeof(IsDeadTag))]
partial struct MoveUnitsJob : IJobEntity
{
    [ReadOnly] public CollisionWorld CollisionWorld;
    [ReadOnly] public CollisionFilter CollisionFilter;
    public float DeltaTime;

    public void Execute(ref LocalTransform transform, ref UnitMovement unitMovement)
    {
        float3 targetPosition = unitMovement.DestinationPoint;

        float3 directionToTarget = math.normalize(targetPosition - transform.Position);
        float3 currentForward = math.mul(transform.Rotation, new float3(0, 0, 1));
        float angle = math.degrees(math.acos(math.clamp(math.dot(currentForward, directionToTarget), -1f, 1f)));

        if (unitMovement.CanRotate)
        {
            quaternion nextRotation = math.slerp(transform.Rotation, quaternion.LookRotation(directionToTarget, math.up()), unitMovement.RotationSpeed * DeltaTime);
            transform.Rotation = nextRotation;
            transform.Rotation.value.x = 0;
            transform.Rotation.value.z = 0;
        }
        if (unitMovement.CanMove)
        {
            if (angle <= 30f)
            {
                if (math.distance(targetPosition, transform.Position) > 1)
                {
                    var forward = math.mul(transform.Rotation, new float3(0, 0, 1));
                    RaycastInput input = new RaycastInput()
                    {
                        Start = transform.Position,
                        End = transform.Position + forward * 1,
                        Filter = CollisionFilter
                    };
                    if (CollisionWorld.CastRay(input, out RaycastHit hit) == false)
                    {
                        transform.Position += DeltaTime * unitMovement.Speed * math.normalize(targetPosition - transform.Position);
                        unitMovement.IsMoving = true;
                    }
                    else
                    {
                        unitMovement.IsMoving = false;
                    }
                }
                else
                {
                    unitMovement.IsMoving = false;
                }
            }
            else
            {
                unitMovement.IsMoving = false;
            }
        }
        else
        {
            unitMovement.IsMoving = false;
        }
    }
}