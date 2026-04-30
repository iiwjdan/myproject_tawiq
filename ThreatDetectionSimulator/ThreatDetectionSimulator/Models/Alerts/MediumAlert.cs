namespace ThreatDetectionSimulator.Models.Alerts;

public class MediumAlert : Alert
{
    public MediumAlert() { }

    public static MediumAlert Create(string title, string message)
        => Alert.Create<MediumAlert>(title, message);

    public override Color GetDisplayColor() => Color.Orange;
    public override string GetSeverityLabel() => "MEDIUM";
}
