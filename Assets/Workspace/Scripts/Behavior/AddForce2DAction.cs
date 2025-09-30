using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Add Force 2D", story: "Add force [ForceValue] to [Rigidbody]", category: "Custom/Action", id: "c69b8fedaedd502f4e6d15e21ab0f694")]
public partial class AddForce2DAction : Action
{
    [SerializeReference] public BlackboardVariable<Rigidbody2D> Rigidbody;
    [SerializeReference] public BlackboardVariable<Vector2> ForceValue;
    [SerializeReference] public BlackboardVariable<ForceMode2D> ForceMode;
    protected override Status OnStart()
    {
        if (Rigidbody.Value == null) return Status.Failure;

        Rigidbody.Value.AddForce(ForceValue, ForceMode);
        return Status.Success;
    }
}

