using UnityEngine;

public class GroundMousePositionFinder : MonoBehaviour
{
    [SerializeField] private LayerMask _groundMask;
    public Vector3 GetGroundMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.MousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _groundMask))
        {
            return hit.point;
        }
        return Vector3.zero;
    }

}
