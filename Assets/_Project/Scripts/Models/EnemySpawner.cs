using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EnemySpawner : IInitializable, IDisposable
{
    private const int NoEnemies = 0;

    private readonly EnemyView.Factory _viewFactory;
    private readonly EnemyPresenter.Factory _presenterFactory;
    private readonly EnemyConfig _config;
    private readonly TargetRegistry _targetRegistry;
    private readonly IReadOnlyList<Vector3> _patrolPoints;
    private readonly ShuffledIndexBag _startPointIndices;
    private readonly PatrolPointReservations _patrolPointReservations;
    private readonly List<EnemyPresenter> _aliveEnemies = new List<EnemyPresenter>();

    public EnemySpawner(EnemyView.Factory viewFactory, EnemyPresenter.Factory presenterFactory,
        PatrolPointsView patrolPointsView, EnemyConfig config, TargetRegistry targetRegistry)
    {
        _viewFactory = viewFactory;
        _presenterFactory = presenterFactory;
        _config = config;
        _targetRegistry = targetRegistry;
        _patrolPoints = patrolPointsView.Positions;
        _startPointIndices = new ShuffledIndexBag(_patrolPoints.Count);
        _patrolPointReservations = new PatrolPointReservations(_patrolPoints.Count);
    }

    public void Initialize()
    {
        for (int spawnedCount = NoEnemies; spawnedCount < _config.MaxEnemiesOnLevel; spawnedCount++)
            Spawn();
    }

    public void Dispose()
    {
        foreach (EnemyPresenter enemy in _aliveEnemies)
            enemy.Dispose();

        _aliveEnemies.Clear();
    }

    private void Spawn()
    {
        PatrolRoute route = new PatrolRoute(_patrolPoints, _patrolPointReservations, _startPointIndices.TakeNext());
        EnemyView view = _viewFactory.Create();
        EnemyPresenter enemy = _presenterFactory.Create(view, route);
        enemy.Initialize();

        _aliveEnemies.Add(enemy);
        _targetRegistry.Register(enemy);
    }
}