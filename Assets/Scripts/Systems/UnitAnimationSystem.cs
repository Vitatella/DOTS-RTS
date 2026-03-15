using Unity.Entities;
using UnityEngine;


[UpdateAfter(typeof(UnitOrdersSystem))]
[UpdateAfter(typeof(DamageSystem))]
[UpdateAfter(typeof(UnitMoverSystem))]
partial struct UnitAnimationSystem : ISystem
{

    public void OnUpdate(ref SystemState state)
    {
        foreach (var (animatorRef, unitOrder, unitMovement, animatorCache, entity)
                 in SystemAPI.Query<AnimatorReference, RefRO<UnitOrder>, RefRO<UnitMovement>, RefRW<AnimatorCache>>()
                             .WithEntityAccess())
        {
            var animator = animatorRef.Animator;

            bool isDead = state.EntityManager.HasComponent<IsDeadTag>(entity);

            if (isDead)
            {
                if (animatorCache.ValueRO.IsMoving != false)
                {
                    animatorCache.ValueRW.IsMoving = false;
                    animator.SetBool(animatorRef.IsMovingHash, false);
                }
                if (animatorCache.ValueRO.IsAttacking != false)
                {
                    animatorCache.ValueRW.IsAttacking = false;
                    animator.SetBool(animatorRef.IsAttackHash, false);
                }
                if (animatorCache.ValueRO.IsDead != true)
                {
                    animatorCache.ValueRW.IsDead = true;
                    animator.SetBool(animatorRef.IsDeadHash, true);
                }
                continue;
            }

            bool moving = unitMovement.ValueRO.IsMoving;
            bool attacking = unitOrder.ValueRO.IsAttack;

            if (animatorCache.ValueRO.IsMoving != moving)
            {
                animatorCache.ValueRW.IsMoving = moving;
                animator.SetBool(animatorRef.IsMovingHash, moving);
            }
            if (animatorCache.ValueRO.IsAttacking != attacking)
            {
                animatorCache.ValueRW.IsAttacking = attacking;
                animator.SetBool(animatorRef.IsAttackHash, attacking);
            }
        }
    }
}
