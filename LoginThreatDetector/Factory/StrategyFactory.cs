// Factory Method Pattern: creates the correct IDetectionStrategy from a string selector
using LoginThreatDetector.Strategies;

namespace LoginThreatDetector.Factory;

public static class StrategyFactory
{
    public static IDetectionStrategy Create(string type)
    {
        if (string.Equals(type, "failed", StringComparison.OrdinalIgnoreCase))
            return new FailedLoginStrategy();

        throw new ArgumentException($"Unknown strategy type: '{type}'", nameof(type));
    }
}
