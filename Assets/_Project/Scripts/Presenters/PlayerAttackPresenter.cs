using System;
using R3;
using Zenject;

public class PlayerAttackPresenter : IInitializable, IDisposable
{
    private readonly PlayerConfig _config;
    private readonly PlayerView _playerView;
    private readonly PlayerModel _playerModel;
    private readonly PlayerWeapon _weapon;
    private readonly ITargetFinder _targetFinder;
    private readonly TimeSpan _targetSearchInterval;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerAttackPresenter(PlayerConfig config, PlayerView playerView, PlayerModel playerModel,
        PlayerWeapon weapon, ITargetFinder targetFinder)
    {
        _config = config;
        _playerView = playerView;
        _playerModel = playerModel;
        _weapon = weapon;
        _targetFinder = targetFinder;
        _targetSearchInterval = TimeSpan.FromSeconds(config.TargetSearchIntervalSeconds);
    }

    public void Initialize()
    {
        _playerModel.IsMoving
            .CombineLatest(_weapon.IsReady, (isMoving, isReady) => isMoving == false && isReady)
            .DistinctUntilChanged()
            .Select(canAttack => canAttack
                ? Observable.Timer(TimeSpan.Zero, _targetSearchInterval)
                : Observable.Empty<Unit>())
            .Switch()
            .Subscribe(_ => TryAttackNearestTarget())
            .AddTo(_subscriptions);

        _weapon.Attacked.Subscribe(_playerView.ShowAttack).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void TryAttackNearestTarget()
    {
        if (_targetFinder.TryFindNearest(_playerView.Position, _config.AttackRadius, out IAttackTarget target) == false)
            return;

        _playerView.LookAt(target.Position);
        _weapon.TryAttack(target);
    }
}