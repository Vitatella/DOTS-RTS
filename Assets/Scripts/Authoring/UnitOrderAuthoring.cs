using Unity.Collections;
using Unity.Entities;
using UnityEngine;

class UnitOrderAuthoring : MonoBehaviour
{
    public float DistanceToReachPoint;
}

class UnitOrderAuthoringBaker : Baker<UnitOrderAuthoring>
{
    public override void Bake(UnitOrderAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new UnitOrder()
        {
            DistanceToReachPoint = authoring.DistanceToReachPoint,
            IsReachedDestinationPoint = true
        });
    }
}
