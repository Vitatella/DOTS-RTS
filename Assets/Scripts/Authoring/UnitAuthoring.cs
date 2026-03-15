using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

class UnitAuthoring : MonoBehaviour
{
    public int FractionIndex;
    public GameObject ShootingPoint;
}

class UnitAuthoringBaker : Baker<UnitAuthoring>
{
    public override void Bake(UnitAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new Unit()
        {
            FractionIndex = authoring.FractionIndex,

            ShootingPoint = GetEntity(authoring.ShootingPoint, TransformUsageFlags.Dynamic)
        });
    }
}

public struct Unit : IComponentData
{
    public int FractionIndex;
    public Entity ShootingPoint;
}
