using System;
using UnityEngine;

public class UnitsManager : MonoBehaviour
{
    [SerializeField] private InputManager _inputManager;
    [SerializeField] private GroundMousePositionFinder _groundMousePositionFinder;
    [SerializeField] private UnitsSelector _unitsSelector;
    [SerializeField] private TargetSetter _targetPointSetter;
    [Range(0, 4)] [field: SerializeField] public int FractionIndex;


    private void OnEnable()
    {
        _inputManager.SelectionButtonPressed += OnSelectionButtonPress;
        _inputManager.ClearSelectionButtonPressed += OnClearSelectionButtonPress;
    }

    private void OnSelectionButtonPress(bool isPressed)
    {
        if (isPressed)
        {
            _unitsSelector.StartSelection();
        }
        else
        {
            _unitsSelector.FinishSelection();
            if (_unitsSelector.IsUnitsSelected == true && _unitsSelector.IsNewUnitsSelected == false)
            {
                _targetPointSetter.SetTargetPosition();
            }
        }
    }

    private void OnClearSelectionButtonPress(bool isPressed)
    {
        _unitsSelector.ClearSelection();
    }
}
