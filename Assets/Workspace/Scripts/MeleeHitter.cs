using System.Collections.Generic;
using UnityEngine;

public class MeleeHitter : MonoBehaviour
{
    [SerializeField] private Transform _origin;
    [SerializeField] private Vector2Int _damage = new(20, 26);
    [SerializeField] private bool _interrupt = true;
    [SerializeField, Min(0)] private float _radius = 0.5f;
    [SerializeField] private ContactFilter2D _contactFilter;

    private static readonly List<Collider2D> _hitResults = new(4);

    public void Hit()
    {
        int count = Physics2D.OverlapCircle(_origin.position, _radius, _contactFilter, _hitResults);

        if (count > 0)
        {
            int damage = Random.Range(_damage.x, _damage.y);
            for (int i = 0; i < count; i++)
            {
                var target = _hitResults[i].GetComponentInParent<ITakeDamage>();
                target?.TakeDamage(new(damage, _interrupt, true));
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (_origin)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_origin.position, _radius);
        }
    }
}