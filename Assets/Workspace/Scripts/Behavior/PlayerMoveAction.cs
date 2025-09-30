using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Player Move", story: "[Movement] move on [InputAction]", category: "Custom/Action", id: "cf5c9eaf077e68c18c41ac3f82f0d631")]
public partial class PlayerMoveAction : Action
{
    [SerializeReference] public BlackboardVariable<MovementController> Movement;
    [SerializeReference] public BlackboardVariable<InputActionReference> InputAction;

    private InputAction _moveAction;

    protected override Status OnStart()
    {
        if (Movement.Value == null || InputAction.Value == null) return Status.Failure;

        _moveAction = InputAction.Value.action;
        _moveAction.performed += OnMovePerformed;
        _moveAction.canceled += OnMoveCanceled;

        if (_moveAction.inProgress) Movement.Value.MoveDirection = _moveAction.ReadValue<Vector2>();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (Movement.Value) Movement.Value.Stop();

        if (_moveAction == null) return;

        _moveAction.performed -= OnMovePerformed;
        _moveAction.canceled -= OnMoveCanceled;
        _moveAction = null;
    }

    public void OnMovePerformed(InputAction.CallbackContext context)
    {
        Movement.Value.MoveDirection = context.ReadValue<Vector2>();
    }
    public void OnMoveCanceled(InputAction.CallbackContext context)
    {
        Movement.Value.Stop();
    }
}