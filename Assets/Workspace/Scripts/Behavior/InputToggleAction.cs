using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Input Toggle", story: "Toggles [InputActions]", category: "Custom/Flow", id: "7dc0cae2a2579574ee671ae633672530")]
public partial class InputToggleModifier : Modifier
{
    [SerializeReference] public BlackboardVariable<InputSet> InputActions;
    [SerializeReference] public BlackboardVariable<bool> Enable;

    protected override Status OnStart()
    {
        if (InputActions.Value == null || Child == null) return Status.Failure;

        var childStatus = StartNode(Child);
        if (childStatus == Status.Failure || childStatus == Status.Success)
            return childStatus;

        if (Enable) InputActions.Value.EnableAll();
        else InputActions.Value.DisableAll();

        return Status.Waiting;
    }

    protected override Status OnUpdate()
    {
        var childStatus = Child.CurrentStatus;
        if (childStatus == Status.Failure || childStatus == Status.Success)
            return childStatus;

        return Status.Waiting;
    }

    protected override void OnEnd()
    {
        if (Enable) InputActions.Value.DisableAll();
        else InputActions.Value.EnableAll();
    }
}