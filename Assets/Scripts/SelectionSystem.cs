using Unity.Burst;
using Unity.Entities;

partial struct SelectionSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {

    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

        foreach ((EnabledRefRW<Selection> selectionStatus, RefRW<Selection> selection) in SystemAPI.Query<EnabledRefRW<Selection>, RefRW<Selection>>().WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
        {
            ecb.SetEnabled(selection.ValueRW.VisualEntity, selectionStatus.ValueRO);
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {

    }
}

