using System;
using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private NavMeshAgent agent;


    public void MoveToPlayer()
    {
        agent.SetDestination(target.position);
    }

    public bool HasReachedPlayer()
    {
        return agent.hasPath && agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending;
    }

    public void StopMovement()
    {
        agent.ResetPath();
    }

}
