using LoginThreatDetector.Models;
using LoginThreatDetector.Strategies;

namespace LoginThreatDetector.Tests;

[TestFixture]
public class FailedLoginStrategyTests
{
    private FailedLoginStrategy _strategy = null!;

    [SetUp]
    public void SetUp() => _strategy = new FailedLoginStrategy();

    private static LoginLog Failed(string user = "u") =>
        new(user, "FAILED", DateTime.Now);

    private static LoginLog Success(string user = "u") =>
        new(user, "SUCCESS", DateTime.Now);

    [Test]
    public void Detect_ZeroFailed_ReturnsFalse() =>
        Assert.That(_strategy.Detect([]), Is.False);

    [Test]
    public void Detect_TwoFailed_ReturnsFalse() =>
        Assert.That(_strategy.Detect([Failed(), Failed()]), Is.False);

    [Test]
    public void Detect_ThreeFailed_ReturnsTrue() =>
        Assert.That(_strategy.Detect([Failed(), Failed(), Failed()]), Is.True);

    [Test]
    public void Detect_FiveFailed_ReturnsTrue() =>
        Assert.That(_strategy.Detect([Failed(), Failed(), Failed(), Failed(), Failed()]), Is.True);

    [Test]
    public void Detect_ThreeSuccess_NoFailed_ReturnsFalse() =>
        Assert.That(_strategy.Detect([Success(), Success(), Success()]), Is.False);

    [Test]
    public void Detect_TwoFailedFiveSuccess_ReturnsFalse() =>
        Assert.That(_strategy.Detect([Failed(), Failed(), Success(), Success(), Success(), Success(), Success()]), Is.False);

    [Test]
    public void Detect_ThreeFailedFiveSuccess_ReturnsTrue() =>
        Assert.That(_strategy.Detect([Failed(), Failed(), Failed(), Success(), Success(), Success(), Success(), Success()]), Is.True);
}
