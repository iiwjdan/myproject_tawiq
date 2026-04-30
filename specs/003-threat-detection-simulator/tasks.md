---
description: "Task list for Login Threat Detector implementation"
---

# Tasks: Login Threat Detector

**Input**: Design documents from `specs/003-threat-detection-simulator/`
**Prerequisites**: plan.md ✅, spec.md ✅, data-model.md ✅, contracts/ ✅, research.md ✅

**Tests**: Included — Constitution Principle II (TDD) is active. Test tasks MUST be written
and confirmed FAILING before the corresponding implementation tasks.

**Organization**: Tasks are grouped by user story to enable independent implementation and
testing of each story.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no shared dependencies)
- **[Story]**: Which user story this task belongs to (US1–US3)
- Exact file paths are included in all descriptions

---

## Phase 1: Setup (Project Initialization)

**Purpose**: Create the Visual Studio solution, projects, and folder structure.

- [x] T001 Create Visual Studio solution `ThreatDetectionSimulator/LoginThreatDetector.slnx` with a WinForms project `LoginThreatDetector` targeting net10.0-windows
- [x] T002 [P] Add a NUnit 4 test project `LoginThreatDetector.Tests` (net10.0-windows) to the solution; add NUnit 4 and NUnit3TestAdapter NuGet packages; add project reference to LoginThreatDetector
- [x] T003 [P] Create folder structure inside `LoginThreatDetector/`: `Models/`, `Strategies/`, `Factory/`, `Template/`, `Forms/`

**Checkpoint**: Solution opens and builds (0 errors). Test Explorer shows the test project. ✅

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Create the `LoginLog` data model which every user story depends on.

- [x] T004 Write `LoginThreatDetector.Tests/LoginLogTests.cs` — one test: constructor sets `Username`, `Status`, `Timestamp` to the values passed in. Confirm it FAILS (class does not exist yet).
- [x] T005 Create `LoginThreatDetector/Models/LoginLog.cs` — public class with `string Username`, `string Status`, `DateTime Timestamp` properties (get only) and constructor `LoginLog(string username, string status, DateTime timestamp)`; add comment: `// Model: represents one login attempt (used by Strategy and Template Method patterns)`. Verify T004 test passes.

**Checkpoint**: T004 test green. LoginLog class builds cleanly. ✅

---

## Phase 3: User Story 1 - Add Login Entries and Detect Threats (Priority: P1) 🎯 MVP

**Goal**: User types a username, adds FAILED or SUCCESS entries, clicks "Analyze Logs", and sees
"Threat Detected" in red (3+ failures) or "System Safe" in green (fewer than 3 failures).

**Independent Test**: Open app, add 3 failed logins for any username, click Analyze Logs →
label shows "Threat Detected" in red. Restart, add 2 failed logins, click Analyze Logs →
label shows "System Safe" in green.

### Tests for User Story 1 (write FIRST — confirm FAIL before implementing)

- [x] T006 [P] [US1] Write `LoginThreatDetector.Tests/FailedLoginStrategyTests.cs` — 7 test cases: (a) 0 FAILED → false, (b) 2 FAILED → false, (c) 3 FAILED → true, (d) 5 FAILED → true, (e) 3 SUCCESS + 0 FAILED → false, (f) 2 FAILED + 5 SUCCESS → false, (g) 3 FAILED + 5 SUCCESS → true. Confirm all FAIL.
- [x] T007 [P] [US1] Write `LoginThreatDetector.Tests/StrategyFactoryTests.cs` — 3 test cases: (a) `Create("failed")` returns a `FailedLoginStrategy`, (b) `Create("FAILED")` also returns a `FailedLoginStrategy` (case-insensitive), (c) `Create("unknown")` throws `ArgumentException`. Confirm all FAIL.
- [x] T008 [P] [US1] Write `LoginThreatDetector.Tests/LoginLogAnalyzerTests.cs` — 3 test cases: (a) 3 FAILED logs → `AnalyzeLogs()` returns `"Threat Detected"`, (b) 2 FAILED logs → `"System Safe"`, (c) empty log list → `"System Safe"`. Confirm all FAIL.

