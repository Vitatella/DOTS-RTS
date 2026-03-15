using Unity.Entities;
using UnityEngine;

public class AnimatorReference : IComponentData
{
    public Animator Animator { get; set; }

    public int IsMovingHash { get; set; }
    public int IsAttackHash { get; set; }
    public int IsDeadHash { get; set; }
}