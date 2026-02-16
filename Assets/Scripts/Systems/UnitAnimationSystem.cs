using System.Diagnostics;
using Unity.Entities;

[UpdateAfter(typeof(UnitOrdersSystem))]
[UpdateAfter(typeof(DamageSystem))]
[UpdateAfter(typeof(UnitMoverSystem))]
partial struct UnitAnimationSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (deathTag, animatorReference) in SystemAPI.Query<RefRO<IsDeadTag>, AnimatorReference>())
        {
            animatorReference.Animator.SetBool("IsMoving", false);
            animatorReference.Animator.SetBool("IsDead", true);
        }
        foreach (var (unitMovement, animatorReference, unitOrder) in SystemAPI.Query<RefRO<UnitMovement>, AnimatorReference, RefRO<UnitOrder>>().WithNone<IsDeadTag>())
        {
            animatorReference.Animator.SetBool("IsMoving", unitMovement.ValueRO.IsMoving);
            animatorReference.Animator.SetBool("IsAttack", unitOrder.ValueRO.IsAttack);
        }
    }
}
