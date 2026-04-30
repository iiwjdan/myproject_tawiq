# UI Behavior Contract

**Feature**: 003-threat-detection-simulator (Login Threat Detector)
**Date**: 2026-04-29

---

## MainForm Controls

| Control | Type | Role |
|---------|------|------|
| `usernameTextBox` | TextBox | Username input |
| `addFailedButton` | Button | Records a FAILED entry |
| `addSuccessButton` | Button | Records a SUCCESS entry |
| `analyzeButton` | Button | Triggers AnalyzeLogs() |
| `logsGrid` | DataGridView | Displays all log entries |
| `resultLabel` | Label | Shows analysis result |

`logsGrid` columns: Username, Status, Timestamp.

---

## Button Behavior Contracts

### Add Failed Login

```
Precondition:  (none — empty username is accepted)
Action:        Append LoginLog(username, "FAILED", DateTime.Now) to _logs
Post-action:   Refresh logsGrid to show the new row
Side effects:  No change to resultLabel
```

### Add Success Login

```
Precondition:  (none)
Action:        Append LoginLog(username, "SUCCESS", DateTime.Now) to _logs
Post-action:   Refresh logsGrid to show the new row
Side effects:  No change to resultLabel
```

### Analyze Logs

```
Precondition:  (none — empty log list produces "System Safe")
Action:
  1. strategy = StrategyFactory.Create("failed")
  2. analyzer  = new LoginLogAnalyzer(_logs, strategy)
  3. result    = analyzer.AnalyzeLogs()
Post-action:
  resultLabel.Text = result
  resultLabel.ForeColor = Red   if result == "Threat Detected"
  resultLabel.ForeColor = Green if result == "System Safe"
Side effects:  logsGrid is NOT refreshed (unchanged)
```

---

## Result Label States

| State | Text | Color |
|-------|------|-------|
| Threat detected | "Threat Detected" | Red (`Color.Red`) |
| No threat | "System Safe" | Green (`Color.Green`) |
| Initial (no analysis yet) | "" or default | Default foreground |
