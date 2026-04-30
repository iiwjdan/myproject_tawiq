using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Rules;

public class ExcessiveActionsRule : IThreatRule
{
    private const int Threshold = 15;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

    public string RuleName => "Excessive Actions";

    public Alert? Check(List<SystemEvent> events)
    {
        var cutoff = DateTime.UtcNow - Window;
        var count = events.Count(e =>
            e.EventType == EventType.ACTION_EXECUTED &&
            e.CreatedAt >= cutoff);

        if (count > Threshold)
            return MediumAlert.Create(
                "Excessive Activity",
                $"{count} actions executed in the last 2 minutes (threshold: {Threshold})");

        return null;
    }
}
