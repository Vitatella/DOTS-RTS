using Unity.Burst;
using Unity.Entities;
using Unity.Physics;

partial struct UnitMoverSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;
        var collisionFilter = new CollisionFilter()
        {
            BelongsTo = 1 << 7,
            CollidesWith = 1 << 7,
            GroupIndex = 0
        };
        MoveUnitsJob job = new MoveUnitsJob()
        {
            DeltaTime = SystemAPI.Time.DeltaTime,
            CollisionWorld = physicsWorld,
            CollisionFilter = collisionFilter
        };
        job.ScheduleParallel();
    }
}
