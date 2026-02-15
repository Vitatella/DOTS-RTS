using Unity.Entities;
using UnityEngine;

class HealthAuthoring : MonoBehaviour
{
    public float MaxHealth;
}

class HealthAuthoringBaker : Baker<HealthAuthoring>
{
    public override void Bake(HealthAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new HealthComponent()
        {
            CurrentHealth = authoring.MaxHealth,
            MaxHealth = authoring.MaxHealth
        });
        AddBuffer<DamageBufferElement>(entity);
    }
}
