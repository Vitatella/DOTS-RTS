using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[BurstCompile]
public partial struct ProjectileMovementJob : IJobEntity
{
    [ReadOnly] public float DeltaTime;
    [NativeDisableContainerSafetyRestriction]
    [ReadOnly] public ComponentLookup<LocalToWorld> LocalToWorldLookup;
    [ReadOnly] public float DistanceToDealDamage;
    [ReadOnly] public BufferLookup<DamageBufferElement> DamageBufferLookup;

    public EntityCommandBuffer.ParallelWriter ECB;

    public void Execute(in Projectile projectile, ref LocalTransform transform, Entity entity, [ChunkIndexInQuery] int chunkIndex)
    {
        if (projectile.Target != Entity.Null && LocalToWorldLookup.TryGetComponent(projectile.TargetPoint, out LocalToWorld targetTransform))
        {
            if (math.distancesq(transform.Position, targetTransform.Position) <= DistanceToDealDamage * DistanceToDealDamage)
            {
                if (DamageBufferLookup.HasBuffer(projectile.Target))
                {
                    Debug.Log("dealDamage");
                    ECB.AppendToBuffer(chunkIndex, projectile.Target, new DamageBufferElement()
                    {
                        Damage = projectile.Damage
                    });
                }
                ECB.DestroyEntity(chunkIndex, entity);
            }
            else
            {
                float3 direction = math.normalize(targetTransform.Position - transform.Position);
                transform.Position += DeltaTime * projectile.Speed * direction;
                transform.Rotation = quaternion.LookRotation(direction, math.up());
                Debug.Log(transform.Position);
            }
        }
        else
        {
            ECB.DestroyEntity(chunkIndex, entity);
        }
    }
}
