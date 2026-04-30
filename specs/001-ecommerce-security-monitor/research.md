# Research: E-Commerce Security Monitoring System

**Feature**: 001-ecommerce-security-monitor
**Date**: 2026-04-28
**Amended**: 2026-04-28 — OOP pattern decisions added (Decisions 7-10)

## Decision 1: .NET Version

**Decision**: .NET 8 (LTS)
**Rationale**: .NET 8 is the current Long-Term Support release. WinForms is fully
supported on .NET 6+. Modern C# 12 features (primary constructors, collection
expressions) reduce boilerplate in service and repository classes. Visual Studio 2022
supports .NET 8 WinForms projects natively with the designer.
**Alternatives considered**:
- .NET Framework 4.8 — broader Windows OS compatibility, no runtime install required,
  but no LTS path and lacks modern language features. Rejected because demo targets
  Windows 10/11 where .NET 8 runtime is available or can be self-contained published.

## Decision 2: SQLite Access Library

**Decision**: Microsoft.Data.Sqlite 8.x + Dapper 2.x
**Rationale**: Microsoft.Data.Sqlite is the official lightweight SQLite driver for
.NET, maintained by Microsoft. Dapper adds micro-ORM capabilities (object mapping from
query results) without the abstraction overhead of EF Core. Dapper's raw SQL approach
keeps repository implementations transparent and testable.
**Alternatives considered**:
- System.Data.SQLite — older, heavier, less actively maintained for .NET 8. Rejected.
- EF Core with SQLite provider — higher abstraction, migrations support, but adds
  complexity not justified for a 4-entity simulation schema. Rejected per Principle IV
  (Simplicity/YAGNI).

## Decision 3: Dependency Injection

**Decision**: Microsoft.Extensions.DependencyInjection 8.x, wired in Program.cs
**Rationale**: The package is a first-party NuGet library that integrates naturally
with .NET 8. Injecting repository and service interfaces into WinForms forms via
constructor injection keeps forms free of newed-up dependencies, satisfying SOLID
Dependency Inversion. Forms are resolved from the DI container at startup.
**Alternatives considered**:
- Manual constructor wiring without a container — simpler for small apps, but
  removes testability because interfaces cannot easily be swapped with mocks. Rejected.
- Autofac / Ninject — third-party, adds a dependency for no benefit over the
  first-party package. Rejected.

## Decision 4: Architecture Pattern

**Decision**: Repository pattern + Service layer + Strategy pattern for rules +
Generic BaseRepository<T> + Alert class hierarchy
**Rationale**:
- Repositories abstract data access behind interfaces.
- Services hold business logic and depend only on interfaces (Dependency Inversion).
- Strategy Pattern for threat rules satisfies Open/Closed Principle.
- Generic `BaseRepository<T>` eliminates duplication across 4 concrete repositories.
- Alert class hierarchy makes polymorphic rendering possible without conditionals.
**Alternatives considered**:
- CQRS — over-engineered for this scope. Rejected.
- Domain events — unnecessary for synchronous single-user simulation. Rejected.

## Decision 5: Testing Approach

**Decision**: xUnit + Moq for Services, Rules, and OOP contract compliance tests;
manual acceptance via simulation buttons for WinForms forms
**Rationale**: Services and Rules are pure C# with no UI dependencies — unit-testable
with mocks. OOP compliance is verifiable via unit tests (e.g., AlertHierarchyTests
verifies GetDisplayColor() returns correct Color per subclass). WinForms forms exempt.
**Alternatives considered**:
- No automated tests — violates Constitution Principle II. Rejected.
- MSTest/NUnit — functionally equivalent; xUnit chosen as .NET 8 default.

## Decision 6: Password Storage

**Decision**: BCrypt hashing via BCrypt.Net-Next NuGet package
**Rationale**: Storing plaintext passwords is a security anti-pattern even in simulation
tools. BCrypt produces salted hashes and is the industry standard for password storage.
**Alternatives considered**:
- SHA-256 — no salt, vulnerable to rainbow tables. Rejected.
- PBKDF2 (built into .NET) — acceptable alternative; BCrypt chosen for cleaner API.

## Decision 7: Encapsulation Strategy (FR-017)

