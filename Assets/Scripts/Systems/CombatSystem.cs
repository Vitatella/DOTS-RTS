using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct CombatSystem : ISystem
{
    private ComponentLookup<LocalTransform> _localTrasnformLookup;
    private BufferLookup<DamageBufferElement> _damageBufferLookup;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _localTrasnformLookup = state.GetComponentLookup<LocalTransform>(true);
        _damageBufferLookup = state.GetBufferLookup<DamageBufferElement>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _localTrasnformLookup.Update(ref state);

        var ecbSingleton = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        float deltaTime = SystemAPI.Time.DeltaTime;

        state.Dependency = 
        new CombatMovementJob()
        {
            LocalTransformLookup = _localTrasnformLookup
        }.ScheduleParallel(state.Dependency);

        _damageBufferLookup.Update(ref state);
        state.Dependency = new MeleeCombatJob()
        {
            LocalTransformLookup = _localTrasnformLookup,
            DamageBufferLookup = _damageBufferLookup,
            ECB = ecb

        }.ScheduleParallel(state.Dependency);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
