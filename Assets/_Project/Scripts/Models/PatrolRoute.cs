using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PatrolRoute
{
    private const int MinPointsCount = 2;
    private const int FirstPointIndex = 0;
    private const int NoCandidates = 0;

    private readonly IReadOnlyList<Vector3> _points;
    private readonly PatrolPointReservations _reservations;
    private readonly List<int> _candidateIndices = new List<int>();
    private int _currentIndex;
    private bool _isCurrentPointReserved;

    public PatrolRoute(IReadOnlyList<Vector3> points, PatrolPointReservations reservations, int startPointIndex)
    {
        if (points.Count < MinPointsCount)
            throw new ArgumentException($"Patrol route needs at least {MinPointsCount} points", nameof(points));

        if (startPointIndex < FirstPointIndex || startPointIndex >= points.Count)
            throw new ArgumentOutOfRangeException(nameof(startPointIndex));

        _points = points;
        _reservations = reservations;
        _currentIndex = startPointIndex;
    }

    public Vector3 CurrentPoint => _points[_currentIndex];

    public void SelectNextPoint()
    {
        int nextIndex = PickNextIndex();

        Release();
        _currentIndex = nextIndex;
        _reservations.Reserve(_currentIndex);
        _isCurrentPointReserved = true;
    }

    public void Release()
    {
        if (_isCurrentPointReserved == false)
            return;

        _reservations.Release(_currentIndex);
        _isCurrentPointReserved = false;
    }

    private int PickNextIndex()
    {
        CollectCandidates(onlyFreePoints: true);

        if (_candidateIndices.Count == NoCandidates)
            CollectCandidates(onlyFreePoints: false);

        return _candidateIndices[Random.Range(FirstPointIndex, _candidateIndices.Count)];
    }

    private void CollectCandidates(bool onlyFreePoints)
    {
        _candidateIndices.Clear();

        for (int pointIndex = FirstPointIndex; pointIndex < _points.Count; pointIndex++)
        {
            if (pointIndex == _currentIndex)
                continue;

            if (onlyFreePoints && _reservations.IsFree(pointIndex) == false)
                continue;

            _candidateIndices.Add(pointIndex);
        }
    }
}