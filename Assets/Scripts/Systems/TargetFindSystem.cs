using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;

partial struct TargetFindSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;
        var unitLookup = state.GetComponentLookup<Unit>(true);

        float currentTime = (float)SystemAPI.Time.ElapsedTime;

        state.Dependency = new FindTarget()
        {
            CollisionWorld = physicsWorld,
            TargetFilter = CollisionFilter.Default,
            UnitLookup = unitLookup,
            CurrentTime = currentTime
        }.ScheduleParallel(state.Dependency);
    }

}

[BurstCompile]
partial struct FindTarget : IJobEntity
{
    [ReadOnly] public CollisionWorld CollisionWorld;
    [ReadOnly] public ComponentLookup<Unit> UnitLookup;
    [ReadOnly] public CollisionFilter TargetFilter;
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

                if (UnitLookup.HasComponent(hit.Entity))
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
