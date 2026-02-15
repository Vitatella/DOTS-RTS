using Unity.Entities;
using UnityEngine;

class EntityBinding : MonoBehaviour
{
    public Entity Entity { get; set; }
}

class EntityBindingAuthoringBaker : Baker<EntityBinding>
{
    public override void Bake(EntityBinding authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        authoring.Entity = entity;
    }
}
