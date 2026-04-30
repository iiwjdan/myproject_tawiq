using LoginThreatDetector.Factory;
using LoginThreatDetector.Strategies;

namespace LoginThreatDetector.Tests;

[TestFixture]
public class StrategyFactoryTests
{
    [Test]
    public void Create_Failed_LowerCase_ReturnsFailedLoginStrategy() =>
        Assert.That(StrategyFactory.Create("failed"), Is.InstanceOf<FailedLoginStrategy>());

    [Test]
    public void Create_Failed_UpperCase_ReturnsFailedLoginStrategy() =>
        Assert.That(StrategyFactory.Create("FAILED"), Is.InstanceOf<FailedLoginStrategy>());

    [Test]
    public void Create_UnknownType_ThrowsArgumentException() =>
        Assert.Throws<ArgumentException>(() => StrategyFactory.Create("unknown"));
}
