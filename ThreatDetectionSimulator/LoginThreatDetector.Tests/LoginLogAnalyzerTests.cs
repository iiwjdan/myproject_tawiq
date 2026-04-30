using LoginThreatDetector.Models;
using LoginThreatDetector.Strategies;
using LoginThreatDetector.Template;

namespace LoginThreatDetector.Tests;

[TestFixture]
public class LoginLogAnalyzerTests
{
    private static LoginLog Failed() => new("user", "FAILED", DateTime.Now);
    private static LoginLog Success() => new("user", "SUCCESS", DateTime.Now);

    [Test]
    public void AnalyzeLogs_ThreeFailed_ReturnsThreatDetected()
    {
        var logs = new List<LoginLog> { Failed(), Failed(), Failed() };
        var analyzer = new LoginLogAnalyzer(logs, new FailedLoginStrategy());

        Assert.That(analyzer.AnalyzeLogs(), Is.EqualTo("Threat Detected"));
    }

    [Test]
    public void AnalyzeLogs_TwoFailed_ReturnsSystemSafe()
    {
        var logs = new List<LoginLog> { Failed(), Failed() };
        var analyzer = new LoginLogAnalyzer(logs, new FailedLoginStrategy());

        Assert.That(analyzer.AnalyzeLogs(), Is.EqualTo("System Safe"));
    }

    [Test]
    public void AnalyzeLogs_EmptyList_ReturnsSystemSafe()
    {
        var analyzer = new LoginLogAnalyzer([], new FailedLoginStrategy());

        Assert.That(analyzer.AnalyzeLogs(), Is.EqualTo("System Safe"));
    }
}
