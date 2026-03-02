using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;

partial struct TargetFindSystem : ISystem
{
    private ComponentLookup<Unit> _unitLookup;
    private ComponentLookup<IsDeadTag> _isDeadLookup;
    private CollisionFilter _collisionFilter;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _unitLookup = state.GetComponentLookup<Unit>(true);
        _isDeadLookup = state.GetComponentLookup<IsDeadTag>(true);
        _collisionFilter = new CollisionFilter()
        {
            BelongsTo = ~7u, 
            CollidesWith = 1 << 7,
            GroupIndex = 0
        };
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _unitLookup.Update(ref state);
        _isDeadLookup.Update(ref state);

        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;

        float currentTime = (float)SystemAPI.Time.ElapsedTime;

        state.Dependency = new FindTarget()
        {
            CollisionWorld = physicsWorld,
            TargetFilter = _collisionFilter,
            UnitLookup = _unitLookup,
            CurrentTime = currentTime,
            IsDeadTagLookup = _isDeadLookup,
        }.ScheduleParallel(state.Dependency);
    }

}

[WithNone(typeof(IsDeadTag))]
[BurstCompile]
partial struct FindTarget : IJobEntity
{
    [ReadOnly] public CollisionWorld CollisionWorld;
    [ReadOnly] public ComponentLookup<Unit> UnitLookup;
    [ReadOnly] public CollisionFilter TargetFilter;
    [ReadOnly] public ComponentLookup<IsDeadTag> IsDeadTagLookup;
    [ReadOnly] public float CurrentTime;
    void Execute(Entity entity, in LocalToWorld worldTransform, ref TargetFinder finder, in Unit unit)
    {
        if (finder.NextUpdateTime == 0)
        {
            float jitter = (entity.Index % 100) / 100f;
            finder.NextUpdateTime = CurrentTime + jitter;
            return;
        }

        if (finder.NextUpdateTime > CurrentTime) return;

        finder.NextUpdateTime = CurrentTime + 1.0f;
        if (finder.ForceTarget != Entity.Null)
        {
            finder.Target = finder.ForceTarget;
            return;
        }

        var input = new PointDistanceInput
        {
            Position = worldTransform.Position,
            MaxDistance = finder.SearchDistance,
            Filter = TargetFilter
        };

        NativeList<DistanceHit> allHits = new NativeList<DistanceHit>(Allocator.TempJob);
        if (CollisionWorld.CalculateDistance(input, ref allHits))
        {
            float closestDist = float.MaxValue;
            Entity closestEntity = Entity.Null;

            foreach (var hit in allHits)
            {
                if (hit.Entity == entity) continue;

                if (IsDeadTagLookup.HasComponent(hit.Entity) == false && UnitLookup.HasComponent(hit.Entity))
                {
                    var targetUnit = UnitLookup[hit.Entity];

                    if (targetUnit.FractionIndex != unit.FractionIndex)
                    {
                        if (hit.Distance < closestDist)
                        {
                            closestDist = hit.Distance;
                            closestEntity = hit.Entity;
                        }
                    }
                }
            }
            allHits.Dispose();
            finder.Target = closestEntity;
        }
    }
}
