using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageArea : MonoBehaviour
{
    [SerializeField] private int _damage = 2;
    [SerializeField] private float _damageInterval = 0.2f;

    private List<Damageable> _targets;

    private void Awake()
    {
        _targets = new();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var damageable = collision.GetComponentInParent<Damageable>();
        if (damageable) AddTarget(damageable);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        var damageable = collision.GetComponentInParent<Damageable>();
        if (damageable) RemoveTarget(damageable);
    }

    private void AddTarget(Damageable damageable)
    {
        _targets.Add(damageable);
        if (_targets.Count == 1) StartCoroutine(DamageRoutine());
    }
    private void RemoveTarget(Damageable target)
    {
        if (_targets.Remove(target) && _targets.Count == 0)
        {
            StopAllCoroutines();
        }
    }

    private IEnumerator DamageRoutine()
    {
        while (_targets.Count != 0)
        {
            for (int i = _targets.Count - 1; i >= 0; i--)
            {
                var target = _targets[i];
                if (target.isActiveAndEnabled) target.TakeDamage(new(_damage));
                else
                {
                    _targets.RemoveAt(i);
                    if (_targets.Count == 0) StopAllCoroutines();
                }
            }

            yield return new WaitForSeconds(_damageInterval);
        }
    }
}

