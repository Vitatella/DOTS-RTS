using Unity.Entities;
using UnityEngine;

class UnitAuthoring : MonoBehaviour
{
    public int FractionIndex;
}

class UnitAuthoringBaker : Baker<UnitAuthoring>
{
    public override void Bake(UnitAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new Unit()
        {
            FractionIndex = authoring.FractionIndex
        });

    }
}

public struct Unit : IComponentData
{
    public int FractionIndex;
}
