using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    [SerializeField] private int _damage = 20;
    [SerializeField] private bool _interrupt = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var damageable = collision.GetComponentInParent<ITakeDamage>();
        damageable?.TakeDamage(new(_damage, _interrupt)); 
    }
}