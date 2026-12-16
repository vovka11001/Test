using System;
using R3;

public class KillCounter : IDisposable
{
    private const int StartKills = 0;
    private const int KillStep = 1;

    private readonly ReactiveProperty<int> _kills = new ReactiveProperty<int>(StartKills);

    public ReadOnlyReactiveProperty<int> Kills => _kills;

    public void RegisterKill()
    {
        _kills.Value += KillStep;
    }

    public void Dispose()
    {
        _kills.Dispose();
    }
}