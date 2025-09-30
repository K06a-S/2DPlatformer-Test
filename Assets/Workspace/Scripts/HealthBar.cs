using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _fill;

    private Transform _anchorTransform;
    private Damageable _damageable;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = transform as RectTransform;
    }

    private void OnDestroy()
    {
        if (_damageable) _damageable.Health.OnValueChanged -= OnHealthChanged;
    }

    public void Init(Damageable damageable, Transform anchor)
    {
        if (_damageable) _damageable.Health.OnValueChanged -= OnHealthChanged;

        _damageable = damageable;
        _anchorTransform = anchor;

        if (_damageable && _anchorTransform)
        {
            _damageable.Health.OnValueChanged += OnHealthChanged;
            RefreshBar();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        if (_anchorTransform)
            _rectTransform.anchoredPosition = _anchorTransform.position;
    }

    private void OnHealthChanged(int value)
    {
        RefreshBar();
    }

    private void RefreshBar()
    {
        var health = _damageable.Health;
        _fill.fillAmount = health.Ratio;
        gameObject.SetActive(!health.IsMax);
    }
}