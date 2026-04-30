using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Interfaces;

public interface IThreatRule
{
    string RuleName { get; }
    Alert? Check(List<SystemEvent> events);
}
