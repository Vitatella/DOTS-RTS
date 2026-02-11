using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class EntityFollower : MonoBehaviour
{
    public GameObject prefab;
    public Entity entity;     
    public World world;         
    public EntityManager em;

    private Transform instance;  

    void Start()
    {
        world = World.DefaultGameObjectInjectionWorld;
        em = world.EntityManager;

        instance = Instantiate(prefab).transform;
    }

    void Update()
    {
        if (!em.Exists(entity))
            return;

        var lt = em.GetComponentData<LocalTransform>(entity);
        instance.position = lt.Position;
        instance.rotation = lt.Rotation;
        instance.localScale = new Vector3(lt.Scale, lt.Scale, lt.Scale);
    }
}
