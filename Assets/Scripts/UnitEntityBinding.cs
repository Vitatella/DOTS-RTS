using Unity.Entities;
using UnityEngine;

public class UnitEntityBinding : MonoBehaviour
{
    private Entity _entity;
    public Entity Entity => _entity;

    public void SetEntity(Entity entity) => _entity = entity;
}
