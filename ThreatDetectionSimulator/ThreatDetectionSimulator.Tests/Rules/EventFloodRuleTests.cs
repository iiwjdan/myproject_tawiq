using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;
using ThreatDetectionSimulator.Rules;

namespace ThreatDetectionSimulator.Tests.Rules;

public class EventFloodRuleTests
{
    private readonly EventFloodRule _rule = new();

    [Fact]
    public void Check_ReturnsNull_When20OrFewerEvents()
    {
        var events = Enumerable.Range(0, 20)
            .Select(i => SystemEvent.Create(EventType.LOGIN_SUCCESS, $"host-{i}"))
            .ToList();

        var result = _rule.Check(events);

        Assert.Null(result);
    }

    [Fact]
    public void Check_ReturnsHighAlert_WhenMoreThan20Events()
    {
        var events = Enumerable.Range(0, 21)
            .Select(i => SystemEvent.Create(EventType.LOGIN_SUCCESS, $"host-{i}"))
            .ToList();

        var result = _rule.Check(events);

        Assert.IsType<HighAlert>(result);
    }

    [Fact]
    public void Check_ReturnsNull_WhenNoEvents()
    {
        var result = _rule.Check(new List<SystemEvent>());
        Assert.Null(result);
    }

    [Fact]
    public void Check_CountsMixedEventTypes()
    {
        var events = Enumerable.Range(0, 21).Select(i => (i % 3) switch
        {
            0 => SystemEvent.Create(EventType.LOGIN_SUCCESS, "h"),
            1 => SystemEvent.Create(EventType.LOGIN_FAILED, "h"),
            _ => SystemEvent.Create(EventType.ACTION_EXECUTED, "h")
        }).ToList();

        var result = _rule.Check(events);

        Assert.IsType<HighAlert>(result);
    }
}
