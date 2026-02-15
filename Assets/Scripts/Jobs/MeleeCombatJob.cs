using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WithAll(typeof(MeleeAttackTag))]
[BurstCompile] 
public partial struct MeleeCombatJob : IJobEntity
{
    public float DeltaTime;
    [ReadOnly] public ComponentLookup<LocalTransform> LocalTransformLookup;
    [ReadOnly] public BufferLookup<DamageBufferElement> DamageBufferLookup;

    public EntityCommandBuffer.ParallelWriter ECB;
    void Execute(AttackTag attackTag, Entity entity, in LocalTransform localTransform, in UnitAttack attack, in TargetFinder targetFinder, in UnitOrder order, [ChunkIndexInQuery] int chunkIndex)
    {
        if (order.IsAttack && LocalTransformLookup.HasComponent(targetFinder.Target))
        {
            float3 targetPos = LocalTransformLookup[targetFinder.Target].Position;
            if (math.distancesq(localTransform.Position, targetPos) <= attack.Range * attack.Range)
            {
                if (DamageBufferLookup.HasBuffer(targetFinder.Target))
                {
                    ECB.AppendToBuffer(chunkIndex, targetFinder.Target, new DamageBufferElement { Damage = attack.Damage });
                }
            }
        }
        ECB.RemoveComponent<AttackTag>(chunkIndex, entity);
    }
}