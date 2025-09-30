using UnityEngine;
using System;
using UnityEngine.AI;

public class AIMovement : MovementController
{
    [Header("Agent config:")]
    [SerializeField] private float _jumpRequiredHeight = 0.2f;
    [SerializeField] private float _jumpRequiredDistance = 4f;
    [SerializeField] private float _stoppingDistance = 0.2f;

    private NavMeshPath _path;
    private int _currentCornerIndex;
    private Vector2 _destination;
    private bool _isUpdating;

    public event Action<bool> OnGroundedChanged;

    protected override void Awake()
    {
        base.Awake();
        _path = new NavMeshPath();
    }

    protected override void FixedUpdate()
    {
        if (_isUpdating)
        {
            UpdatePath();
            FollowPath();
        }
        
        base.FixedUpdate();
    }

    public void SetDestination(Vector2 destination)
    {
        _destination = destination;
        _isUpdating = true;
        UpdatePath();
    }

    public void ResetPath()
    {
        _path.ClearCorners();
        _isUpdating = false;
    }
    public override void Stop()
    {
        base.Stop();
        ResetPath();
    }

    public bool IsDestinationReached()
    {
        return (_destination - Rigidbody.position).sqrMagnitude < _stoppingDistance * _stoppingDistance;
    }

    private void UpdatePath()
    {
        NavMesh.CalculatePath(Rigidbody.position, _destination, NavMesh.AllAreas, _path);
        _currentCornerIndex = 0;
    }

    private void FollowPath()
    {
        if (_path == null) return;

        var corners = _path.corners;
        var position = Rigidbody.position;

        while (_currentCornerIndex < corners.Length)
        {
            Vector2 currentCorner = corners[_currentCornerIndex];
            var delta = currentCorner - position;
            float distance = delta.magnitude;
            bool jumpAvailable = (currentCorner.y - position.y) > _jumpRequiredHeight && distance < _jumpRequiredDistance;

            if (!jumpAvailable && distance < _stoppingDistance)
            {
                _currentCornerIndex++;
            }
            else
            {
                MoveDirection = distance > Mathf.Epsilon ? delta / distance : Vector2.zero;

                if (!IsJumpImpossible && jumpAvailable) JumpIgnoringConditions();

                return;
            }
        }

        //MoveDirection = Vector2.zero;
    }

    private bool IsJumpAvailable()
    {
        if (IsJumpImpossible) return false;

        var position = Rigidbody.position;
        Vector2 currentCorner = _path.corners[_currentCornerIndex];

        return (currentCorner.y - position.y) < _jumpRequiredHeight &&
            (currentCorner - position).sqrMagnitude < _jumpRequiredDistance * _jumpRequiredDistance;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        if (_path != null)
        {
            var corners = _path.corners;
            if (_currentCornerIndex >= corners.Length) return;

            Gizmos.DrawSphere(corners[_currentCornerIndex], 0.3f);
            Vector2 pathPoint = transform.position;
            for (int i = _currentCornerIndex; i < corners.Length; i++)
            {
                var p = corners[i];
                Gizmos.DrawLine(pathPoint, p);
                pathPoint = p;
            }

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_destination, 0.3f);
        }
    }
}
