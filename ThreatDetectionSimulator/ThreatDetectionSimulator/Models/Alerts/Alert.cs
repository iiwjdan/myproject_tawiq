namespace ThreatDetectionSimulator.Models.Alerts;

public abstract class Alert : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    protected Alert() { }

    protected static TAlert Create<TAlert>(string title, string message)
        where TAlert : Alert, new()
        => new TAlert { Title = title, Message = message };

    public abstract Color GetDisplayColor();
    public abstract string GetSeverityLabel();
}
