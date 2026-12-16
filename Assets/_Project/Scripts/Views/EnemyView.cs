using System;
using R3;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyView : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;

    public Vector3 Position => transform.position;

    private bool HasReachedDestination => _agent.pathPending == false && _agent.remainingDistance <= _agent.stoppingDistance;

    public Observable<Unit> ObserveDestinationReached(TimeSpan checkInterval)
    {
        return Observable.Interval(checkInterval).Where(_ => HasReachedDestination);
    }

    public void SetMoveSpeed(float speed)
    {
        _agent.speed = speed;
    }

    public void SetStoppingDistance(float stoppingDistance)
    {
        _agent.stoppingDistance = stoppingDistance;
    }

    public void PlaceAt(Vector3 position)
    {
        _agent.Warp(position);
    }

    public void MoveTo(Vector3 destination)
    {
        _agent.SetDestination(destination);
    }

    public void Despawn()
    {
        Destroy(gameObject);
    }

    public class Factory : PlaceholderFactory<EnemyView> { }
}