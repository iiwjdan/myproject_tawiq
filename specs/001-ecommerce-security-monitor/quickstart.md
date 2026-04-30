# Quickstart: E-Commerce Security Monitoring System

## Prerequisites

- Windows 10 or 11 (x64)
- Visual Studio 2022 (Community or higher) with ".NET desktop development" workload
- .NET 8 SDK (included with VS 2022 17.8+)
- Git (optional, for cloning)

## Build & Run

1. Open `SecurityMonitor/SecurityMonitor.sln` in Visual Studio 2022.
2. Right-click the solution → **Restore NuGet Packages**.
3. Set `SecurityMonitor` as the startup project (right-click → Set as Startup Project).
4. Press **F5** (Debug) or **Ctrl+F5** (Run without debugging).

The application creates `security_monitor.db` in the output directory on first run
and seeds two accounts automatically.

## Default Accounts

| Username | Password | Role |
|----------|----------|------|
| admin | Admin123! | Admin |
| user1 | User123! | User |

## First Steps

1. **Log in** — Enter `admin` / `Admin123!` and click Login.
2. **Create an order** — Click **Create Order**, enter an amount (e.g., 500), confirm.
3. **View logs** — Switch to the Logs tab; the CREATE_ORDER entry appears immediately.
4. **View dashboard** — The Dashboard tab shows updated counts.

## Simulate a Security Scenario

- **Simulate Login Failure**: Adds a single LOGIN_FAILED entry and runs threat detection.
- **Simulate Attack**: Generates 6 failed logins + 12 rapid orders, triggers all three
  detection rules, and shows alerts in real time on the Alerts tab.
- **Export Logs**: On the Logs tab, click **Export to CSV** and choose a save location.

## Run Unit Tests

```
# In Visual Studio: Test → Run All Tests
# Or from Developer Command Prompt:
dotnet test SecurityMonitor/SecurityMonitor.Tests/SecurityMonitor.Tests.csproj
```

## NuGet Package Reference

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.Data.Sqlite | 8.x | SQLite database driver |
| Dapper | 2.x | Micro-ORM for query mapping |
| Microsoft.Extensions.DependencyInjection | 8.x | DI container |
| BCrypt.Net-Next | 4.x | Password hashing |
| xUnit | 2.x | Unit test framework |
| Moq | 4.x | Mocking for unit tests |

## Troubleshooting

| Symptom | Fix |
|---------|-----|
| DB file not created | Check write permissions in the output folder |
| Login fails on first run | Ensure seed ran — delete `security_monitor.db` and restart |
| NuGet restore errors | Update Visual Studio to 17.8+ or install .NET 8 SDK separately |
