using Unity.Entities;
using UnityEngine;

class RangedAttackAuthoring : MonoBehaviour
{
    public GameObject ProjectilePrefab;
    public float ProjectileSpeed;
    public float ProjectileSpawnHeight;
}

class RangedAttackAuthoringBaker : Baker<RangedAttackAuthoring>
{
    public override void Bake(RangedAttackAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new RangedAttack()
        {
            ProjectilePrefab = GetEntity(authoring.ProjectilePrefab, TransformUsageFlags.Dynamic),
            ProjectileSpeed = authoring.ProjectileSpeed,
            ProjectileSpawnHeight = authoring.ProjectileSpawnHeight,
        });
    }
}
