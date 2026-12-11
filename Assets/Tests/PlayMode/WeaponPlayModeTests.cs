using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class WeaponPlayModeTests
{
    private GameObject weaponObject;
    private GameObject targetObject;
    private SOWeapon weaponData;
    private Weapon weapon;
    private DummyTarget target;

    [SetUp]
    public void SetUp()
    {
        weaponData = ScriptableObject.CreateInstance<SOWeapon>();
        weaponData.damage = 25;
        weaponData.attackSpeed = 0.5f;

        // Weapon: trigger collider + kinematic rigidbody, both at the origin.
        weaponObject = new GameObject("TestWeapon");
        weaponObject.AddComponent<BoxCollider>().isTrigger = true;
        var body = weaponObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        weapon = weaponObject.AddComponent<Weapon>(); // Awake runs here and finds the collider
        weapon.weapon = weaponData;

        // Target with TWO colliders, like an enemy with body and head hitboxes.
        targetObject = new GameObject("TestTarget");
        targetObject.AddComponent<BoxCollider>();
        targetObject.AddComponent<SphereCollider>().radius = 0.3f;
        target = targetObject.AddComponent<DummyTarget>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.Destroy(weaponObject);
        Object.Destroy(targetObject);
        Object.Destroy(weaponData);
    }

    private static IEnumerator WaitPhysicsSteps(int steps)
    {
        for (int i = 0; i < steps; i++)
            yield return new WaitForFixedUpdate();
    }

    [UnityTest]
    public IEnumerator Weapon_BeforeAttack_DealsNoDamage()
    {
        yield return WaitPhysicsSteps(3);
        Assert.That(target.Hits, Is.EqualTo(0));
    }

    [UnityTest]
    public IEnumerator OneSwing_TargetWithTwoColliders_IsDamagedOnce()
    {
        weapon.BeginAttack();
        yield return WaitPhysicsSteps(3);

        Assert.That(target.Hits, Is.EqualTo(1));
        Assert.That(target.TotalDamage, Is.EqualTo(25));
    }

    [UnityTest]
    public IEnumerator SecondSwing_SameTarget_IsDamagedAgain()
    {
        weapon.BeginAttack();
        yield return WaitPhysicsSteps(3);
        weapon.FinishAttack();
        yield return WaitPhysicsSteps(1);

        weapon.BeginAttack();
        yield return WaitPhysicsSteps(3);

        Assert.That(target.Hits, Is.EqualTo(2));
    }
}