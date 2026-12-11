using BattleArena.Core;
using NUnit.Framework;

public class NoiseRulesTests
{
    [TestCase(0f, 0f, TestName = "Standing is silent")]
    [TestCase(2f, 0f, TestName = "Walking is silent")]
    [TestCase(2.05f, 0f, TestName = "Inside the margin is silent")]
    [TestCase(5f, 8f, TestName = "Running makes noise")]
    public void NoiseRadius_DependsOnSpeed(float speed, float expected)
    {
        float radius = NoiseRules.NoiseRadius(speed, walkSpeed: 2f, speedMargin: 0.1f, runNoiseRadius: 8f);
        Assert.That(radius, Is.EqualTo(expected));
    }
}