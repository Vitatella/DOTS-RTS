using Unity.Entities;
using UnityEngine;

class UnitsSeparationShapeAuthoring : MonoBehaviour
{
    [field: SerializeField] public float PhysicalRadius;
}

class UnitsSeparationShapeAuthoringBaker : Baker<UnitsSeparationShapeAuthoring>
{
    public override void Bake(UnitsSeparationShapeAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new UnitsSeparationShape()
        {
            Radius = authoring.PhysicalRadius
        });
    }
}
