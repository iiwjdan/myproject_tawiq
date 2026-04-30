using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Interfaces;

public interface IThreatDetectionService
{
    IEnumerable<Alert> Analyze(List<SystemEvent> events);
}
