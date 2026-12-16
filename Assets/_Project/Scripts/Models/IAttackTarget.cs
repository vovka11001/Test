using UnityEngine;

public interface IAttackTarget
{
    Vector3 Position { get; }
    bool IsAlive { get; }

    void TakeDamage(int damage);
}