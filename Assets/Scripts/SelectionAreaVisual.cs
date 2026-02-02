using UnityEngine;

public class SelectionAreaVisual : MonoBehaviour
{
    [SerializeField] private UnitsSelector _selector;
    [SerializeField] private RectTransform _panel;

    private Vector2 _startPoint, _endPoint;

    private void Start()
    {
        _selector.SelectionStarted += OnSelectionStarted;
        _selector.SelectionAreaChanged += OnSelectionChanged;
        _selector.SelectionEnd += OnSelectionEnd;
    }

    private void OnDestroy()
    {
        _selector.SelectionStarted -= OnSelectionStarted;
        _selector.SelectionAreaChanged -= OnSelectionChanged;
        _selector.SelectionEnd -= OnSelectionEnd;
    }

    private void OnSelectionStarted(Vector2 startPoint)
    {
        _panel.gameObject.SetActive(true);
        _panel.position = startPoint;
        _panel.sizeDelta = Vector2.zero;

        _startPoint = startPoint;
    }

    private void OnSelectionChanged(Vector2 endPoint)
    {
        _endPoint = endPoint;

        Vector2 leftBottomCorner = new Vector2(Mathf.Min(_startPoint.x, _endPoint.x), Mathf.Min(_startPoint.y, _endPoint.y));
        Vector2 rightTopCorner = new Vector2(Mathf.Max(_startPoint.x, _endPoint.x), Mathf.Max(_startPoint.y, _endPoint.y));

        _panel.position = Vector2.Lerp(leftBottomCorner, rightTopCorner, 0.5f);
        _panel.sizeDelta = rightTopCorner - leftBottomCorner;
    }

    private void OnSelectionEnd()
    {
        _panel.gameObject.SetActive(false);
    }
}
