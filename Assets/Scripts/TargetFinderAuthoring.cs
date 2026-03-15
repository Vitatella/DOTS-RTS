using Unity.Entities;
using UnityEngine;

class TargetFinderAuthoring : MonoBehaviour
{
    public float SearchDistance;
}

class TargetFinderAuthoringBaker : Baker<TargetFinderAuthoring>
{
    public override void Bake(TargetFinderAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new TargetFinder()
        {
            SearchDistance = authoring.SearchDistance
        });
    }
}

public struct TargetFinder : IComponentData
{
    public Entity Target;
    public Entity ForceTarget;
    public float SearchDistance;
    public float NextUpdateTime;
}
