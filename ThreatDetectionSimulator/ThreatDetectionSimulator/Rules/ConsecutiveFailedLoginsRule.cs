using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Rules;

public class ConsecutiveFailedLoginsRule : IThreatRule
{
    private const int Threshold = 5;

    public string RuleName => "Consecutive Failed Logins";

    public Alert? Check(List<SystemEvent> events)
    {
        var groups = events
            .Where(e => e.EventType == EventType.LOGIN_FAILED)
            .GroupBy(e => e.SourceId);

        foreach (var group in groups)
        {
            var sorted = group.OrderBy(e => e.CreatedAt).ToList();
            int consecutive = 0;
            foreach (var evt in sorted)
            {
                consecutive++;
                if (consecutive >= Threshold)
                    return HighAlert.Create(
                        "Brute Force Detected",
                        $"{Threshold}+ consecutive failed logins from {group.Key}");
            }
        }
        return null;
    }
}
