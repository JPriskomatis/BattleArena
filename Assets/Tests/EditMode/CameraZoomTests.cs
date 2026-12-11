// Assets/Tests/EditMode/CameraZoomTests.cs
using BattleArena.Core;
using NUnit.Framework;

public class CameraZoomTests
{
    private const float Min = 3f, Max = 15f, Speed = 2f;

    [Test]
    public void ZoomIn_FromMiddle_MovesCloser()
    {
        float result = CameraZoom.TargetRadius(10f, 1f, Speed, Min, Max);
        Assert.That(result, Is.EqualTo(8f).Within(0.0001f));
    }

    [Test]
    public void ZoomOut_FromMiddle_MovesFurther()
    {
        float result = CameraZoom.TargetRadius(10f, -1f, Speed, Min, Max);
        Assert.That(result, Is.EqualTo(12f).Within(0.0001f));
    }

    [Test]
    public void ZoomIn_NearMin_ClampsToMin()
    {
        Assert.That(CameraZoom.TargetRadius(4f, 1f, Speed, Min, Max), Is.EqualTo(Min));
    }

    [Test]
    public void ZoomOut_NearMax_ClampsToMax()
    {
        Assert.That(CameraZoom.TargetRadius(14f, -1f, Speed, Min, Max), Is.EqualTo(Max));
    }
}