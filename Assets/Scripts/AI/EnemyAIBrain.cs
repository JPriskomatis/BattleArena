using UnityEngine;

public class EnemyAIBrain : MonoBehaviour, IDamageable
{
    [Header("Enemy Stats")]
    [SerializeField] private int maxHealth = 100;

    [Header("Enemy Components")]
    [SerializeField] private Animator anim;

    [Header("AI Components")]
    private AIMovement aiMovement;

    private int currentHealth;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        aiMovement = GetComponent<AIMovement>();
        currentHealth = maxHealth;
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        anim.SetTrigger("Hit");
    }
}
