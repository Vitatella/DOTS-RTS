using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

[BurstCompile]
public partial struct DamageJob : IJobEntity
{
    public EntityCommandBuffer ECB;
    public void Execute(DynamicBuffer<DamageBufferElement> damageBuffer, ref HealthComponent health, Entity entity)
    {
        if (damageBuffer.IsEmpty) return;   
        foreach (DamageBufferElement item in damageBuffer)
        {
            health.CurrentHealth -= item.Damage;
            if (health.CurrentHealth <= 0) break;
        }
        health.CurrentHealth = math.clamp(health.CurrentHealth, 0, health.MaxHealth);
        damageBuffer.Clear();

        if (health.CurrentHealth == 0)
        {
            ECB.AddComponent(entity, new IsDeadTag());
        }
    }
}
