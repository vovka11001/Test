using System.Collections.Generic;
using UnityEngine;

public class TargetRegistry : ITargetFinder
{
    private readonly List<IAttackTarget> _targets = new List<IAttackTarget>();

    public void Register(IAttackTarget target)
    {
        _targets.Add(target);
    }

    public void Unregister(IAttackTarget target)
    {
        _targets.Remove(target);
    }

    public bool TryFindNearest(Vector3 origin, float radius, out IAttackTarget nearestTarget)
    {
        float nearestSqrDistance = radius * radius;
        nearestTarget = null;

        foreach (IAttackTarget target in _targets)
        {
            if (target.IsAlive == false)
                continue;

            float sqrDistance = (target.Position - origin).sqrMagnitude;

            if (sqrDistance <= nearestSqrDistance)
            {
                nearestSqrDistance = sqrDistance;
                nearestTarget = target;
            }
        }

        return nearestTarget != null;
    }
}