# Quickstart: Login Threat Detector

**Branch**: `003-threat-detection-simulator` | **Date**: 2026-04-29

## Prerequisites

- Visual Studio 2019 or 2022 (Community or higher)
- .NET Framework 4.7.2 (included with Visual Studio's ".NET desktop development" workload)
- NUnit 4 NuGet package (for the test project only — no other third-party dependencies)

## Open and Build

1. Open `ThreatDetectionSimulator/LoginThreatDetector.sln` in Visual Studio.
2. Right-click the solution → **Restore NuGet Packages** (restores NUnit for test project).
3. Build: **Build → Build Solution** (Ctrl+Shift+B).
4. Confirm zero errors in the Output window.

## Run the Tests

1. Open Test Explorer: **Test → Test Explorer**.
2. Click **Run All** (Ctrl+R, A).
3. All tests must be green before running the application.

Test classes:
- `LoginLogTests` — LoginLog model construction
- `FailedLoginStrategyTests` — 0, 1, 2, 3, 4 failed logins; mixed results
- `StrategyFactoryTests` — valid type, invalid type
- `LoginLogAnalyzerTests` — full AnalyzeLogs() flow via Template Method

## Run the Application

1. Set `LoginThreatDetector` as the startup project (right-click → **Set as Startup Project**).
2. Press **F5** (with debugger) or **Ctrl+F5** (without).

## Using the App

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Type a username in the text field | Field shows entered text |
| 2 | Click **Add Failed Login** | New row appears in grid: Username, "FAILED", timestamp |
| 3 | Click **Add Success Login** | New row appears in grid: Username, "SUCCESS", timestamp |
| 4 | Repeat until 3+ FAILED entries exist | Grid shows all entries in insertion order |
| 5 | Click **Analyze Logs** | Label shows **"Threat Detected"** in red |
| 6 | With fewer than 3 FAILED entries | Label shows **"System Safe"** in green |

## Where Each Design Pattern Lives

| Pattern | File(s) | Role |
|---------|---------|------|
| Template Method | `Template/LogAnalyzer.cs` | Abstract class defining fixed `AnalyzeLogs()` sequence |
| Template Method | `Template/LoginLogAnalyzer.cs` | Concrete implementation of the three steps |
| Strategy | `Strategies/IDetectionStrategy.cs` | Interface for interchangeable detection rules |
| Strategy | `Strategies/FailedLoginStrategy.cs` | Rule: 3+ FAILED entries = threat |
| Factory Method | `Factory/StrategyFactory.cs` | Creates the correct strategy from a string parameter |
