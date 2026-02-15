using Unity.Entities;
using UnityEngine;

class UnitAttackAuthoring : MonoBehaviour
{
    public float Range;
    public float Rate;
    public float Damage;
}

class UnitAttackAuthoringBaker : Baker<UnitAttackAuthoring>
{
    public override void Bake(UnitAttackAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new UnitAttack()
        {
            Damage = authoring.Damage, Rate = authoring.Rate, Range = authoring.Range
        });
    }
}
