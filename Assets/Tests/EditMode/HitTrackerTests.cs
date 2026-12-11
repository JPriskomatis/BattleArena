using BattleArena.Core;
using NUnit.Framework;

public class HitTrackerTests
{
    private HitTracker tracker;

    [SetUp]
    public void SetUp() => tracker = new HitTracker();

    [Test]
    public void FirstHit_IsRegistered()
    {
        Assert.That(tracker.TryRegisterHit(new FakeDamageable()), Is.True);
    }

    [Test]
    public void SameTargetTwice_OnlyFirstCounts()
    {
        var enemy = new FakeDamageable();
        tracker.TryRegisterHit(enemy);
        Assert.That(tracker.TryRegisterHit(enemy), Is.False);
        Assert.That(tracker.Count, Is.EqualTo(1));
    }

    [Test]
    public void TwoDifferentTargets_BothCount()
    {
        tracker.TryRegisterHit(new FakeDamageable());
        tracker.TryRegisterHit(new FakeDamageable());
        Assert.That(tracker.Count, Is.EqualTo(2));
    }

    [Test]
    public void Reset_AllowsHittingSameTargetAgain()
    {
        var enemy = new FakeDamageable();
        tracker.TryRegisterHit(enemy);
        tracker.Reset();
        Assert.That(tracker.TryRegisterHit(enemy), Is.True);
    }

    [Test]
    public void Null_IsIgnored()
    {
        Assert.That(tracker.TryRegisterHit(null), Is.False);
    }
}