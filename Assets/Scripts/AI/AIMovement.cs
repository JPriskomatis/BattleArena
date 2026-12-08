using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private NavMeshAgent agent;

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(target.position);
    }
}
