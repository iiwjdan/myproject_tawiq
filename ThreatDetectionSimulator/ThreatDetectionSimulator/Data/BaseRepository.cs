using System.Data;
using Microsoft.Data.Sqlite;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Data;

public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly string _connectionString;

    protected BaseRepository(string connectionString)
        => _connectionString = connectionString;

    protected IDbConnection CreateConnection()
        => new SqliteConnection(_connectionString);

    public abstract T? GetById(int id);
    public abstract IEnumerable<T> GetAll();
    public abstract void Add(T entity);
}
