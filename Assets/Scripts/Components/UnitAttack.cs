using Unity.Entities;

public struct UnitAttack : IComponentData
{
    public float Range;
    public float Rate;
    public float Damage;
}
