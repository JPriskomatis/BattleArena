using UnityEngine;

public class EnemyCharacter : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 100;
    public void TakeDamage(int damage)
    {
        health -= damage;
    }
}