**Decision**: All entity fields declared with `private set` (or truly private backing
fields); static factory methods used for construction; no public parameterless
constructors on domain entities.
**Rationale**: Prevents external mutation of entity state after construction. Static
factory methods (`User.Create(...)`, `Order.Create(...)`) allow controlled, validated
construction while keeping setters inaccessible from outside the class. This makes
encapsulation verifiable by inspection and unit test.
**Pattern**:
```csharp
public class User : BaseEntity
{
    private string _passwordHash;
    public string Username { get; private set; }
    public Role Role { get; private set; }

    private User() { }  // for Dapper mapping only

    public static User Create(string username, string passwordHash, Role role)
    {
        return new User { Username = username, _passwordHash = passwordHash, Role = role };
    }

    public bool VerifyPassword(string raw) => BCrypt.Verify(raw, _passwordHash);
}
```
**Alternatives considered**:
- Public setters — violates FR-017. Rejected.
- `init` setters (C# 9 record-style) — acceptable but less explicit for demo purposes;
  static factory + private set chosen for maximum clarity.

## Decision 8: Inheritance Design (FR-018, FR-019)

**Decision**: `BaseEntity` abstract class provides `Id` and `CreatedAt` with
`private set`. `BaseRepository<T>` abstract generic class provides shared Dapper
connection helpers, `GetById`, and the template for `GetAll` and `Add`.

**BaseEntity**:
```csharp
public abstract class BaseEntity
{
    public int Id { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected BaseEntity() { CreatedAt = DateTime.UtcNow; }
}
```

**BaseRepository<T>**:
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

Each concrete repository (`UserRepository : BaseRepository<User>`) overrides only the
entity-specific SQL.
**Alternatives considered**:
- Copy-paste shared logic into each repository — violates DRY and FR-019. Rejected.
- Interface-only inheritance without base class — can't share implementation. Rejected.

## Decision 9: Polymorphism via Alert Hierarchy (FR-021)

**Decision**: `Alert` is an abstract class inheriting `BaseEntity`. Three concrete
subclasses override `GetDisplayColor()` and `GetSeverityLabel()`. The UI calls these
methods directly on the alert object — no switch/if-else in the UI layer.

```csharp
public abstract class Alert : BaseEntity
{
    public string Title { get; private set; }
    public string Message { get; private set; }
    public abstract Color GetDisplayColor();
    public abstract string GetSeverityLabel();
}

public class LowAlert : Alert
{
    public override Color GetDisplayColor() => Color.LightGreen;
    public override string GetSeverityLabel() => "LOW";
}

public class MediumAlert : Alert
{
    public override Color GetDisplayColor() => Color.Orange;
    public override string GetSeverityLabel() => "MEDIUM";
}

public class HighAlert : Alert
{
    public override Color GetDisplayColor() => Color.Red;
    public override string GetSeverityLabel() => "HIGH";
}
```

Rules return the appropriate subclass: `FailedLoginRule` returns `new HighAlert(...)`,
`TooManyOrdersRule` returns `new MediumAlert(...)`.
**Alternatives considered**:
- Single Alert class + `Severity` enum + switch in UI — violates FR-021. Rejected.
- Visitor pattern — over-engineered for 3 severity levels. Rejected.

## Decision 10: Abstraction via IRepository<T> (FR-022)

**Decision**: A generic `IRepository<T>` interface defines the base contract. Each
entity-specific interface extends it with entity-specific queries. Services are
constructor-injected with the specific interface, never with concrete types.

```csharp
public interface IRepository<T> where T : BaseEntity
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
}

public interface IUserRepository : IRepository<User>
{
    User? GetByUsername(string username);
}
```

**Alternatives considered**:
- Non-generic per-entity interfaces without a common base — produces duplicate
  declarations for `GetById`, `GetAll`, `Add`. Rejected per FR-022.

## All NEEDS CLARIFICATION Markers Resolved

| Assumption | Concrete Value |
|------------|----------------|
| High-order-amount threshold | 10,000 (decimal, unitless) |
| Failed-login burst threshold | 5 consecutive LOGIN_FAILED for same user |
| Order-volume window | Rolling 1-minute window |
| Order-volume threshold | More than 10 orders within window |
| Seed accounts | admin / Admin123! (Admin), user1 / User123! (User) |
| DB file location | Application directory, `security_monitor.db` |
| Alert subclass per severity | LowAlert, MediumAlert, HighAlert |
| BaseEntity shared fields | Id (int), CreatedAt (DateTime UTC) |
