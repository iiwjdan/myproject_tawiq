# Implementation Plan: Login Threat Detector

**Branch**: `003-threat-detection-simulator` | **Date**: 2026-04-29 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/003-threat-detection-simulator/spec.md`

## Summary

Build a C# WinForms desktop application called **LoginThreatDetector** that demonstrates three design patterns — Template Method, Strategy, and Factory Method — through a simple login-threat analysis tool. Users add FAILED or SUCCESS login entries, click "Analyze Logs", and see "Threat Detected" (red) if 3 or more failures exist, or "System Safe" (green) otherwise. All data is in-memory; no database. The codebase is organized into five folders (`/Models`, `/Strategies`, `/Factory`, `/Template`, `/Forms`) and each class file carries a comment identifying its design pattern.

## Technical Context

**Language/Version**: C# / .NET Framework 4.7.2  
**Primary Dependencies**: System.Windows.Forms (built-in); NUnit 4 (test project only)  
**Storage**: N/A — in-memory only, no persistence  
**Testing**: NUnit 4 in a separate `LoginThreatDetector.Tests` project  
**Target Platform**: Windows desktop (Visual Studio 2019/2022)  
**Project Type**: desktop-app (WinForms)  
**Performance Goals**: Immediate UI response; no latency requirements  
**Constraints**: No database, no external APIs, no third-party libraries in main project  
**Scale/Scope**: Single user, single session, 3 design patterns, ~10 class files

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Specification-First | ✅ PASS | `spec.md` completed via `/speckit-specify` before any implementation |
| II. TDD (NON-NEGOTIABLE) | ✅ PASS (with justified exception) | All non-UI classes are TDD. WinForms `Forms/` layer excluded — see Complexity Tracking. |
| III. Independent User Stories | ✅ PASS | US1 (add + analyze) is fully independent. US2 (grid) shares the `LoginLog` model but is independently demonstrable. US3 (pattern structure) verified by code inspection. |
| IV. Simplicity (YAGNI) | ✅ PASS (with justified complexity) | Three design patterns add abstraction beyond the simplest solution; justified as explicit educational deliverables. See Complexity Tracking. |
| V. Observability | ✅ PASS | Result label shows outcome with color coding. `Debug.WriteLine` for non-trivial operations. Errors surfaced via `MessageBox.Show`. |

**Post-Phase-1 re-check**: All five principles still pass. No violations introduced by the design.

## Project Structure

### Documentation (this feature)

```text
specs/003-threat-detection-simulator/
├── plan.md              # This file
├── spec.md              # Feature specification
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/
│   ├── services.md      # Pattern interface contracts
│   └── repositories.md  # UI behavior contract
├── checklists/
│   └── requirements.md  # Spec quality checklist
└── tasks.md             # Phase 2 output (/speckit-tasks — not yet generated)
```

### Source Code (repository root)

```text
ThreatDetectionSimulator/
├── LoginThreatDetector.sln
├── LoginThreatDetector/                         # Main WinForms project (.NET Framework 4.7.2)
│   ├── Models/
│   │   └── LoginLog.cs                          # Data model
│   ├── Strategies/
│   │   ├── IDetectionStrategy.cs                # Strategy interface
│   │   └── FailedLoginStrategy.cs               # Concrete strategy
│   ├── Factory/
│   │   └── StrategyFactory.cs                   # Factory Method
│   ├── Template/
│   │   ├── LogAnalyzer.cs                       # Abstract Template Method base
│   │   └── LoginLogAnalyzer.cs                  # Concrete Template Method subclass
│   ├── Forms/
│   │   ├── MainForm.cs                          # Event handlers + wiring
│   │   └── MainForm.Designer.cs                 # VS-generated layout
│   ├── Program.cs                               # Application entry point
│   └── LoginThreatDetector.csproj
└── LoginThreatDetector.Tests/                   # NUnit test project
    ├── LoginLogTests.cs
    ├── FailedLoginStrategyTests.cs
    ├── StrategyFactoryTests.cs
    ├── LoginLogAnalyzerTests.cs
    └── LoginThreatDetector.Tests.csproj
```

**Structure Decision**: Single WinForms project with the folder structure specified by the user (`/Models`, `/Strategies`, `/Factory`, `/Template`, `/Forms`). A separate test project keeps NUnit out of the main project's dependencies.

## Implementation Phases

### Phase A — Foundation (US3: pattern structure visible in code)

Implement all non-UI classes with their design pattern comments. Write and pass tests before each implementation.

**Order** (dependency order):
1. `Models/LoginLog.cs` — simple data class; no dependencies
2. `Strategies/IDetectionStrategy.cs` — interface; no dependencies
3. `Strategies/FailedLoginStrategy.cs` — depends on LoginLog + IDetectionStrategy
4. `Factory/StrategyFactory.cs` — depends on IDetectionStrategy + FailedLoginStrategy
5. `Template/LogAnalyzer.cs` — abstract class; depends on LoginLog
6. `Template/LoginLogAnalyzer.cs` — depends on LogAnalyzer + IDetectionStrategy

TDD cycle for each: write failing test → implement → make test pass → refactor.

### Phase B — WinForms UI (US1 + US2)

7. `Forms/MainForm.cs` + `MainForm.Designer.cs` — wire controls to business logic from Phase A
   - P1: Add login entry buttons + result label (US1)
   - P2: DataGridView log display (US2)

UI layer is not unit-tested; tested manually per acceptance scenarios in spec.

### Phase C — Integration Verification

8. Run all unit tests (must be green)
9. Manual UI walkthrough per all acceptance scenarios in spec (US1, US2, US3)

## Test Plan

| Test Class | Test Case | Expected |
|-----------|-----------|----------|
| `LoginLogTests` | Constructor sets all three fields | Fields match args |
| `FailedLoginStrategyTests` | 0 FAILED entries | returns false |
| `FailedLoginStrategyTests` | 2 FAILED entries | returns false |
| `FailedLoginStrategyTests` | 3 FAILED entries | returns true |
| `FailedLoginStrategyTests` | 5 FAILED entries | returns true |
| `FailedLoginStrategyTests` | 3 SUCCESS, 0 FAILED | returns false |
| `FailedLoginStrategyTests` | 2 FAILED + 5 SUCCESS | returns false |
| `FailedLoginStrategyTests` | 3 FAILED + 5 SUCCESS | returns true |
| `StrategyFactoryTests` | Create("failed") | returns FailedLoginStrategy |
| `StrategyFactoryTests` | Create("FAILED") | returns FailedLoginStrategy (case-insensitive) |
| `StrategyFactoryTests` | Create("unknown") | throws ArgumentException |
| `LoginLogAnalyzerTests` | 3 FAILED logs | AnalyzeLogs() returns "Threat Detected" |
| `LoginLogAnalyzerTests` | 2 FAILED logs | AnalyzeLogs() returns "System Safe" |
| `LoginLogAnalyzerTests` | empty log list | AnalyzeLogs() returns "System Safe" |

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| IDetectionStrategy interface + StrategyFactory | Required educational deliverable (Strategy + Factory patterns) | Direct method call in `LoginLogAnalyzer` is simpler but does not demonstrate the patterns |
| Abstract LogAnalyzer class | Required educational deliverable (Template Method pattern) | Plain method in MainForm is simpler but does not demonstrate the pattern |
| Separate test project | TDD compliance (Constitution Principle II) | Embedding tests in main project adds NUnit dependency to the production assembly |
| WinForms Forms/ excluded from TDD | WinForms controls require Application.Run; headless testing requires disproportionate infrastructure | Documented exception per Constitution Principle II |
