using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [SerializeField, Min(0f)] private float _moveSpeed = 5f;
    [SerializeField, Min(0.1f)] private float _attacksPerSecond = 1.5f;
    [SerializeField, Min(1)] private int _damage = 25;
    [SerializeField, Min(0f)] private float _attackRadius = 3f;
    [SerializeField, Min(0.02f)] private float _targetSearchIntervalSeconds = 0.1f;

    public float MoveSpeed => _moveSpeed;
    public float AttacksPerSecond => _attacksPerSecond;
    public int Damage => _damage;
    public float AttackRadius => _attackRadius;
    public float TargetSearchIntervalSeconds => _targetSearchIntervalSeconds;
}