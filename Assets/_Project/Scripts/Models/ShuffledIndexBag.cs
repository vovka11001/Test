using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class ShuffledIndexBag
{
    private const int MinCount = 1;
    private const int EmptyCount = 0;
    private const int FirstIndex = 0;
    private const int IndexStep = 1;

    private readonly int _count;
    private readonly Queue<int> _indices = new Queue<int>();

    public ShuffledIndexBag(int count)
    {
        if (count < MinCount)
            throw new ArgumentOutOfRangeException(nameof(count));

        _count = count;
    }

    public int TakeNext()
    {
        if (_indices.Count == EmptyCount)
            Refill();

        return _indices.Dequeue();
    }

    private void Refill()
    {
        int[] indices = new int[_count];

        for (int index = FirstIndex; index < _count; index++)
            indices[index] = index;

        for (int lastIndex = _count - IndexStep; lastIndex > FirstIndex; lastIndex--)
        {
            int swapIndex = Random.Range(FirstIndex, lastIndex + IndexStep);
            (indices[lastIndex], indices[swapIndex]) = (indices[swapIndex], indices[lastIndex]);
        }

        foreach (int index in indices)
            _indices.Enqueue(index);
    }
}