### Implementation for User Story 1

- [x] T009 [P] [US1] Create `LoginThreatDetector/Strategies/IDetectionStrategy.cs` — public interface with single method `bool Detect(IList<LoginLog> logs)`; add comment: `// Strategy Pattern: interchangeable detection rule interface`
- [x] T010 [P] [US1] Create `LoginThreatDetector/Template/LogAnalyzer.cs` — public abstract class; `public string AnalyzeLogs()` is non-virtual and calls `LoadLogs()` → `ApplyStrategy(logs)` → `GenerateReport(isThreat)` in order, returning the report string; declare `protected abstract List<LoginLog> LoadLogs()`, `protected abstract bool ApplyStrategy(List<LoginLog> logs)`, `protected abstract string GenerateReport(bool isThreat)`; add comment: `// Template Method Pattern: defines the fixed analysis algorithm sequence`
- [x] T011 [US1] Implement `LoginThreatDetector/Strategies/FailedLoginStrategy.cs` — implements `IDetectionStrategy`; `Detect` counts entries where `Status == "FAILED"` and returns `count >= 3`; add comment: `// Strategy Pattern: concrete strategy — returns true when 3 or more FAILED logins exist`. Verify T006 tests pass.
- [x] T012 [US1] Implement `LoginThreatDetector/Factory/StrategyFactory.cs` — public static class; `public static IDetectionStrategy Create(string type)`: case-insensitive match on `"failed"` returns `new FailedLoginStrategy()`; all other values throw `ArgumentException`; add comment: `// Factory Method Pattern: creates the correct IDetectionStrategy from a string selector`. Verify T007 tests pass.
- [x] T013 [US1] Implement `LoginThreatDetector/Template/LoginLogAnalyzer.cs` — extends `LogAnalyzer`; constructor `LoginLogAnalyzer(IList<LoginLog> logs, IDetectionStrategy strategy)` stores both; `LoadLogs()` returns `new List<LoginLog>(_logs)`; `ApplyStrategy(logs)` calls `_strategy.Detect(logs)`; `GenerateReport(isThreat)` returns `"Threat Detected"` if `true`, `"System Safe"` if `false`; add comment: `// Template Method Pattern: concrete implementation of the three analysis steps`. Verify T008 tests pass.
- [x] T014 [US1] Update `LoginThreatDetector/Program.cs` — ensure `Application.Run(new MainForm())` is the entry point (standard WinForms bootstrap)
- [x] T015 [US1] Implement `LoginThreatDetector/Forms/MainForm.cs` — add `List<LoginLog> _logs`; add `TextBox usernameTextBox`; add `Button addFailedButton` (text: "Add Failed Login") whose click appends `new LoginLog(usernameTextBox.Text, "FAILED", DateTime.Now)` to `_logs`; add `Button addSuccessButton` (text: "Add Success Login") whose click appends `new LoginLog(usernameTextBox.Text, "SUCCESS", DateTime.Now)` to `_logs`; add `Button analyzeButton` (text: "Analyze Logs") whose click calls `StrategyFactory.Create("failed")`, constructs `LoginLogAnalyzer`, calls `AnalyzeLogs()`, and sets `resultLabel.Text` and `resultLabel.ForeColor` (`Color.Red` for "Threat Detected", `Color.Green` for "System Safe"); add `Label resultLabel`

**Checkpoint**: US1 complete. Run app, add 3 failed logins, click Analyze Logs → red "Threat Detected". All 14 unit tests green. ✅

---

## Phase 4: User Story 2 - View Login Log History in Grid (Priority: P2)

**Goal**: After adding login entries, the user sees all entries in a DataGridView with
Username, Status, and Timestamp columns in insertion order.

