using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[WithAll(typeof(RangedAttack), typeof(AttackTag))]
[BurstCompile]
public partial struct RangedCombatJob : IJobEntity
{
    [ReadOnly] public ComponentLookup<LocalToWorld> LocalToWorldLookup;
    [ReadOnly] public ComponentLookup<Unit> UnitLookup;

    public EntityCommandBuffer.ParallelWriter ECB;
    public void Execute(Entity entity, in LocalTransform localTransform, in UnitAttack attack, in TargetFinder targetFinder, in UnitOrder order, [ChunkIndexInQuery] int chunkIndex, RangedAttack rangedAttack)
    {
        if (targetFinder.Target != Entity.Null && order.IsAttack && LocalToWorldLookup.HasComponent(targetFinder.Target))
        {
            UnitLookup.TryGetComponent(targetFinder.Target, out Unit unit);

            float3 targetPos = LocalToWorldLookup[unit.ShootingPoint].Position;


            if (math.distancesq(localTransform.Position, targetPos) <= attack.Range * attack.Range)
            {
                Entity projectile = ECB.Instantiate(chunkIndex, rangedAttack.ProjectilePrefab);

                var spawnPosition = localTransform.Position + new float3(0, rangedAttack.ProjectileSpawnHeight, 0);

                float3 direction = math.normalize(targetPos - spawnPosition);
                quaternion rotation = quaternion.LookRotationSafe(direction, math.up());

                ECB.SetComponent(chunkIndex, projectile, LocalTransform.FromPositionRotation(spawnPosition, rotation));

                quaternion.LookRotationSafe(targetPos, math.up());


                ECB.SetComponent(chunkIndex, projectile, new Projectile
                {
                    Target = targetFinder.Target,
                    TargetPoint = unit.ShootingPoint,
                    Speed = rangedAttack.ProjectileSpeed,
                    Damage = attack.Damage
                });
            }
        }
        ECB.RemoveComponent<AttackTag>(chunkIndex, entity);
    }
}
