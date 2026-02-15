using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(CombatSystem))]
partial struct DamageSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
        EntityCommandBuffer ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

        state.Dependency = new DamageJob()
        {
            ECB = ecb
        }.ScheduleParallel(state.Dependency);
    }
}
