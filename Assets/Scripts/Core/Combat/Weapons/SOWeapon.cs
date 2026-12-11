using UnityEngine;

[CreateAssetMenu(fileName = "SOWeapon", menuName = "Weapons/Weapon")]
public class SOWeapon : ScriptableObject
{
    public string weaponName;
    public float attackSpeed;
    public int damage;
}
