using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Interfaces;

public interface ISystemEventRepository : IRepository<SystemEvent>
{
    IEnumerable<SystemEvent> Search(string? typeFilter, string? sourceFilter);
    IEnumerable<SystemEvent> GetSince(DateTime since);
}
