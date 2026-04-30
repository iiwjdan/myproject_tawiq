namespace ThreatDetectionSimulator.Models.Alerts;

public class HighAlert : Alert
{
    public HighAlert() { }

    public static HighAlert Create(string title, string message)
        => Alert.Create<HighAlert>(title, message);

    public override Color GetDisplayColor() => Color.Red;
    public override string GetSeverityLabel() => "HIGH";
}
