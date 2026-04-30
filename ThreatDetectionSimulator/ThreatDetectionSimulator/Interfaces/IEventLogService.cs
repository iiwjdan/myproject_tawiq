using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Interfaces;

public interface IEventLogService
{
    SystemEvent Log(EventType type, string sourceId, string? detail = null);
    IEnumerable<SystemEvent> GetAll();
    IEnumerable<SystemEvent> Search(string? typeFilter, string? sourceFilter);
    void ExportToCsv(string filePath, IEnumerable<SystemEvent> events);
}
