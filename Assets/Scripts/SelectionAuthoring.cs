using Unity.Entities;
using UnityEngine;

class SelectionAuthoring : MonoBehaviour
{
    public GameObject VisualObject;
}

class SelectionBaker : Baker<SelectionAuthoring>
{
    public override void Bake(SelectionAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new Selection()
        {
            VisualEntity = GetEntity(authoring.VisualObject, TransformUsageFlags.Dynamic)
        });
       

        SetComponentEnabled<Selection>(entity, false);

    }
}

public struct Selection : IComponentData, IEnableableComponent
{
    public Entity VisualEntity;
}