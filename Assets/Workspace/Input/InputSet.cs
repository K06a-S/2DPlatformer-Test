using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputSet", menuName = "Scriptable Objects/InputSet")]
public class InputSet : ScriptableObject, IReadOnlyList<InputActionReference>
{
    [SerializeField] private List<InputActionReference> _actions;

    public InputActionReference this[int index] => _actions[index];
    public int Count => _actions.Count;
    public IEnumerator<InputActionReference> GetEnumerator()
    {
        return _actions.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return _actions.GetEnumerator();
    }

    public void EnableAll()
    {
        foreach (var action in _actions)
            action.action.Enable();
    }
    public void DisableAll()
    {
        foreach (var action in _actions)
            action.action.Disable();
    }
}