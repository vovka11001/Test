using System;
using R3;
using Zenject;

public class KillCounterPresenter : IInitializable, IDisposable
{
    private readonly IEnemyKillNotifier _killNotifier;
    private readonly KillCounter _killCounter;
    private readonly KillCounterView _view;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public KillCounterPresenter(IEnemyKillNotifier killNotifier, KillCounter killCounter, KillCounterView view)
    {
        _killNotifier = killNotifier;
        _killCounter = killCounter;
        _view = view;
    }

    public void Initialize()
    {
        _killNotifier.EnemyKilled.Subscribe(_ => _killCounter.RegisterKill()).AddTo(_subscriptions);
        _killCounter.Kills.Subscribe(_view.Show).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }
}