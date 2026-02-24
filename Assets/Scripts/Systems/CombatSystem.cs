using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct CombatSystem : ISystem
{
    private ComponentLookup<LocalToWorld> _localToWorldLookup;
    private BufferLookup<DamageBufferElement> _damageBufferLookup;
    private ComponentLookup<Unit> _unitLookup;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _localToWorldLookup = state.GetComponentLookup<LocalToWorld>(true);
        _damageBufferLookup = state.GetBufferLookup<DamageBufferElement>(true);
        _unitLookup = state.GetComponentLookup<Unit>(true);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _localToWorldLookup.Update(ref state);
        _unitLookup.Update(ref state);

        var ecbSingleton = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        state.Dependency = 
        new CombatMovementJob()
        {
            LocalToWorldLookup = _localToWorldLookup
        }.ScheduleParallel(state.Dependency);

        _damageBufferLookup.Update(ref state);
        state.Dependency = new MeleeCombatJob()
        {
            LocalToWorldLookup = _localToWorldLookup,
            DamageBufferLookup = _damageBufferLookup,
            ECB = ecb

        }.ScheduleParallel(state.Dependency);

        state.Dependency = new RangedCombatJob()
        {
            LocalToWorldLookup = _localToWorldLookup,
            ECB = ecb,
            UnitLookup = _unitLookup,
        }.ScheduleParallel(state.Dependency);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
