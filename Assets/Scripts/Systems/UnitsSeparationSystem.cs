using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;

[UpdateAfter(typeof(UnitMovement))]
public partial struct UnitsSeparationSystem : ISystem
{
    private ComponentLookup<IsDeadTag> _isDeadLookup;
    private ComponentLookup<UnitsSeparationShape> _separationLookup;
    private CollisionFilter _filter;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _isDeadLookup = state.GetComponentLookup<IsDeadTag>(true);
        _separationLookup = state.GetComponentLookup<UnitsSeparationShape>(true);
        _filter = new CollisionFilter()
        {
            BelongsTo = ~7u,
            CollidesWith = 1 << 7,
            GroupIndex = 0
        };
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;

        _isDeadLookup.Update(ref state);
        _separationLookup.Update(ref state);

        float deltaTime = SystemAPI.Time.DeltaTime;
        float maxRepulsionSpeed = 1;


        state.Dependency = new UnitsSeparationJob()
        {
            CollisionWorld = physicsWorld,
            Filter = _filter,
            DeltaTime = deltaTime,
            IsDeadTagLookup = _isDeadLookup,
            MaxRepulsionSpeed = maxRepulsionSpeed,
            SeparationShapeLookup = _separationLookup
        }.ScheduleParallel(state.Dependency);
    }

}
