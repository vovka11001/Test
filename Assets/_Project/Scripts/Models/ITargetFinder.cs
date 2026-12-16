using UnityEngine;

public interface ITargetFinder
{
    bool TryFindNearest(Vector3 origin, float radius, out IAttackTarget nearestTarget);
}