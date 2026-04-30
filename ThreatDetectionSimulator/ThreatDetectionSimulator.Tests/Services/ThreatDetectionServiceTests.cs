using Moq;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;
using ThreatDetectionSimulator.Services;

namespace ThreatDetectionSimulator.Tests.Services;

public class ThreatDetectionServiceTests
{
    private readonly Mock<IAlertRepository> _alertRepoMock = new();

    private ThreatDetectionService CreateService(params IThreatRule[] rules)
        => new(rules, _alertRepoMock.Object);

    [Fact]
    public void Analyze_ReturnsEmpty_WhenNoRulesFire()
    {
        var ruleMock = new Mock<IThreatRule>();
        ruleMock.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns((Alert?)null);
        var service = CreateService(ruleMock.Object);

        var result = service.Analyze(new List<SystemEvent>());

        Assert.Empty(result);
    }

    [Fact]
    public void Analyze_PersistsAlert_WhenRuleFires()
    {
        var alert = HighAlert.Create("Test", "Message");
        var ruleMock = new Mock<IThreatRule>();
        ruleMock.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns(alert);
        var service = CreateService(ruleMock.Object);

        service.Analyze(new List<SystemEvent>());

        _alertRepoMock.Verify(r => r.Add(alert), Times.Once);
    }

    [Fact]
    public void Analyze_ReturnsAllFiringAlerts()
    {
        var alert1 = HighAlert.Create("A", "A");
        var alert2 = MediumAlert.Create("B", "B");
        var rule1 = new Mock<IThreatRule>();
        rule1.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns(alert1);
        var rule2 = new Mock<IThreatRule>();
        rule2.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns(alert2);
        var service = CreateService(rule1.Object, rule2.Object);

        var result = service.Analyze(new List<SystemEvent>()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Contains(alert1, result);
        Assert.Contains(alert2, result);
    }

    [Fact]
    public void Analyze_IteratesAllRules_EvenIfFirstFires()
    {
        var alert = HighAlert.Create("X", "X");
        var rule1 = new Mock<IThreatRule>();
        rule1.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns(alert);
        var rule2 = new Mock<IThreatRule>();
        rule2.Setup(r => r.Check(It.IsAny<List<SystemEvent>>())).Returns((Alert?)null);
        var service = CreateService(rule1.Object, rule2.Object);

        service.Analyze(new List<SystemEvent>());

        rule2.Verify(r => r.Check(It.IsAny<List<SystemEvent>>()), Times.Once);
    }
}
