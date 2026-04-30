// Strategy Pattern: concrete strategy — returns true when 3 or more FAILED logins exist
using LoginThreatDetector.Models;

namespace LoginThreatDetector.Strategies;

public class FailedLoginStrategy : IDetectionStrategy
{
    public bool Detect(IList<LoginLog> logs)
    {
        var count = logs.Count(l => l.Status == "FAILED");
        return count >= 3;
    }
}
