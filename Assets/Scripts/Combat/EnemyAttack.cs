using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private AttackAction attackAction;

    private void Awake()
    {
        attackAction = GetComponent<AttackAction>();
    }

    public void AttackPlayer()
    {
        attackAction.TryAttack();
    }
}