**Independent Test**: Add 3 entries (mix of FAILED and SUCCESS). Confirm all 3 appear in the
grid with the correct Username, Status (exact value), and a Timestamp for each row.

### Implementation for User Story 2

- [x] T016 [US2] Add `DataGridView logsGrid` to `LoginThreatDetector/Forms/MainForm.cs` — configure three columns: "Username", "Status", "Timestamp"; set `AutoSizeColumnsMode = Fill`; `ReadOnly = true`
- [x] T017 [US2] Implement `RefreshGrid()` in `LoginThreatDetector/Forms/MainForm.cs` — clears and repopulates logsGrid from `_logs`; called after each Add button click

**Checkpoint**: US2 complete. Add entries → grid shows them in order with correct columns. ✅

---

## Phase 5: User Story 3 - Design Pattern Structure Verification (Priority: P3)

**Goal**: Each class file carries a comment that identifies its design pattern role, so a
developer can locate all three patterns by reading the source code.

**Independent Test**: Open each file listed below in Visual Studio; confirm a pattern comment
is present at the top of the class definition.

- [x] T018 [P] [US3] Verified `LoginThreatDetector/Strategies/IDetectionStrategy.cs` — comment: `// Strategy Pattern: interchangeable detection rule interface`
- [x] T019 [P] [US3] Verified `LoginThreatDetector/Strategies/FailedLoginStrategy.cs` — comment: `// Strategy Pattern: concrete strategy — returns true when 3 or more FAILED logins exist`
- [x] T020 [P] [US3] Verified `LoginThreatDetector/Factory/StrategyFactory.cs` — comment: `// Factory Method Pattern: creates the correct IDetectionStrategy from a string selector`
- [x] T021 [P] [US3] Verified `LoginThreatDetector/Template/LogAnalyzer.cs` — comment: `// Template Method Pattern: defines the fixed analysis algorithm sequence`
- [x] T022 [P] [US3] Verified `LoginThreatDetector/Template/LoginLogAnalyzer.cs` — comment: `// Template Method Pattern: concrete implementation of the three analysis steps`

**Checkpoint**: US3 complete. All 5 pattern files carry clear, correct pattern comments. ✅

---

## Phase N: Polish & Cross-Cutting Concerns

- [x] T023 Run all NUnit tests in Visual Studio Test Explorer — 14 tests, all green ✅
- [ ] T024 Manual acceptance walkthrough per spec — (a) add 3 failed logins, click Analyze → red "Threat Detected"; (b) add 2 failed + any success, click Analyze → green "System Safe"; (c) click Analyze with empty logs → green "System Safe"; (d) add mix, verify grid shows all entries in order
- [ ] T025 Run quickstart.md validation — open solution, restore NuGet, build (0 errors), run tests (all green), run app (F5), complete manual walkthrough

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies — can start immediately
- **Phase 2 (Foundational)**: Depends on Phase 1 — BLOCKS all user stories
- **Phase 3 (US1)**: Depends on Phase 2 — write tests T006-T008 first (TDD), then implement T009-T015
- **Phase 4 (US2)**: Depends on T015 (MainForm with `_logs` and Add buttons)
- **Phase 5 (US3)**: Depends on T009–T013 (all pattern class files must exist)
- **Phase N (Polish)**: Depends on all user story phases

### User Story Dependencies

- **US1 (P1)**: Can start after Phase 2 — no dependency on US2 or US3
- **US2 (P2)**: Depends on T015 (needs `_logs` and Add buttons in MainForm); independent of US3
- **US3 (P3)**: Depends on T009–T013 (pattern files); can run parallel with US2

---

## Notes

- Framework: net10.0-windows (.NET Framework 4.7.2 not available; .NET 10 SDK installed)
- 14 unit tests pass (LoginLogTests: 1, FailedLoginStrategyTests: 7, StrategyFactoryTests: 3, LoginLogAnalyzerTests: 3)
- Build: 0 errors, 0 warnings
- T024 and T025 require manual UI walkthrough in Visual Studio
