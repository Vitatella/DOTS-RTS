using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct TargetFindSystem : ISystem
{


    private ComponentLookup<Unit> _unitLookup;
    private ComponentLookup<IsDeadTag> _isDeadLookup;
    private EntityQuery _query;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _unitLookup = state.GetComponentLookup<Unit>(true);
        _isDeadLookup = state.GetComponentLookup<IsDeadTag>(true);

        _query = state.GetEntityQuery(
        ComponentType.ReadOnly<Unit>(),
        ComponentType.ReadOnly<LocalToWorld>());
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        _unitLookup.Update(ref state);
        _isDeadLookup.Update(ref state);

        float currentTime = (float)SystemAPI.Time.ElapsedTime;

        NativeArray<LocalToWorld> localToWorldArray = _query.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);
        NativeArray<Entity> unitEntitesArray = _query.ToEntityArray(Allocator.TempJob);
        state.Dependency = new FindTarget()
        {
            AllUnitsEntities = unitEntitesArray,
            AllUnitsTransforms = localToWorldArray,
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
    [ReadOnly] public NativeArray<LocalToWorld> AllUnitsTransforms;
    [ReadOnly] public NativeArray<Entity> AllUnitsEntities;
    [ReadOnly] public ComponentLookup<Unit> UnitLookup;
    [ReadOnly] public ComponentLookup<IsDeadTag> IsDeadTagLookup;
    [ReadOnly] public float CurrentTime;
    void Execute(Entity entity, in LocalToWorld localToWorld, ref TargetFinder finder, in Unit unit)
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
        float squareSearchRange = finder.SearchDistance * finder.SearchDistance;

        float closestSquareDistance = float.MaxValue;
        Entity closestEntity = Entity.Null;

        for (int i = 0; i < AllUnitsTransforms.Length; i++)
        {
            if (AllUnitsTransforms[i].Position.Equals(localToWorld.Position)) continue;
            float distanceSq = math.distancesq(AllUnitsTransforms[i].Position, localToWorld.Position);
            if (distanceSq <= squareSearchRange)
            {
                if (IsDeadTagLookup.HasComponent(AllUnitsEntities[i]) == false && UnitLookup.HasComponent(AllUnitsEntities[i]))
                {
                    var targetUnit = UnitLookup[AllUnitsEntities[i]];

                    if (targetUnit.FractionIndex != unit.FractionIndex)
                    {
                        if (distanceSq < closestSquareDistance)
                        {
                            closestSquareDistance = distanceSq;
                            closestEntity = AllUnitsEntities[i];
                        }
                    }
                }
            }
            finder.Target = closestEntity;
        }
    }
}
