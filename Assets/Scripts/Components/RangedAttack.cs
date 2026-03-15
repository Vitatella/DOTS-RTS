using Unity.Entities;

public struct RangedAttack : IComponentData
{
    public Entity ProjectilePrefab;
    public float ProjectileSpawnHeight;
    public float ProjectileSpeed;
}
