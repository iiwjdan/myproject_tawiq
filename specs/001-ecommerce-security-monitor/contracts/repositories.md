# Repository Interface Contracts

**Feature**: 001-ecommerce-security-monitor
**Namespace**: SecurityMonitor.Interfaces
**Amended**: 2026-04-28 — IRepository<T> generic base added; entity interfaces extend it

All repository interfaces live in `/Interfaces/`. Concrete implementations in `/Data/`
extend `BaseRepository<T>`. Services depend only on these interfaces — never on concrete
classes (FR-022).

---

## IRepository<T> (generic base — Abstraction)

```csharp
public interface IRepository<T> where T : BaseEntity
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
}
```

This generic contract defines the minimum behaviour for all four repositories.
Entity-specific interfaces extend it and add query methods unique to that entity.

| Method | Behaviour |
|--------|-----------|
| `GetById` | Returns null if no record matches the id |
| `GetAll` | Returns all records; concrete ordering defined per entity |
| `Add` | Persists the entity; Id assigned by the database |

---

## IUserRepository : IRepository\<User\>

```csharp
public interface IUserRepository : IRepository<User>
{
    User? GetByUsername(string username);
}
```

| Method | Behaviour |
|--------|-----------|
| `GetByUsername` | Case-insensitive; returns null if not found |
| (inherited) `GetAll` | Ordered by Id ascending |
| (inherited) `Add` | Throws if username already exists (UNIQUE constraint) |

**Concrete implementation**: `UserRepository : BaseRepository<User>, IUserRepository`

---

## IOrderRepository : IRepository\<Order\>

```csharp
public interface IOrderRepository : IRepository<Order>
{
    IEnumerable<Order> GetByUserSince(int userId, DateTime since);
}
```

| Method | Behaviour |
|--------|-----------|
| `GetByUserSince` | Used by `TooManyOrdersRule` to check rolling-window order volume |
| (inherited) `GetAll` | Ordered by CreatedAt descending |

**Concrete implementation**: `OrderRepository : BaseRepository<Order>, IOrderRepository`

---

## ILogRepository : IRepository\<SecurityLog\>

```csharp
public interface ILogRepository : IRepository<SecurityLog>
{
    IEnumerable<SecurityLog> GetByUser(int userId);
    IEnumerable<SecurityLog> Search(string? usernameFilter, string? actionTypeFilter);
}
```

| Method | Behaviour |
|--------|-----------|
| `GetByUser` | Returns all logs for given UserId, ordered by CreatedAt descending |
| `Search` | Partial username match AND/OR exact ActionType filter; null = no filter applied |
| (inherited) `GetAll` | Ordered by CreatedAt descending |

**Concrete implementation**: `LogRepository : BaseRepository<SecurityLog>, ILogRepository`

---

## IAlertRepository : IRepository\<Alert\>

```csharp
public interface IAlertRepository : IRepository<Alert>
{
    // No additional methods beyond the generic base
}
```

| Method | Behaviour |
|--------|-----------|
| (inherited) `GetAll` | Ordered by CreatedAt descending; returns concrete Alert subclasses |
| (inherited) `Add` | Persists alert; Severity column stores 'Low'/'Medium'/'High' discriminator |

**Note on polymorphic loading**: `AlertRepository.GetAll()` reads the `Severity`
discriminator column and returns the appropriate subclass (`LowAlert`, `MediumAlert`,
`HighAlert`). The UI then calls `alert.GetDisplayColor()` without any conditional logic.

**Concrete implementation**: `AlertRepository : BaseRepository<Alert>, IAlertRepository`

---

## BaseRepository<T> (abstract — Inheritance)

Located in `/Data/BaseRepository.cs`. Concrete repositories inherit from this.

```csharp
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
```

`CreateConnection()` is the only shared implementation — it provides the Dapper
connection helper so concrete repositories never duplicate connection setup. Each
concrete repository overrides `GetById`, `GetAll`, and `Add` with entity-specific SQL.
