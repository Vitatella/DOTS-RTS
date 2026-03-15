using Unity.Entities;

public struct AnimatorCache : IComponentData
{
    public bool IsDead { get; set; }
    public bool IsMoving { get; set; }
    public bool IsAttacking {  get; set; }
}
