using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(UnitAnimationSystem))]
partial struct DeathSystem : ISystem
{

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
        EntityCommandBuffer ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);
        foreach (var (isDeadtag, entity) in SystemAPI.Query<RefRO<IsDeadTag>>().WithEntityAccess())
        {
            ecb.DestroyEntity(entity);
        }
    }
}
