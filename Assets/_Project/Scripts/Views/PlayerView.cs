using System;
using R3;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerView : MonoBehaviour
{
    private const float FlatDirectionHeight = 0f;
    private const float MinLookSqrDistance = 0.0001f;
    private const int AttackLineStartIndex = 0;
    private const int AttackLineEndIndex = 1;

    [SerializeField] private CharacterController _characterController;
    [SerializeField] private LineRenderer _attackLine;
    [SerializeField, Min(0f)] private float _attackLineSeconds = 0.1f;

    private IDisposable _attackLineTimer;

    public Vector3 Position => transform.position;

    private void Awake()
    {
        _attackLine.enabled = false;
    }

    private void OnDestroy()
    {
        _attackLineTimer?.Dispose();
    }

    public void Move(Vector3 displacement)
    {
        _characterController.Move(displacement);
    }

    public void LookAt(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = FlatDirectionHeight;

        if (direction.sqrMagnitude > MinLookSqrDistance)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    public void ShowAttack(Vector3 targetPosition)
    {
        _attackLine.SetPosition(AttackLineStartIndex, transform.position);
        _attackLine.SetPosition(AttackLineEndIndex, targetPosition);
        _attackLine.enabled = true;

        _attackLineTimer?.Dispose();
        _attackLineTimer = Observable.Timer(TimeSpan.FromSeconds(_attackLineSeconds))
            .Subscribe(_ => _attackLine.enabled = false);
    }
}