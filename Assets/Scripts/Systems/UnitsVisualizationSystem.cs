using Unity.Entities;
using UnityEngine;
using Unity.VisualScripting;

[UpdateInGroup(typeof(PresentationSystemGroup))]
public partial struct UnitsVisualizationSystem : ISystem
{

    public void OnCreate(ref SystemState state)
    {
    }

    public void OnUpdate(ref SystemState state)
    {
        foreach (var (unitVisual, entity) in SystemAPI.Query<UnitVisualization>().WithNone<AnimatorReference>().WithEntityAccess())
        {
            if (!SystemAPI.ManagedAPI.HasSingleton<VisualSettings>()) return;
            var settings = SystemAPI.ManagedAPI.GetSingleton<VisualSettings>();
            var parent = settings.GlobalVisualRoot;

            var playerVisualGameObject = UnityEngine.Object.Instantiate(unitVisual.VisualObjectPrefab, parent);

            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

            unitVisual.VisualObject = playerVisualGameObject;
            ecb.AddComponent(entity, new AnimatorReference()
            {
                Animator = playerVisualGameObject.GetComponent<Animator>(),
                IsMovingHash = Animator.StringToHash("IsMoving"),
                IsAttackHash = Animator.StringToHash("IsAttack"),
                IsDeadHash = Animator.StringToHash("IsDead")
            });
            ecb.AddComponent(entity, new AnimatorCache());
            playerVisualGameObject.GetComponent<UnitEntityBinding>().SetEntity(entity);

        }
    }
}
