using Unity.Entities;

public struct Projectile : IComponentData
{
    public Entity Target;
    public float Speed;
    public float Damage;
    public Entity TargetPoint;
}
