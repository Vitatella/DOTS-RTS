using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct ProjectileMoveSystem : ISystem
{
    private ComponentLookup<LocalToWorld> _localToWorldLookup;
    private BufferLookup<DamageBufferElement> _damageBufferLookup;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _localToWorldLookup = state.GetComponentLookup<LocalToWorld>(true);
        _damageBufferLookup = state.GetBufferLookup<DamageBufferElement>(false);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _localToWorldLookup.Update(ref state);
        _damageBufferLookup.Update(ref state);
        var ecbSingleton = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
        state.Dependency = new ProjectileMovementJob()
        {
            LocalToWorldLookup = _localToWorldLookup,
            DamageBufferLookup = _damageBufferLookup,
            ECB = ecb,
            DeltaTime = SystemAPI.Time.DeltaTime,
            DistanceToDealDamage = 0.2f
        }.ScheduleParallel(state.Dependency);
    }
}
