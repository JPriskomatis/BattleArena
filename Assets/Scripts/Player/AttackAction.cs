using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using System;
public class AttackAction : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackSpeed = 0.5f;

    [SerializeField] private Animator anim;
    private bool readyToAttack = true;

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (readyToAttack)
        {
            anim.SetTrigger("Attack");
            Debug.Log("Attack");
            readyToAttack = false;
            AttackCooldown().Forget();
        }
    }

    private async UniTask AttackCooldown()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(attackSpeed));
        readyToAttack = true;
    }
}
