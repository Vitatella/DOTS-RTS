using Unity.Entities;
using UnityEngine;

class UnitVisualizationAuthoring : MonoBehaviour
{
    public GameObject Visual;
}

class UnitVisualizationAuthoringBaker : Baker<UnitVisualizationAuthoring>
{
    public override void Bake(UnitVisualizationAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponentObject(entity, new UnitVisualization()
        {
            VisualObjectPrefab = authoring.Visual
        });
    }
}
