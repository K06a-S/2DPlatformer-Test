using System.Collections;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Damageable _target;
    [SerializeField] private bool _setPositionOnStart;
    [SerializeField] private float _respawnDelay = 3f;

    private void Awake()
    {
        if (!_target) return;

        if (_setPositionOnStart) SetPositionAndRotation();
        _target.OnDeadStatusChanged.AddListener(Respawn);
    }

    public void Respawn(bool isDead)
    {
        if (isDead) StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(_respawnDelay);

        if (_target.IsDead)
        {
            SetPositionAndRotation();
            _target.Restore();
        }
    }

    private void SetPositionAndRotation()
    {
        _target.transform.SetPositionAndRotation(transform.position, transform.rotation);
    }
}