// Assets/Tests/EditMode/HealthTests.cs
using System;
using BattleArena.Core;
using NUnit.Framework;

public class HealthTests
{
    [Test]
    public void NewHealth_StartsFull()
    {
        var health = new Health(100);
        Assert.That(health.Current, Is.EqualTo(100));
        Assert.That(health.IsDead, Is.False);
    }

    [Test]
    public void TakeDamage_ReducesCurrent()
    {
        var health = new Health(100);
        health.TakeDamage(30);
        Assert.That(health.Current, Is.EqualTo(70));
    }

    [Test]
    public void TakeDamage_MoreThanCurrent_StopsAtZero()
    {
        var health = new Health(50);
        health.TakeDamage(80);
        Assert.That(health.Current, Is.EqualTo(0));
        Assert.That(health.IsDead, Is.True);
    }

    [Test]
    public void Died_HitAfterDeath_FiresOnlyOnce()
    {
        var health = new Health(50);
        int deaths = 0;
        health.Died += () => deaths++;

        health.TakeDamage(50);
        health.TakeDamage(10);

        Assert.That(deaths, Is.EqualTo(1));
    }

    [Test]
    public void Damaged_ReportsAmount()
    {
        var health = new Health(100);
        int reported = 0;
        health.Damaged += amount => reported = amount;

        health.TakeDamage(15);

        Assert.That(reported, Is.EqualTo(15));
    }

    [Test]
    public void TakeDamage_Negative_Throws()
    {
        var health = new Health(100);
        Assert.Throws<ArgumentOutOfRangeException>(() => health.TakeDamage(-5));
    }

    [TestCase(0)]
    [TestCase(-10)]
    public void Constructor_NonPositiveMax_Throws(int max)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Health(max));
    }
}