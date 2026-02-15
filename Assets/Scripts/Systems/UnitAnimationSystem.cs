using System.Diagnostics;
using Unity.Entities;

partial struct UnitAnimationSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (unitMovement, animatorReference, unitOrder) in SystemAPI.Query<RefRO<UnitMovement>, AnimatorReference, RefRO<UnitOrder>>())
        {
            animatorReference.Animator.SetBool("IsMoving", unitMovement.ValueRO.IsMoving);
            animatorReference.Animator.SetBool("IsAttack", unitOrder.ValueRO.IsAttack);
        }
    }
}
