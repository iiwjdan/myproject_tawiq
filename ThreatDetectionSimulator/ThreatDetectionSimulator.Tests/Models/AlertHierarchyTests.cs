using System.Drawing;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Tests.Models;

public class AlertHierarchyTests
{
    [Fact]
    public void HighAlert_GetDisplayColor_ReturnsRed()
    {
        var alert = HighAlert.Create("T", "M");
        Assert.Equal(Color.Red, alert.GetDisplayColor());
    }

    [Fact]
    public void MediumAlert_GetDisplayColor_ReturnsOrange()
    {
        var alert = MediumAlert.Create("T", "M");
        Assert.Equal(Color.Orange, alert.GetDisplayColor());
    }

    [Fact]
    public void LowAlert_GetDisplayColor_ReturnsLightGreen()
    {
        var alert = LowAlert.Create("T", "M");
        Assert.Equal(Color.LightGreen, alert.GetDisplayColor());
    }

    [Fact]
    public void AllAlerts_AreSubclassesOfAlert()
    {
        Assert.True(typeof(HighAlert).IsSubclassOf(typeof(Alert)));
        Assert.True(typeof(MediumAlert).IsSubclassOf(typeof(Alert)));
        Assert.True(typeof(LowAlert).IsSubclassOf(typeof(Alert)));
    }

    [Fact]
    public void Polymorphism_AlertList_CanCallGetDisplayColor_WithoutTypeChecks()
    {
        var alerts = new List<Alert>
        {
            HighAlert.Create("A", "A"),
            MediumAlert.Create("B", "B"),
            LowAlert.Create("C", "C")
        };

        var colors = alerts.Select(a => a.GetDisplayColor()).ToList();

        Assert.Equal(3, colors.Count);
        Assert.Contains(Color.Red, colors);
        Assert.Contains(Color.Orange, colors);
        Assert.Contains(Color.LightGreen, colors);
    }

    [Fact]
    public void Polymorphism_GetSeverityLabel_ReturnsCorrectLabels()
    {
        var alerts = new List<Alert>
        {
            HighAlert.Create("A", "A"),
            MediumAlert.Create("B", "B"),
            LowAlert.Create("C", "C")
        };

        var labels = alerts.Select(a => a.GetSeverityLabel()).ToList();

        Assert.Contains("HIGH", labels);
        Assert.Contains("MEDIUM", labels);
        Assert.Contains("LOW", labels);
    }

    [Fact]
    public void BaseEntity_CreatedAt_IsSetOnConstruction()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var alert = HighAlert.Create("T", "M");
        var after = DateTime.UtcNow.AddSeconds(1);

        Assert.InRange(alert.CreatedAt, before, after);
    }
}
