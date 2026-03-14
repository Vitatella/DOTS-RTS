using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;

[UpdateAfter(typeof(UnitMoverSystem))]
public partial struct UnitsSeparationSystem : ISystem
{
    private ComponentLookup<IsDeadTag> _isDeadLookup;
    private ComponentLookup<UnitsSeparationShape> _separationLookup;
    private CollisionFilter _filter;
    private EntityQuery _query;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _isDeadLookup = state.GetComponentLookup<IsDeadTag>(true);
        _separationLookup = state.GetComponentLookup<UnitsSeparationShape>(true);
        _query = state.GetEntityQuery(
        ComponentType.ReadOnly<UnitsSeparationShape>(),
        ComponentType.ReadOnly<LocalToWorld>());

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

        //NativeArray<UnitsSeparationShape> unitsSeparation = query.ToComponentDataArray<UnitsSeparationShape>(Allocator.Temp);
        NativeArray<LocalToWorld> localToWorldArray = _query.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);

        state.Dependency = new UnitsSeparationJob()
        {
            //CollisionWorld = physicsWorld,
            //Filter = _filter,
            DeltaTime = deltaTime,
            //IsDeadTagLookup = _isDeadLookup,
            MaxRepulsionSpeed = maxRepulsionSpeed,
            //SeparationShapeLookup = _separationLookup
            AllUnitsTransforms = localToWorldArray
        }.ScheduleParallel(state.Dependency);
    }

}
