using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private AttackAction attackAction;

    //private void OnEnable()
    //{
    //    AIMovement.OnReachedPlayer += AttackPlayer;
    //}

    //private void OnDisable()
    //{
    //    AIMovement.OnReachedPlayer -= AttackPlayer;
    //}

    private void Awake()
    {
        attackAction = GetComponent<AttackAction>();
    }

    public void AttackPlayer()
    {
        attackAction.TryAttack();
    }
}
