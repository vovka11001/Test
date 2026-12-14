using System;
using R3;
using UnityEngine;
using Zenject;

public class PlayerMovementPresenter : IInitializable, IDisposable
{
    private const float FlatMoveHeight = 0f;
    private const float MinMoveInputSqrMagnitude = 0.0001f;

    private readonly PlayerConfig _config;
    private readonly PlayerInputView _inputView;
    private readonly PlayerView _playerView;
    private readonly PlayerModel _playerModel;
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    public PlayerMovementPresenter(PlayerConfig config, PlayerInputView inputView, PlayerView playerView,
        PlayerModel playerModel)
    {
        _config = config;
        _inputView = inputView;
        _playerView = playerView;
        _playerModel = playerModel;
    }

    public void Initialize()
    {
        Observable.EveryUpdate().Subscribe(_ => UpdateMovement()).AddTo(_subscriptions);
    }

    public void Dispose()
    {
        _subscriptions.Dispose();
    }

    private void UpdateMovement()
    {
        Vector2 moveInput = _inputView.ReadMoveInput();
        bool isMoving = moveInput.sqrMagnitude > MinMoveInputSqrMagnitude;

        _playerModel.SetMoving(isMoving);

        if (isMoving == false)
            return;

        Vector3 moveDirection = new Vector3(moveInput.x, FlatMoveHeight, moveInput.y);

        _playerView.Move(moveDirection * (_config.MoveSpeed * Time.deltaTime));
        _playerView.LookAt(_playerView.Position + moveDirection);
    }
}
