using System.Collections.Generic;
using BattleArena.Core;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public SOWeapon weapon;
    private List<IDamageable> damagedEnemies = new List<IDamageable>();

    [SerializeField] private Collider attackCollider;

    private readonly HitTracker hitTracker = new HitTracker();

    private void Awake()
    {
        if (attackCollider == null) attackCollider = GetComponent<Collider>();
        attackCollider.enabled = false;
    }
    public void BeginAttack()
    {
        attackCollider.enabled = true;
    }
    
    public void FinishAttack()
    {
        attackCollider.enabled = false;
        hitTracker.Reset();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IDamageable damageable)) return;

        if (hitTracker.TryRegisterHit(damageable))
        {
            damageable.TakeDamage(weapon.damage);
        }
    }

}
