using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PatrolRoute
{
    private const int MinPointsCount = 2;
    private const int FirstPointIndex = 0;
    private const int MinIndexOffset = 1;

    private readonly IReadOnlyList<Vector3> _points;
    private int _currentIndex;

    public PatrolRoute(IReadOnlyList<Vector3> points, int startPointIndex)
    {
        if (points.Count < MinPointsCount)
            throw new ArgumentException($"Patrol route needs at least {MinPointsCount} points", nameof(points));

        if (startPointIndex < FirstPointIndex || startPointIndex >= points.Count)
            throw new ArgumentOutOfRangeException(nameof(startPointIndex));

        _points = points;
        _currentIndex = startPointIndex;
    }

    public Vector3 CurrentPoint => _points[_currentIndex];

    public void SelectNextPoint()
    {
        int indexOffset = Random.Range(MinIndexOffset, _points.Count);
        _currentIndex = (_currentIndex + indexOffset) % _points.Count;
    }
}