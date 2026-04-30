namespace ThreatDetectionSimulator.Models.Alerts;

public class LowAlert : Alert
{
    public LowAlert() { }

    public static LowAlert Create(string title, string message)
        => Alert.Create<LowAlert>(title, message);

    public override Color GetDisplayColor() => Color.LightGreen;
    public override string GetSeverityLabel() => "LOW";
}
