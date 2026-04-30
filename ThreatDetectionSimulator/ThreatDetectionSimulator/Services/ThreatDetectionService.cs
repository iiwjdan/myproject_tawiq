using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Services;

public class ThreatDetectionService : IThreatDetectionService
{
    private readonly IEnumerable<IThreatRule> _rules;
    private readonly IAlertRepository _alertRepository;

    public ThreatDetectionService(IEnumerable<IThreatRule> rules, IAlertRepository alertRepository)
    {
        _rules = rules;
        _alertRepository = alertRepository;
    }

    public IEnumerable<Alert> Analyze(List<SystemEvent> events)
    {
        var newAlerts = new List<Alert>();
        foreach (var rule in _rules)
        {
            var alert = rule.Check(events);
            if (alert is not null)
            {
                _alertRepository.Add(alert);
                newAlerts.Add(alert);
            }
        }
        return newAlerts;
    }
}
