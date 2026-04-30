using Moq;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Services;

namespace ThreatDetectionSimulator.Tests.Services;

public class EventLogServiceTests
{
    private readonly Mock<ISystemEventRepository> _repoMock = new();
    private readonly Mock<IThreatDetectionService> _detectionMock = new();

    private EventLogService CreateService() =>
        new(_repoMock.Object, _detectionMock.Object);

    [Fact]
    public void Log_CallsRepositoryAdd_WithCorrectEventType()
    {
        var service = CreateService();
        _detectionMock.Setup(d => d.Analyze(It.IsAny<List<SystemEvent>>()))
                      .Returns(Enumerable.Empty<ThreatDetectionSimulator.Models.Alerts.Alert>());

        service.Log(EventType.LOGIN_SUCCESS, "host-01", null);

        _repoMock.Verify(r => r.Add(It.Is<SystemEvent>(
            e => e.EventType == EventType.LOGIN_SUCCESS)), Times.Once);
    }

    [Fact]
    public void Log_CallsRepositoryAdd_WithCorrectSourceId()
    {
        var service = CreateService();
        _detectionMock.Setup(d => d.Analyze(It.IsAny<List<SystemEvent>>()))
                      .Returns(Enumerable.Empty<ThreatDetectionSimulator.Models.Alerts.Alert>());

        service.Log(EventType.LOGIN_FAILED, "workstation-42", null);

        _repoMock.Verify(r => r.Add(It.Is<SystemEvent>(
            e => e.SourceId == "workstation-42")), Times.Once);
    }

    [Fact]
    public void Log_ReturnsPersistedEvent()
    {
        var service = CreateService();
        _detectionMock.Setup(d => d.Analyze(It.IsAny<List<SystemEvent>>()))
                      .Returns(Enumerable.Empty<ThreatDetectionSimulator.Models.Alerts.Alert>());
        SystemEvent? capturedEvent = null;
        _repoMock.Setup(r => r.Add(It.IsAny<SystemEvent>()))
                 .Callback<SystemEvent>(e => capturedEvent = e);

        var result = service.Log(EventType.ACTION_EXECUTED, "svc-01", "detail");

        Assert.NotNull(result);
        Assert.Same(capturedEvent, result);
    }

    [Fact]
    public void Log_CallsDetailField_WhenProvided()
    {
        var service = CreateService();
        _detectionMock.Setup(d => d.Analyze(It.IsAny<List<SystemEvent>>()))
                      .Returns(Enumerable.Empty<ThreatDetectionSimulator.Models.Alerts.Alert>());

        service.Log(EventType.ACTION_EXECUTED, "host-01", "sudo rm -rf");

        _repoMock.Verify(r => r.Add(It.Is<SystemEvent>(
            e => e.Detail == "sudo rm -rf")), Times.Once);
    }

    [Fact]
    public void Log_TriggersAnalyze_AfterPersisting()
    {
        var service = CreateService();
        var events = new List<SystemEvent> { SystemEvent.Create(EventType.LOGIN_SUCCESS, "x") };
        _repoMock.Setup(r => r.GetAll()).Returns(events);
        _detectionMock.Setup(d => d.Analyze(It.IsAny<List<SystemEvent>>()))
                      .Returns(Enumerable.Empty<ThreatDetectionSimulator.Models.Alerts.Alert>());

        service.Log(EventType.LOGIN_SUCCESS, "x", null);

        _detectionMock.Verify(d => d.Analyze(It.IsAny<List<SystemEvent>>()), Times.Once);
    }
}
