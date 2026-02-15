using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct MoveUnitsJob : IJobEntity
{
    public float DeltaTime;

    public void Execute(ref LocalTransform transform, ref UnitMovement unitMovement, ref PhysicsVelocity physicsVelocity)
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
                    physicsVelocity.Linear = math.normalize(targetPosition - transform.Position) * unitMovement.Speed;
                    physicsVelocity.Linear.y = 0;
                    unitMovement.IsMoving = true;
                }
                else
                {
                    physicsVelocity.Linear = float3.zero;
                    unitMovement.IsMoving = false;
                }
            }
            else
            {
                physicsVelocity.Linear = float3.zero;
                unitMovement.IsMoving = false;
            }
        }
        else
        {
            physicsVelocity.Linear = float3.zero;
            unitMovement.IsMoving = false;
        }
    }
}