using Unity.Burst;
using Unity.Entities;

partial struct UnitOrdersSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        new UnitOrderJob().ScheduleParallel();
    }
}

