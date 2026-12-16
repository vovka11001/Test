using System;
using R3;
using UnityEngine;

public class PlayerWeapon : IDisposable
{
    private const float CoolDownSeconds = 1f;

    private readonly int _damage;
    private readonly TimeSpan _cooldown;
    private readonly ReactiveProperty<bool> _isReady = new ReactiveProperty<bool>(true);
    private readonly Subject<Vector3> _attacked = new Subject<Vector3>();

    private IDisposable _cooldownTimer;

    public PlayerWeapon(PlayerConfig config)
    {
        _damage = config.Damage;
        _cooldown = TimeSpan.FromSeconds(CoolDownSeconds / config.AttacksPerSecond);
    }

    public ReadOnlyReactiveProperty<bool> IsReady => _isReady;
    public Observable<Vector3> Attacked => _attacked;

    public bool TryAttack(IAttackTarget target)
    {
        if (_isReady.Value == false || target.IsAlive == false)
            return false;

        Vector3 targetPosition = target.Position;
        target.TakeDamage(_damage);
        StartCooldown();
        _attacked.OnNext(targetPosition);

        return true;
    }

    public void Dispose()
    {
        _cooldownTimer?.Dispose();
        _isReady.Dispose();
        _attacked.Dispose();
    }

    private void StartCooldown()
    {
        _isReady.Value = false;
        _cooldownTimer?.Dispose();
        _cooldownTimer = Observable.Timer(_cooldown).Subscribe(_ => _isReady.Value = true);
    }
}