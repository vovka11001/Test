using System;
using R3;

public class PlayerModel : IDisposable
{
    private readonly ReactiveProperty<bool> _isMoving = new ReactiveProperty<bool>(false);

    public ReadOnlyReactiveProperty<bool> IsMoving => _isMoving;

    public void SetMoving(bool isMoving)
    {
        _isMoving.Value = isMoving;
    }

    public void Dispose()
    {
        _isMoving.Dispose();
    }
}
