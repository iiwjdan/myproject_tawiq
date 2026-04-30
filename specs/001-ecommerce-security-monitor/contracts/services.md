# Service Interface Contracts

**Feature**: 001-ecommerce-security-monitor
**Namespace**: SecurityMonitor.Interfaces
**Amended**: 2026-04-28 — Alert hierarchy noted; OOP roles called out per interface

All service interfaces live in `/Interfaces/`. Concrete implementations in `/Services/`.
UI controls depend only on service interfaces — never on concrete service classes (FR-022).

---

## IThreatRule (Polymorphism + Abstraction)

```csharp
public interface IThreatRule
{
    string RuleName { get; }
    Alert? Check(List<SecurityLog> logs);
}
```

| Contract | Detail |
|----------|--------|
| `RuleName` | Human-readable rule name for logging/debugging |
| `Check` input | Full list of SecurityLog entries (all time) |
| `Check` output | A concrete Alert subclass if rule fires; null otherwise |
| Side effects | None — rules are pure functions; persistence is the service's responsibility |

**OOP role**: `ThreatDetectionService` processes all rules through this interface —
polymorphism allows any number of rule implementations without changing the engine.

**Implementations** (each returns the appropriate Alert subclass):
- `FailedLoginRule : IThreatRule` → returns `new HighAlert(...)`
- `TooManyOrdersRule : IThreatRule` → returns `new MediumAlert(...)`
- `HighOrderAmountRule : IThreatRule` → returns `new HighAlert(...)`

**DI registration**: All three registered as `IEnumerable<IThreatRule>`.

---

## IAuthService (Abstraction)

```csharp
public interface IAuthService
{
    (bool Success, User? User) Login(string username, string password);
}
```

| Contract | Detail |
|----------|--------|
| `Success = true` | Username found AND `user.VerifyPassword(raw)` returns true |
| `Success = false` | Username not found OR password mismatch |
| Side effects | Calls `ILogService.Log(...)` for LOGIN_SUCCESS or LOGIN_FAILED; calls `IThreatDetectionService.Analyze(...)` after logging |

**Concrete**: `AuthService : IAuthService`
**Constructor deps**: `IUserRepository`, `ILogService`, `IThreatDetectionService`

---

## IOrderService (Abstraction)

```csharp
public interface IOrderService
{
    Order CreateOrder(int userId, decimal amount);
}
```

| Contract | Detail |
|----------|--------|
| `CreateOrder` | Constructs `Order.Create(userId, amount)`; persists via `IOrderRepository.Add`; logs CREATE_ORDER; runs threat analysis |
| Throws | `ArgumentException` if amount <= 0 |

**Concrete**: `OrderService : IOrderService`
**Constructor deps**: `IOrderRepository`, `ILogService`, `IThreatDetectionService`

---

## ILogService (Abstraction)

```csharp
public interface ILogService
{
    SecurityLog Log(int? userId, ActionType actionType, string? details = null);
    IEnumerable<SecurityLog> GetAll();
    IEnumerable<SecurityLog> Search(string? usernameFilter, string? actionTypeFilter);
    void ExportToCsv(string filePath);
}
```

| Method | Detail |
|--------|--------|
| `Log` | Constructs `SecurityLog.Create(...)`; persists; returns saved entry |
| `GetAll` | Returns all logs ordered by CreatedAt descending |
| `Search` | Delegates to `ILogRepository.Search` |
| `ExportToCsv` | Writes all log entries to CSV at filePath; headers: Id, Username, ActionType, Details, CreatedAt |

**Concrete**: `LogService : ILogService`
**Constructor deps**: `ILogRepository`, `IUserRepository`

---

## IThreatDetectionService (Abstraction + Polymorphism)

```csharp
public interface IThreatDetectionService
{
    IEnumerable<Alert> Analyze(List<SecurityLog> logs);
}
```

| Contract | Detail |
|----------|--------|
| `Analyze` | Iterates `IEnumerable<IThreatRule>` — calls `rule.Check(logs)` on each; collects non-null results |
| Returns | All newly generated Alert subclass instances (may be empty) |
| Side effects | Each new Alert is persisted via `IAlertRepository.Add(alert)` before being returned |

**OOP role**: `ThreatDetectionService` never knows whether it is running `FailedLoginRule`,
`TooManyOrdersRule`, or any future rule — all are treated identically through `IThreatRule`.
Each returned `Alert` is a polymorphic subclass; the UI calls `alert.GetDisplayColor()`
without any type checks.

**Concrete**: `ThreatDetectionService : IThreatDetectionService`
**Constructor deps**: `IEnumerable<IThreatRule>`, `IAlertRepository`
