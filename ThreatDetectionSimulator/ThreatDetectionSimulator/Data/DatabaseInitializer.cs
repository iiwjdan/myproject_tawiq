using Dapper;
using Microsoft.Data.Sqlite;

namespace ThreatDetectionSimulator.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
        => _connectionString = connectionString;

    public void Initialize()
    {
        DapperConfig.Configure();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        conn.Execute(@"
            CREATE TABLE IF NOT EXISTS SystemEvents (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                EventType TEXT NOT NULL CHECK(EventType IN ('LOGIN_SUCCESS','LOGIN_FAILED','ACTION_EXECUTED')),
                SourceId  TEXT NOT NULL,
                Detail    TEXT,
                CreatedAt TEXT NOT NULL
            );");

        conn.Execute(@"
            CREATE TABLE IF NOT EXISTS Alerts (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Title     TEXT NOT NULL,
                Message   TEXT NOT NULL,
                Severity  TEXT NOT NULL CHECK(Severity IN ('Low','Medium','High')),
                CreatedAt TEXT NOT NULL
            );");
    }
}
