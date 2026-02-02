using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public class TargetPointSetter : MonoBehaviour
{
    [SerializeField] private GroundMousePositionFinder _groundMousePositionFinder;
    [SerializeField] private GameObject _targetPoint;
    //private void OnEnable()
    //{
    //    InputManager.Instance.MouseButtonDown += OnMouseButtonDown;
    //    InputManager.Instance.MouseButtonUp += OnMouseButtonUp;
    //}

    //private void OnDisable()
    //{
    //    InputManager.Instance.MouseButtonDown -= OnMouseButtonDown;
    //    InputManager.Instance.MouseButtonUp -= OnMouseButtonUp;
    //}

    public void SetTargetPosition()
    {
        SetTarget(_groundMousePositionFinder.GetGroundMousePosition());
        Debug.Log(_groundMousePositionFinder.GetGroundMousePosition().ToString());
    }

    public void SetTarget(Vector3 targetPoint)
    {
        _targetPoint.transform.position = targetPoint;
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery query = new EntityQueryBuilder(Allocator.Temp).WithAll<UnitMovement, Selection>().Build(entityManager);

        NativeArray<Entity> entityArray = query.ToEntityArray(Allocator.Temp);
        NativeArray<UnitMovement> unitMovementArray = query.ToComponentDataArray<UnitMovement>(Allocator.Temp);
        for (int i = 0; i < unitMovementArray.Length; i++)
        {
            UnitMovement unitMovement = unitMovementArray[i];
            unitMovement.DestinationPoint = targetPoint;
            unitMovementArray[i] = unitMovement;
            entityManager.SetComponentData(entityArray[i], unitMovement);
        }
        entityArray.Dispose();
        unitMovementArray.Dispose();
    }

    
}
