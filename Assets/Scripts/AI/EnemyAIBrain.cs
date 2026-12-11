using BattleArena.Core;
using UnityEngine;

public class EnemyAIBrain : MonoBehaviour, IDamageable
{
    [Header("Enemy Stats")]
    [SerializeField] private int maxHealth = 100;

    [Header("Enemy Components")]
    [SerializeField] private Animator anim;

    [Header("AI Components")]
    private AIMovement aiMovement;

    public Health Health { get; private set; }


    private void Awake()
    {
        anim = GetComponent<Animator>();
        aiMovement = GetComponent<AIMovement>();

        Health = new Health(maxHealth);
        Health.Died += OnDied;
    }
    public void TakeDamage(int damage)
    {
        if (Health.IsDead) return;

        Health.TakeDamage(damage);
        if (!Health.IsDead) anim.SetTrigger("Hit");
    }

    private void OnDied()
    {
        //The agent will enter the Death state;
        Debug.Log($"{name} died", this);
    }
}
