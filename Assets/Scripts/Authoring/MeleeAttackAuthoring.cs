using Unity.Entities;
using UnityEngine;

class MeleeAttackAuthoring : MonoBehaviour
{
    
}

class MeleeAttackAuthoringBaker : Baker<MeleeAttackAuthoring>
{
    public override void Bake(MeleeAttackAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new MeleeAttackTag());
    }
}
