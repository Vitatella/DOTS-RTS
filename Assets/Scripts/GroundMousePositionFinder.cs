using UnityEngine;
using VContainer;

public class GroundMousePositionFinder : MonoBehaviour
{
    [SerializeField] private LayerMask _groundMask;
    private IInputService _input;
    [Inject]
    public void Construct (IInputService inputService)
    {
        _input = inputService;
    }
    public Vector3 GetGroundMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(_input.MousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _groundMask))
        {
            return hit.point;
        }
        return Vector3.zero;
    }

}
