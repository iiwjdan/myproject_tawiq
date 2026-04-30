// Model: represents one login attempt (used by Strategy and Template Method patterns)
namespace LoginThreatDetector.Models;

public class LoginLog
{
    public string Username { get; }
    public string Status { get; }
    public DateTime Timestamp { get; }

    public LoginLog(string username, string status, DateTime timestamp)
    {
        Username = username;
        Status = status;
        Timestamp = timestamp;
    }
}
