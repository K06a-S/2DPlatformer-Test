using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[Movement] patrols along [PathPoints]", category: "Custom/Action", id: "c18410fb303bc4fa47f78bc9b0c234e0")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<AIMovement> Movement;
    [SerializeReference] public BlackboardVariable<PathPoints> PathPoints;
    [SerializeReference] public BlackboardVariable<bool> randomizePath = new(false);
    [SerializeReference, Tooltip("Randomize repeats count. Min(x) - inclusive, Max(y) - exclusive. Negative value - infinite cycle")]
    public BlackboardVariable<Vector2Int> repeats = new(new(-1, -1));

    private int _currentPoint;
    private int _repeats;


    protected override Status OnStart()
    {
        if (Movement.Value == null || PathPoints.Value == null || !PathPoints.Value.HasEnoughPoints)
        {
            return Status.Failure;
        }

        MoveToPoint(_currentPoint);

        var repeatsRange = repeats.Value;
        _repeats = UnityEngine.Random.Range(repeatsRange.x, repeatsRange.y);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Movement.Value.IsDestinationReached())
        {
            int step = randomizePath.Value ? UnityEngine.Random.Range(1, PathPoints.Value.Count) : 1;

            if (_repeats == 0)
            {
                _currentPoint += step;
                return Status.Success;
            }
            else
            {
                if (_repeats > 0) _repeats--;
                MoveToPoint(_currentPoint + step);
            }
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        Movement.Value.Stop();
    }

    private void MoveToPoint(int index)
    {
        _currentPoint = index % PathPoints.Value.Count;
        Movement.Value.SetDestination(PathPoints.Value[_currentPoint]);
    }
}