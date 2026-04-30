namespace LoginThreatDetector.Tests;

[TestFixture]
public class LoginLogTests
{
    [Test]
    public void Constructor_SetsAllFields()
    {
        var timestamp = new DateTime(2026, 4, 29, 10, 0, 0);
        var log = new Models.LoginLog("alice", "FAILED", timestamp);

        Assert.That(log.Username, Is.EqualTo("alice"));
        Assert.That(log.Status, Is.EqualTo("FAILED"));
        Assert.That(log.Timestamp, Is.EqualTo(timestamp));
    }
}
