using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Select Target", story: "Select [Target] using [Sensor]", category: "Custom/Action", id: "e31dec1bbbb9d27cfa8069be9837a7b9")]
public partial class SelectTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<VisionSensor> Sensor;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        if (Sensor.Value == null) return Status.Failure;

        var target = FindClosestTarget();
        Target.Value = target;

        return target ? Status.Success : Status.Failure;
    }

    private Transform FindClosestTarget()
    {
        var sensor = Sensor.Value;
        if (sensor.VisibleAgentsCount == 0)
        {
            return null;
        }

        float closestSqrDistance = float.MaxValue;
        Transform closest = null;
        Vector2 position = sensor.transform.position;

        foreach (var agent in sensor.VisibleAgents())
        {
            float sqrDistance = ((Vector2)agent.transform.position - position).sqrMagnitude;
            if (sqrDistance < closestSqrDistance)
            {
                closest = agent.transform;
                closestSqrDistance = sqrDistance;
            }
        }

        return closest;
    }
}