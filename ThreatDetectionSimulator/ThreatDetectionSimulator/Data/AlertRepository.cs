using Dapper;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.Data;

public class AlertRepository : BaseRepository<Alert>, IAlertRepository
{
    public AlertRepository(string connectionString) : base(connectionString) { }

    public override Alert? GetById(int id)
    {
        using var conn = CreateConnection();
        var row = conn.QuerySingleOrDefault(
            "SELECT * FROM Alerts WHERE Id = @Id", new { Id = id });
        return row is null ? null : MapRow(row);
    }

    public override IEnumerable<Alert> GetAll()
    {
        using var conn = CreateConnection();
        var rows = conn.Query("SELECT * FROM Alerts ORDER BY CreatedAt DESC");
        return rows.Select(MapRow).ToList();
    }

    public override void Add(Alert entity)
    {
        using var conn = CreateConnection();
        var id = conn.ExecuteScalar<int>(@"
            INSERT INTO Alerts (Title, Message, Severity, CreatedAt)
            VALUES (@Title, @Message, @Severity, @CreatedAt);
            SELECT last_insert_rowid();",
            new
            {
                entity.Title,
                entity.Message,
                Severity = entity.GetSeverityLabel()[0] + entity.GetSeverityLabel()[1..].ToLower(),
                CreatedAt = entity.CreatedAt.ToString("o")
            });
        EntityHelper.SetId(entity, id);
    }

    private static Alert MapRow(dynamic row)
    {
        string severity = row.Severity;
        Alert alert = severity switch
        {
            "Low" => new LowAlert(),
            "Medium" => new MediumAlert(),
            "High" => new HighAlert(),
            _ => throw new InvalidOperationException($"Unknown severity: {severity}")
        };

        SetProperty(alert, "Title", (string)row.Title);
        SetProperty(alert, "Message", (string)row.Message);
        EntityHelper.SetId(alert, (int)row.Id);
        SetCreatedAt(alert, DateTime.Parse((string)row.CreatedAt,
            null, System.Globalization.DateTimeStyles.RoundtripKind));

        return alert;
    }

    private static void SetProperty(Alert alert, string name, string value)
    {
        var prop = typeof(Alert).GetProperty(name)!;
        prop.SetValue(alert, value);
    }

    private static void SetCreatedAt(Alert alert, DateTime value)
    {
        var prop = typeof(Models.BaseEntity).GetProperty("CreatedAt")!;
        prop.SetValue(alert, value);
    }
}
