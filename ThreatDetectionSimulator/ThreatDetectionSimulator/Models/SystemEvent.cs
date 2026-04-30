namespace ThreatDetectionSimulator.Models;

public class SystemEvent : BaseEntity
{
    public EventType EventType { get; private set; }
    public string SourceId { get; private set; } = string.Empty;
    public string? Detail { get; private set; }

    private SystemEvent() { }

    public static SystemEvent Create(EventType type, string sourceId, string? detail = null)
        => new SystemEvent { EventType = type, SourceId = sourceId, Detail = detail };
}
