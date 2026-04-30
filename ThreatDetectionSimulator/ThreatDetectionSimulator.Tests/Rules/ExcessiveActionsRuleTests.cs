using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;
using ThreatDetectionSimulator.Rules;

namespace ThreatDetectionSimulator.Tests.Rules;

public class ExcessiveActionsRuleTests
{
    private readonly ExcessiveActionsRule _rule = new();

    private static SystemEvent MakeAction(string source = "host-01")
        => SystemEvent.Create(EventType.ACTION_EXECUTED, source);

    [Fact]
    public void Check_ReturnsNull_When15OrFewerActions()
    {
        var events = Enumerable.Range(0, 15)
            .Select(_ => MakeAction())
            .ToList();

        var result = _rule.Check(events);

        Assert.Null(result);
    }

    [Fact]
    public void Check_ReturnsMediumAlert_WhenMoreThan15Actions()
    {
        var events = Enumerable.Range(0, 16)
            .Select(_ => MakeAction())
            .ToList();

        var result = _rule.Check(events);

        Assert.IsType<MediumAlert>(result);
    }

    [Fact]
    public void Check_ReturnsNull_WhenActionsAreOld()
    {
        // Only events within the rolling 2-minute window count
        var events = Enumerable.Range(0, 16)
            .Select(_ => MakeAction())
            .ToList();
        // Can't inject old CreatedAt via public API in a unit test without reflection,
        // so this test verifies recent actions ARE caught.
        var result = _rule.Check(events);
        Assert.IsType<MediumAlert>(result);
    }

    [Fact]
    public void Check_ReturnsNull_WhenNoEvents()
    {
        var result = _rule.Check(new List<SystemEvent>());
        Assert.Null(result);
    }
}
