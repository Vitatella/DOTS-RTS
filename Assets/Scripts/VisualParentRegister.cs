using Unity.Entities;
using UnityEngine;

public class VisualParentRegister : MonoBehaviour
{
    void Start()
    {
        var world = World.DefaultGameObjectInjectionWorld;
        var entityManager = world.EntityManager;

        var entity = entityManager.CreateEntity();
        entityManager.AddComponentData(entity, new VisualSettings
        {
            GlobalVisualRoot = this.transform
        });

#if UNITY_EDITOR
        entityManager.SetName(entity, "VisualSettingsSingleton");
#endif
    }
}