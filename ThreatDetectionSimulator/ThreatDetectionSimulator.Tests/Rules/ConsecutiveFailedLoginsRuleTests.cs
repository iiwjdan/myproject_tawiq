using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;
using ThreatDetectionSimulator.Rules;

namespace ThreatDetectionSimulator.Tests.Rules;

public class ConsecutiveFailedLoginsRuleTests
{
    private readonly ConsecutiveFailedLoginsRule _rule = new();

    private static SystemEvent MakeEvent(EventType type, string source)
        => SystemEvent.Create(type, source);

    [Fact]
    public void Check_ReturnsNull_WhenFewerThan5FailedLogins()
    {
        var events = Enumerable.Range(0, 4)
            .Select(_ => MakeEvent(EventType.LOGIN_FAILED, "host-01"))
            .ToList();

        var result = _rule.Check(events);

        Assert.Null(result);
    }

    [Fact]
    public void Check_ReturnsHighAlert_When5OrMoreFailedLogins()
    {
        var events = Enumerable.Range(0, 5)
            .Select(_ => MakeEvent(EventType.LOGIN_FAILED, "host-01"))
            .ToList();

        var result = _rule.Check(events);

        Assert.IsType<HighAlert>(result);
    }

    [Fact]
    public void Check_ReturnsNull_WhenFailedLoginsFromDifferentSources()
    {
        var events = Enumerable.Range(0, 5)
            .Select(i => MakeEvent(EventType.LOGIN_FAILED, $"host-{i:D2}"))
            .ToList();

        var result = _rule.Check(events);

        Assert.Null(result);
    }

    [Fact]
    public void Check_ReturnsNull_WhenNoEvents()
    {
        var result = _rule.Check(new List<SystemEvent>());

        Assert.Null(result);
    }

    [Fact]
    public void RuleName_IsNotEmpty()
    {
        Assert.False(string.IsNullOrWhiteSpace(_rule.RuleName));
    }
}
