using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class VisionSensor : MonoBehaviour
{
    [SerializeField] private Transform _bone;
    [SerializeField] private float _distance = 10;
    [SerializeField] private float _halfAngle = 30;
    [SerializeField] private int _castCount = 3;
    [SerializeField] private float _forgetTimeout = 1;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private string _hasTargetsVariable;

    private List<VisionInfo> _agents = new();
    private BlackboardVariable<bool> _tVar;

    public event Action<GameObject> OnAgentSpotted;
    public event Action<GameObject> OnAgentLost;

    private const float SHIFT_SPD = 20f;

    public int VisibleAgentsCount => _agents.Count;
    public IEnumerable<GameObject> VisibleAgents()
    {
        foreach (var info in _agents)
            yield return info.agent;
    }

    private void Start()
    {
        if (TryGetComponent(out BehaviorGraphAgent behavior))
        {
            behavior.GetVariable(_hasTargetsVariable, out _tVar);
        }
    }

    private void FixedUpdate()
    {
        DetectionUpdate();
        if (_agents.Count != 0) UpdateMemory();
    }

    private void DetectionUpdate()
    {
        Transform root = _bone ? _bone : transform;
        Vector2 direction = root.right;
        Vector2 position = root.position;
        float step = _halfAngle / _castCount;
        float shift = Time.time * SHIFT_SPD;

        for (int i = 0; i < _castCount; i++)
        {
            float angle = step * (1 + 2 * i) - _halfAngle;
            angle += Mathf.LerpUnclamped(-step, step, shift - (int)shift);
            Vector2 rayDir = direction.Rotate(angle * Mathf.Deg2Rad);

            var hit = Physics2D.Raycast(position, rayDir, _distance, _layerMask);
            if (hit.collider && hit.collider.GetComponent<Damageable>())
            {
                OnAgentDetected(hit.collider.gameObject);
            }
        }
    }

    private void OnAgentDetected(GameObject target)
    {
        for (int i = 0; i < _agents.Count; i++)
        {
            var item = _agents[i];
            if (item.agent.Equals(target))
            {
                _agents[i] = new(target, Time.time + _forgetTimeout);
                return;
            }
        }

        AddAgent(target);
    }

    private void AddAgent(GameObject other)
    {
        _agents.Add(new(other, Time.time + _forgetTimeout));
        OnAgentSpotted?.Invoke(other);
        if (_agents.Count == 1) _tVar.Value = true;
    }

    private void UpdateMemory()
    {
        var time = Time.time;

        for (int i = _agents.Count - 1; i >= 0; i--)
        {
            var item = _agents[i];
            if (item.forgetTime <= time) RemoveAgent(i);
        }
    }

    private void RemoveAgent(int index)
    {
        var agent = _agents[index];
        _agents.RemoveAt(index);
        OnAgentLost?.Invoke(agent.agent);
        if (_agents.Count == 0) _tVar.Value = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Transform root = _bone ? _bone : transform;
        UnityEditor.Handles.color = new Color(1, 0, 0, 0.12f);

        Vector3 direction = Quaternion.Euler(0f, 0f, -_halfAngle) * root.right;
        UnityEditor.Handles.DrawSolidArc(root.position, Vector3.forward, direction, _halfAngle * 2, _distance);
        //Debug.DrawLine(root.position, root.position + direction * _distance);
    }
#endif


    private struct VisionInfo
    {
        public GameObject agent;
        public float forgetTime;

        public VisionInfo(GameObject agent, float forgetTime)
        {
            this.agent = agent;
            this.forgetTime = forgetTime;
        }
    }
}

public static class Extensions
{
    public static Vector2 Rotate(this Vector2 vector, float radians)
    {
        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        float x = vector.x * cos - vector.y * sin;
        float y = vector.x * sin + vector.y * cos;

        return new Vector2(x, y);
    }
}
