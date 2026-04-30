// Template Method Pattern: defines the fixed analysis algorithm sequence
using LoginThreatDetector.Models;

namespace LoginThreatDetector.Template;

public abstract class LogAnalyzer
{
    public string AnalyzeLogs()
    {
        var logs = LoadLogs();
        var isThreat = ApplyStrategy(logs);
        return GenerateReport(isThreat);
    }

    protected abstract List<LoginLog> LoadLogs();
    protected abstract bool ApplyStrategy(List<LoginLog> logs);
    protected abstract string GenerateReport(bool isThreat);
}
