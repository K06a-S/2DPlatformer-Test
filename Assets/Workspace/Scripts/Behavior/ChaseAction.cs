using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "[Movement] navigates to [Target]", category: "Custom/Action", id: "ba21925b546aad050410fd8ff65fdc1b")]
public partial class ChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<AIMovement> Movement;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<float> StoppingDistance = new(2f);

    protected override Status OnStart()
    {
        if (Target.Value == null || Movement.Value == null) return Status.Failure;

        return OnUpdate();
    }

    protected override Status OnUpdate()
    {
        if (IsTargetInRange(StoppingDistance)) return Status.Success;

        Movement.Value.SetDestination(Target.Value.position);
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (Movement.Value) Movement.Value.Stop();
    }

    private bool IsTargetInRange(float range)
    {
        Vector2 tPos = Target.Value.position;
        Vector2 selfPos = Movement.Value.transform.position;
        return (tPos - selfPos).sqrMagnitude < range * range;
    }
}