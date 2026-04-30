using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Services;

public class EventLogService : IEventLogService
{
    private readonly ISystemEventRepository _repository;
    private readonly IThreatDetectionService _detectionService;

    public EventLogService(ISystemEventRepository repository, IThreatDetectionService detectionService)
    {
        _repository = repository;
        _detectionService = detectionService;
    }

    public SystemEvent Log(EventType type, string sourceId, string? detail = null)
    {
        if (string.IsNullOrWhiteSpace(sourceId))
            throw new ArgumentException("Source ID must not be null or empty.", nameof(sourceId));

        var evt = SystemEvent.Create(type, sourceId, detail);
        _repository.Add(evt);
        var all = _repository.GetAll().ToList();
        _detectionService.Analyze(all);
        return evt;
    }

    public IEnumerable<SystemEvent> GetAll() => _repository.GetAll();

    public IEnumerable<SystemEvent> Search(string? typeFilter, string? sourceFilter)
        => _repository.Search(typeFilter, sourceFilter);

    public void ExportToCsv(string filePath, IEnumerable<SystemEvent> events)
    {
        using var writer = new StreamWriter(filePath, append: false);
        writer.WriteLine("Id,EventType,SourceId,Detail,CreatedAt");
        foreach (var e in events)
            writer.WriteLine($"{e.Id},{e.EventType},{EscapeCsv(e.SourceId)},{EscapeCsv(e.Detail)},{e.CreatedAt:o}");
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
