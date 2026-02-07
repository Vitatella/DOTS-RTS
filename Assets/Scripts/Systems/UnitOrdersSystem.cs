using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct UnitOrdersSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var l2wLookup = state.GetComponentLookup<LocalToWorld>(true);
        var job = new UnitOrderJob()
        {
            L2WLookup = l2wLookup,
        };
        job.ScheduleParallel();
    }
}

