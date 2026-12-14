using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Configs/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [SerializeField, Min(1)] private int _maxHealth = 100;
    [SerializeField, Min(0f)] private float _respawnDelaySeconds = 3f;
    [SerializeField, Min(1)] private int _maxEnemiesOnLevel = 5;
    [SerializeField, Min(0f)] private float _patrolSpeed = 2f;
    [SerializeField, Min(0.01f)] private float _patrolPointReachDistance = 0.1f;

    public int MaxHealth => _maxHealth;
    public float RespawnDelaySeconds => _respawnDelaySeconds;
    public int MaxEnemiesOnLevel => _maxEnemiesOnLevel;
    public float PatrolSpeed => _patrolSpeed;
    public float PatrolPointReachDistance => _patrolPointReachDistance;
}
