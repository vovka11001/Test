using R3;

public interface IEnemyKillNotifier
{
    Observable<Unit> EnemyKilled { get; }
}