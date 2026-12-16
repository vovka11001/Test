public class PatrolPointReservations
{
    private const int NoReservations = 0;

    private readonly int[] _reservationCounts;

    public PatrolPointReservations(int pointsCount)
    {
        _reservationCounts = new int[pointsCount];
    }

    public bool IsFree(int pointIndex)
    {
        return _reservationCounts[pointIndex] == NoReservations;
    }

    public void Reserve(int pointIndex)
    {
        _reservationCounts[pointIndex]++;
    }

    public void Release(int pointIndex)
    {
        _reservationCounts[pointIndex]--;
    }
}