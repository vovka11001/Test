using System;
using R3;
using UnityEngine;
using Zenject;

public class EnemyPresenter : IAttackTarget, IDisposable
{
    private readonly EnemyView _view;
    private readonly PatrolRoute _route;
    private readonly Health _health;
    private readonly TimeSpan _patrolPointCheckInterval;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public EnemyPresenter(EnemyView view, PatrolRoute route, EnemyConfig config)
    {
        _view = view;
        _route = route;
        _health = new Health(config.MaxHealth);
        _patrolPointCheckInterval = TimeSpan.FromSeconds(config.PatrolPointCheckIntervalSeconds);

        _view.SetMoveSpeed(config.PatrolSpeed);
        _view.SetStoppingDistance(config.PatrolPointReachDistance);
    }

    public Vector3 Position => _view.Position;
    public bool IsAlive => _health.IsDead == false;
    public Observable<Unit> Died => _health.Died;

    public void Initialize()
    {
        _view.PlaceAt(_route.CurrentPoint);
        MoveToNextPoint();

        _health.Died.Subscribe(_ => HandleDeath()).AddTo(_subscriptions);
        _view.ObserveDestinationReached(_patrolPointCheckInterval)
            .Subscribe(_ => MoveToNextPoint())
            .AddTo(_subscriptions);
    }

    public void TakeDamage(int damage)
    {
        _health.TakeDamage(damage);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
        _route.Release();
        _health.Dispose();
    }

    private void MoveToNextPoint()
    {
        _route.SelectNextPoint();
        _view.MoveTo(_route.CurrentPoint);
    }

    private void HandleDeath()
    {
        _subscriptions.Dispose();
        _route.Release();
        _view.Despawn();
    }

    public class Factory : PlaceholderFactory<EnemyView, PatrolRoute, EnemyPresenter> { }
}