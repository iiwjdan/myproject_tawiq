# Data Model: Login Threat Detector

**Branch**: `003-threat-detection-simulator` | **Date**: 2026-04-29

## Class Hierarchy

```
LoginLog                        (Models/)
IDetectionStrategy              (Strategies/) — interface
  └── FailedLoginStrategy       (Strategies/) — concrete
StrategyFactory                 (Factory/)    — static class
LogAnalyzer (abstract)          (Template/)   — Template Method base
  └── LoginLogAnalyzer          (Template/)   — concrete subclass
MainForm                        (Forms/)      — WinForms form
```

No database. All state is in-memory for the session lifetime.

---

## LoginLog

Represents a single login attempt recorded by the user.

| Field     | Type     | Constraints              | Notes                              |
|-----------|----------|--------------------------|------------------------------------|
| Username  | string   | Any text, may be empty   | Set from the text field at entry   |
| Status    | string   | "FAILED" or "SUCCESS"    | Determined by which button clicked |
| Timestamp | DateTime | Set at creation; readonly | `DateTime.Now` at construction     |

**Constructor**: `LoginLog(string username, string status, DateTime timestamp)`

No validation required on Username. No persistence.

---

## IDetectionStrategy (interface)

Behavioral contract for an interchangeable threat evaluation rule.

| Member | Signature | Contract |
|--------|-----------|----------|
| Detect | `bool Detect(IList<LoginLog> logs)` | Returns `true` if threat condition is met; must NOT modify `logs` |

---

## FailedLoginStrategy : IDetectionStrategy

| Method | Logic |
|--------|-------|
| `Detect(logs)` | Count entries where `Status == "FAILED"`; return `count >= 3` |

---

## StrategyFactory (static)

| Method | Signature | Behavior |
|--------|-----------|----------|
| Create | `static IDetectionStrategy Create(string type)` | Case-insensitive; `"failed"` → `new FailedLoginStrategy()`; anything else → throws `ArgumentException` |

---

## LogAnalyzer (abstract — Template Method)

Defines the analysis algorithm. Subclasses implement the three steps.

| Member | Kind | Description |
|--------|------|-------------|
| `AnalyzeLogs()` | public, non-virtual | Calls steps 1→2→3 in order; returns final result string |
| `LoadLogs()` | protected abstract | Returns the log collection to analyze |
| `ApplyStrategy(List<LoginLog> logs)` | protected abstract | Returns `true` if threat detected |
| `GenerateReport(bool isThreat)` | protected abstract | Returns the result string |

`AnalyzeLogs()` execution order (must not be overridable):
1. `logs = LoadLogs()`
2. `isThreat = ApplyStrategy(logs)`
3. `result = GenerateReport(isThreat)`
4. return `result`

---

## LoginLogAnalyzer : LogAnalyzer

| Member | Notes |
|--------|-------|
| Constructor `(IList<LoginLog> logs, IDetectionStrategy strategy)` | Stores both; strategy injected externally |
| `LoadLogs()` | Returns `new List<LoginLog>(_logs)` |
| `ApplyStrategy(logs)` | Delegates to `_strategy.Detect(logs)` |
| `GenerateReport(isThreat)` | Returns `"Threat Detected"` if `true`, `"System Safe"` if `false` |

---

## In-Memory Session State (owned by MainForm)

```
List<LoginLog> _logs   — grows each time user clicks Add Failed / Add Success

On "Add Failed Login":
  _logs.Add(new LoginLog(usernameTextBox.Text, "FAILED", DateTime.Now))
  RefreshGrid()

On "Add Success Login":
  _logs.Add(new LoginLog(usernameTextBox.Text, "SUCCESS", DateTime.Now))
  RefreshGrid()

On "Analyze Logs":
  var strategy = StrategyFactory.Create("failed")
  var analyzer = new LoginLogAnalyzer(_logs, strategy)
  var result   = analyzer.AnalyzeLogs()
  resultLabel.Text      = result
  resultLabel.ForeColor = result == "Threat Detected" ? Color.Red : Color.Green
```

---

## Object Relationships

```
MainForm
  ├── List<LoginLog>             (owns, session lifetime)
  └── [on click] LoginLogAnalyzer
        ├── IDetectionStrategy ←── StrategyFactory.Create("failed")
        │     └── FailedLoginStrategy.Detect(logs)
        └── LogAnalyzer.AnalyzeLogs()
              1. LoadLogs()       → List<LoginLog>
              2. ApplyStrategy()  → bool
              3. GenerateReport() → string
```
