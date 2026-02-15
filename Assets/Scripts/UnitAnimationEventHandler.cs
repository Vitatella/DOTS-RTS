using Unity.Entities;
using UnityEngine;

public class UnitAnimationEventHandler : MonoBehaviour
{
    [SerializeField] private UnitEntityBinding _entityBinding;
    private EntityManager _em;


    void Start()
    {
        _em = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    public void DealDamage()
    {
        if (_em.Exists(_entityBinding.Entity))
        {
            _em.AddComponent<AttackTag>(_entityBinding.Entity);
        }
    }
}
