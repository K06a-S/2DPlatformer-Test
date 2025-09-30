using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameScope : LifetimeScope
{
    [Header("Container")]
    [SerializeField] private HealthBarFactory _healthBarFactory;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(_healthBarFactory);
    }
}

[Serializable]
public class HealthBarFactory
{
    [SerializeField] private RectTransform _root;
    [SerializeField] private HealthBar _barPrefab;

    public void Create(Damageable damageable, Transform anchor)
    {
        var hBar = GameObject.Instantiate(_barPrefab, _root);
        hBar.Init(damageable, anchor);
    }
}