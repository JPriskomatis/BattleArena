using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private NavMeshAgent agent;

    private EnemyAttack enemyAttack;

    private void Awake()
    {
        enemyAttack = GetComponent<EnemyAttack>();
    }


    void FixedUpdate()
    {
        Vector3 offset = target.position - transform.position;

        if (offset.sqrMagnitude <= agent.stoppingDistance)
        {
            agent.ResetPath();
            enemyAttack.AttackPlayer();
        }
        else
        {
            agent.SetDestination(target.position);
        }
    }
}
