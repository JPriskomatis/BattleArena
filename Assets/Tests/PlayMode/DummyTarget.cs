using UnityEngine;

public class DummyTarget : MonoBehaviour, IDamageable
{
    public int Hits;
    public int TotalDamage;

    public void TakeDamage(int damage)
    {
        Hits++;
        TotalDamage += damage;
    }
}