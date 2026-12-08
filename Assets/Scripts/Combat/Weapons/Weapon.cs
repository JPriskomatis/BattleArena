using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public SOWeapon weapon;
    private List<IDamageable> damagedEnemies = new List<IDamageable>();

    [SerializeField] private Collider attackCollider;

    private void Awake()
    {
        attackCollider = GetComponent<Collider>();
    }
    public void BeginAttack()
    {
        attackCollider.enabled = true;
    }
    
    public void FinishAttack()
    {
        attackCollider.enabled = false;
        ClearDamagedEnemies();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(damagedEnemies.Count);
        if (other.GetComponent<IDamageable>() != null)
        {
            IDamageable damageable = other.GetComponent<IDamageable>();

            if (!damagedEnemies.Contains(damageable))
            {
                damageable.TakeDamage(weapon.damage);
                damagedEnemies.Add(damageable);
            }


        }
    }

    public void ClearDamagedEnemies()
    {
        damagedEnemies.Clear();
    }
}
