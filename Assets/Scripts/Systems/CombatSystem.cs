using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct CombatSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbSingleton = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        float deltaTime = SystemAPI.Time.DeltaTime;
        var localTransformLookup = state.GetComponentLookup<LocalTransform>(true);

        state.Dependency = 
        new CombatMovementJob()
        {
            LocalTransformLookup = localTransformLookup
        }.ScheduleParallel(state.Dependency);

        var damageBufferLookup = state.GetBufferLookup<DamageBufferElement>(true);
        state.Dependency = new MeleeCombatJob()
        {
            LocalTransformLookup = localTransformLookup,
            DamageBufferLookup = damageBufferLookup,
            ECB = ecb

        }.ScheduleParallel(state.Dependency);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
