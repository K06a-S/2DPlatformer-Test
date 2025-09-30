using System;
using UnityEngine;

public class ReactiveProperty<T>
{
    private T _value;
    public event Action<T> OnValueChanged;

    public virtual T Value
    {
        get => _value;
        set
        {
            if (!_value.Equals(value))
            {
                _value = value;
                OnValueChanged?.Invoke(_value);
            }
        }
    }

    public ReactiveProperty()
    {
        _value = default;
    }

    public ReactiveProperty(T value)
    {
        _value = value;
    }

    public void SetValueWithoutChangeNotification(T value)
    {
        _value = value;
    }
}

[Serializable]
public class IntParameter : ReactiveProperty<int>
{
    [SerializeField] private int _min;
    [SerializeField] private int _max;

    public int Min => _min;
    public int Max => _max;
    public float Ratio => Mathf.InverseLerp(_min, _max, Value);
    public bool IsMin => Value == _min;
    public bool IsMax => Value == _max;

    public IntParameter(int min, int max) : base(max)
    {
        _min = min;
        _max = max;
    }

    public override int Value
    {
        get => base.Value;
        set => base.Value = Mathf.Clamp(value, _min, _max);
    }
}