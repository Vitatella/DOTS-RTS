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
        var findTargetJob = new FindTarget()
        {
            CollisionWorld = physicsWorld,
            TargetFilter = CollisionFilter.Default,
            UnitLookup = unitLookup
        };
        findTargetJob.ScheduleParallel();
    }

}

[BurstCompile]
partial struct FindTarget : IJobEntity
{
    [ReadOnly] public CollisionWorld CollisionWorld;
    [ReadOnly] public ComponentLookup<Unit> UnitLookup;
    public CollisionFilter TargetFilter;
    void Execute(Entity entity, in LocalToWorld worldTransform, ref TargetFinder finder, in Unit unit)
    {
        var input = new PointDistanceInput
        {
            Position = worldTransform.Position,
            MaxDistance = finder.SearchDistance,
            Filter = TargetFilter
        };

        NativeList<DistanceHit> allHits = new NativeList<DistanceHit>(Allocator.Temp);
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
            finder.Target = closestEntity;
        }
    }
}
