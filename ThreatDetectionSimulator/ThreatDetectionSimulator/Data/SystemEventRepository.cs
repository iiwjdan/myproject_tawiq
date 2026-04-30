using Dapper;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Data;

public class SystemEventRepository : BaseRepository<SystemEvent>, ISystemEventRepository
{
    public SystemEventRepository(string connectionString) : base(connectionString) { }

    public override SystemEvent? GetById(int id)
    {
        using var conn = CreateConnection();
        return conn.QuerySingleOrDefault<SystemEvent>(
            "SELECT * FROM SystemEvents WHERE Id = @Id", new { Id = id });
    }

    public override IEnumerable<SystemEvent> GetAll()
    {
        using var conn = CreateConnection();
        return conn.Query<SystemEvent>(
            "SELECT * FROM SystemEvents ORDER BY CreatedAt DESC").ToList();
    }

    public override void Add(SystemEvent entity)
    {
        using var conn = CreateConnection();
        var id = conn.ExecuteScalar<int>(@"
            INSERT INTO SystemEvents (EventType, SourceId, Detail, CreatedAt)
            VALUES (@EventType, @SourceId, @Detail, @CreatedAt);
            SELECT last_insert_rowid();",
            new
            {
                EventType = entity.EventType.ToString(),
                entity.SourceId,
                entity.Detail,
                CreatedAt = entity.CreatedAt.ToString("o")
            });
        EntityHelper.SetId(entity, id);
    }

    public IEnumerable<SystemEvent> Search(string? typeFilter, string? sourceFilter)
    {
        using var conn = CreateConnection();
        var sql = "SELECT * FROM SystemEvents WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(typeFilter))
        {
            sql += " AND EventType = @EventType";
            parameters.Add("EventType", typeFilter);
        }
        if (!string.IsNullOrWhiteSpace(sourceFilter))
        {
            sql += " AND SourceId LIKE @SourceId";
            parameters.Add("SourceId", $"%{sourceFilter}%");
        }

        sql += " ORDER BY CreatedAt DESC";
        return conn.Query<SystemEvent>(sql, parameters).ToList();
    }

    public IEnumerable<SystemEvent> GetSince(DateTime since)
    {
        using var conn = CreateConnection();
        return conn.Query<SystemEvent>(
            "SELECT * FROM SystemEvents WHERE CreatedAt >= @Since ORDER BY CreatedAt ASC",
            new { Since = since.ToString("o") }).ToList();
    }
}
