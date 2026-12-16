using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using Zenject;

public class EnemySpawner : IEnemyKillNotifier, IInitializable, IDisposable
{
    private const int NoEnemies = 0;

    private readonly EnemyView.Factory _viewFactory;
    private readonly EnemyPresenter.Factory _presenterFactory;
    private readonly EnemyConfig _config;
    private readonly TargetRegistry _targetRegistry;
    private readonly IReadOnlyList<Vector3> _patrolPoints;
    private readonly ShuffledIndexBag _startPointIndices;
    private readonly PatrolPointReservations _patrolPointReservations;
    private readonly TimeSpan _respawnDelay;
    private readonly List<EnemyPresenter> _aliveEnemies = new List<EnemyPresenter>();
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();
    private readonly Subject<Unit> _enemyKilled = new Subject<Unit>();

    public EnemySpawner(EnemyView.Factory viewFactory, EnemyPresenter.Factory presenterFactory,
        PatrolPointsView patrolPointsView, EnemyConfig config, TargetRegistry targetRegistry)
    {
        _viewFactory = viewFactory;
        _presenterFactory = presenterFactory;
        _config = config;
        _targetRegistry = targetRegistry;
        _patrolPoints = patrolPointsView.GetPositions();
        _startPointIndices = new ShuffledIndexBag(_patrolPoints.Count);
        _patrolPointReservations = new PatrolPointReservations(_patrolPoints.Count);
        _respawnDelay = TimeSpan.FromSeconds(config.RespawnDelaySeconds);
    }

    public Observable<Unit> EnemyKilled => _enemyKilled;

    public void Initialize()
    {
        for (int spawnedCount = NoEnemies; spawnedCount < _config.MaxEnemiesOnLevel; spawnedCount++)
            Spawn();
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _enemyKilled.Dispose();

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

        enemy.Died.Take(1).Subscribe(_ => HandleEnemyDied(enemy)).AddTo(_subscriptions);

        _aliveEnemies.Add(enemy);
        _targetRegistry.Register(enemy);
    }

    private void HandleEnemyDied(EnemyPresenter enemy)
    {
        _targetRegistry.Unregister(enemy);
        _aliveEnemies.Remove(enemy);
        enemy.Dispose();
        _enemyKilled.OnNext(Unit.Default);

        Observable.Timer(_respawnDelay).Subscribe(_ => Spawn()).AddTo(_subscriptions);
    }
}