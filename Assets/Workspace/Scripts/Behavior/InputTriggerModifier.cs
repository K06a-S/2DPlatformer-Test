using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Input Trigger", story: "Run on [Input] [Mode]", category: "Custom/Flow", id: "839dec87a25d47a095637bfe21b00bf4")]
public partial class InputTriggerModifier : Modifier
{
    [SerializeReference] public BlackboardVariable<InputActionReference> Input;
    [SerializeReference] public BlackboardVariable<InputTriggerMode> Mode;

    private InputAction _inputAction;

    protected override Status OnStart()
    {
        if (Input.Value == null || Child == null) return Status.Failure;

        _inputAction = Input.Value.action;
        if (Mode.Value == InputTriggerMode.Performed)
        {
            _inputAction.performed += OnPerformed;
        }
        else
        {
            _inputAction.started += OnStarted;
            _inputAction.canceled += OnCancelled;
        }

        return Status.Waiting;
    }
    protected override Status OnUpdate()
    {
        return Status.Waiting;
    }
    protected override void OnEnd()
    {
        if (_inputAction == null) return;

        if (Mode.Value == InputTriggerMode.Performed)
        {
            _inputAction.performed -= OnPerformed;
        }
        else
        {
            _inputAction.started -= OnStarted;
            _inputAction.canceled -= OnCancelled;
        }

        _inputAction = null;
    }

    private void OnPerformed(InputAction.CallbackContext callback)
    {
        if (Child.CurrentStatus != Status.Running && Child.CurrentStatus != Status.Waiting)
        {
            StartNode(Child);
        }
    }
    private void OnStarted(InputAction.CallbackContext callback)
    {
        if (Child.CurrentStatus == Status.Running || Child.CurrentStatus == Status.Waiting)
        {
            EndNode(Child);
        }
        StartNode(Child);
    }
    private void OnCancelled(InputAction.CallbackContext callback)
    {
        if (Child.CurrentStatus == Status.Running || Child.CurrentStatus == Status.Waiting)
        {
            EndNode(Child);
        }
    }
}

public enum InputTriggerMode
{
    Performed,
    StayPressed
}