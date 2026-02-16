using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
partial struct VisualObjectPositionSyncSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (localTransform, unitVisual) in SystemAPI.Query<RefRO<LocalTransform>, UnitVisualization>())
        {
            if (unitVisual.VisualObject == null) continue;
            unitVisual.VisualObject.transform.position = localTransform.ValueRO.Position;
            unitVisual.VisualObject.transform.rotation = localTransform.ValueRO.Rotation;
        }
    }

}
