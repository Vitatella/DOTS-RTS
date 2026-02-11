using System.Diagnostics;
using Unity.Entities;

partial struct UnitAnimationSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (unitMovement, animatorReference) in SystemAPI.Query<RefRO<UnitMovement>, AnimatorReference>())
        {
            animatorReference.Animator.SetBool("IsMoving", unitMovement.ValueRO.IsMoving);
        }
    }
}
