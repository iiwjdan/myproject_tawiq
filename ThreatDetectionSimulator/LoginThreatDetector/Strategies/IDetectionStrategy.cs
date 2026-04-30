// Strategy Pattern: interchangeable detection rule interface
using LoginThreatDetector.Models;

namespace LoginThreatDetector.Strategies;

public interface IDetectionStrategy
{
    bool Detect(IList<LoginLog> logs);
}
