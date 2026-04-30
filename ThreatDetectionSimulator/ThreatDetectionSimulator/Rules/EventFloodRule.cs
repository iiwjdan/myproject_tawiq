using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Rules;

public class EventFloodRule : IThreatRule
{
    private const int Threshold = 20;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public string RuleName => "Event Flood";

    public Alert? Check(List<SystemEvent> events)
    {
        var cutoff = DateTime.UtcNow - Window;
        var count = events.Count(e => e.CreatedAt >= cutoff);

        if (count > Threshold)
            return HighAlert.Create(
                "Event Flood Detected",
                $"{count} events in the last minute (threshold: {Threshold})");

        return null;
    }
}
