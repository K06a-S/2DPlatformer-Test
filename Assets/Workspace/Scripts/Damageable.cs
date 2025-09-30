using Unity.Behavior;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

public class Damageable : MonoBehaviour, ITakeDamage
{
    [SerializeField] private IntParameter _health = new(0, 100);
    [Space]
    [SerializeField] private Transform _healthBarAnchor;
    [SerializeField] private string _deadParameter = "Dead";
    [SerializeField] private string _agentStatusVariable = "Agent Status";
    [Header("Events")]
    [SerializeField] private UnityEvent<DamageInfo> _onDamageTaken;
    [SerializeField] private UnityEvent<bool> _onDeadStatusChanged;

    private Animator _animator;
    private bool _isDead;
    private BlackboardVariable<AgentStatus> _statusVar;

    public IntParameter Health => _health;
    public bool IsDead => _isDead;
    public UnityEvent<DamageInfo> OnDamageTaken => _onDamageTaken;
    public UnityEvent<bool> OnDeadStatusChanged => _onDeadStatusChanged;

    [Inject]
    public void Init(HealthBarFactory healthBarFactory)
    {
        _animator = GetComponentInChildren<Animator>();

        Restore();
        if (_healthBarAnchor)
            healthBarFactory.Create(this, _healthBarAnchor);
    }

    private void Start()
    {
        if (TryGetComponent(out BehaviorGraphAgent behavior))
        {
            behavior.GetVariable(_agentStatusVariable, out _statusVar);
        }
    }

    public void TakeDamage(HitInfo hitInfo)
    {
        if (!_isDead)
        {
            int damage = hitInfo.damage;
            int healthLost = Mathf.Min(damage, _health.Value);
            _health.Value -= damage;

            _onDamageTaken?.Invoke(new(hitInfo, healthLost));
            if (_health.IsMin) SetDead(true);
            else if (hitInfo.interrupt) _statusVar.Value = AgentStatus.Disabled;
        }
    }

    [ContextMenu(nameof(Kill))]
    public void Kill()
    {
        TakeDamage(new(_health.Value));
    }

    [ContextMenu(nameof(Restore))]
    public void Restore()
    {
        _health.Value = _health.Max;
        SetDead(_health.IsMin);
    }

    private void SetDead(bool dead)
    {
        if (_isDead == dead) return;

        _isDead = dead;
        _animator.SetBool(_deadParameter, dead);
        _onDeadStatusChanged?.Invoke(dead);
        if (_statusVar != null) _statusVar.Value = dead ? AgentStatus.Dead : AgentStatus.Active;
    }
}

public struct DamageInfo
{
    public HitInfo hitInfo;
    public int healthLost;

    public DamageInfo(HitInfo hitInfo, int healthLost)
    {
        this.hitInfo = hitInfo;
        this.healthLost = healthLost;
    }
}

public interface ITakeDamage
{
    void TakeDamage(HitInfo hitInfo);
}

public struct HitInfo
{
    public int damage;
    public bool interrupt;
    public bool isHeavyHit;

    public HitInfo(int damage, bool interrupt = false, bool isHeavyHit = false)
    {
        this.damage = damage;
        this.interrupt = interrupt;
        this.isHeavyHit = isHeavyHit;
    }
}
