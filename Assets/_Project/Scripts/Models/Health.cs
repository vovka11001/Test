using System;
using R3;

public class Health : IDisposable
{
    private const int MinHealth = 0;
    private const int MinDamage = 1;

    private readonly Subject<Unit> _died = new Subject<Unit>();
    private int _current;

    public Health(int maxHealth)
    {
        _current = maxHealth;
    }

    public Observable<Unit> Died => _died;
    public bool IsDead => _current <= MinHealth;

    public void TakeDamage(int amount)
    {
        if (IsDead || amount < MinDamage)
            return;

        _current = Math.Max(_current - amount, MinHealth);

        if (IsDead)
            _died.OnNext(Unit.Default);
    }

    public void Dispose()
    {
        _died.Dispose();
    }
}