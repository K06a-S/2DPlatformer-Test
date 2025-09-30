using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Jump", story: "[Movement] perform jump", category: "Custom/Action", id: "7ce14cb87b175db36577f2cb7120b423")]
public partial class JumpAction : Action
{
    [SerializeReference] public BlackboardVariable<MovementController> Movement;

    protected override Status OnStart()
    {
        if (Movement.Value == null) return Status.Failure;

        Movement.Value.Jump();
        return Status.Success;
    }
}