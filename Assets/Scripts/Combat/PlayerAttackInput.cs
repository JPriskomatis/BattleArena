using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackInput : MonoBehaviour
{
    private AttackAction attackAction;

    private void Awake()
    {
        attackAction = GetComponent<AttackAction>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        attackAction.TryAttack();
    }
}
