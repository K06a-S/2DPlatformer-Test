using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DamageableSounds : MonoBehaviour
{
    [SerializeField] private AudioClip _hittedSound;
    [SerializeField] private Vector2 _hittedVolume = new(0.6f, 1f);
    [SerializeField] private Vector2 _hittedPitch = new(0.95f, 1.05f);
    [Space]
    [SerializeField] private AudioClip _deathSound;
    [SerializeField] private float _deathVolume = 1f;

    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        var damageable = GetComponentInParent<Damageable>();
        if (damageable)
        {
            damageable.OnDamageTaken.AddListener(OnHitted);
            damageable.OnDeadStatusChanged.AddListener(OnDeath);
        }
    }

    private void OnHitted(DamageInfo damageInfo)
    {
        if (damageInfo.hitInfo.isHeavyHit)
        {
            float vol = Random.Range(_hittedVolume.x, _hittedVolume.y);
            _source.PlayOneShot(_hittedSound, vol);
            _source.pitch = Random.Range(_hittedPitch.x, _hittedPitch.y);
        }
    }

    private void OnDeath(bool dead)
    {
        if (dead)
        {
            _source.PlayOneShot(_deathSound, _deathVolume);
        }
    }
}