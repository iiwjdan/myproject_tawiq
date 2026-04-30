// Template Method Pattern: concrete implementation of the three analysis steps
using LoginThreatDetector.Models;
using LoginThreatDetector.Strategies;

namespace LoginThreatDetector.Template;

public class LoginLogAnalyzer : LogAnalyzer
{
    private readonly IList<LoginLog> _logs;
    private readonly IDetectionStrategy _strategy;

    public LoginLogAnalyzer(IList<LoginLog> logs, IDetectionStrategy strategy)
    {
        _logs = logs;
        _strategy = strategy;
    }

    protected override List<LoginLog> LoadLogs() => new(_logs);

    protected override bool ApplyStrategy(List<LoginLog> logs) => _strategy.Detect(logs);

    protected override string GenerateReport(bool isThreat) =>
        isThreat ? "Threat Detected" : "System Safe";
}
