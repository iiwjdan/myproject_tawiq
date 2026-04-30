# Research: Login Threat Detector

**Branch**: `003-threat-detection-simulator` | **Date**: 2026-04-29
**Phase**: 0 — Pre-design research

## Decision 1: Template Method — Abstract LogAnalyzer

**Decision**: `LogAnalyzer` is an abstract class. `AnalyzeLogs()` is a non-virtual public method that calls three protected abstract steps in order: `LoadLogs()`, `ApplyStrategy()`, `GenerateReport()`. `LoginLogAnalyzer` is the single concrete subclass.

**Rationale**: Making `AnalyzeLogs()` non-virtual prevents subclasses from bypassing the algorithm sequence — the core guarantee of the Template Method pattern. C# abstract class with protected abstract methods is the idiomatic implementation.

**Alternatives considered**:
- Interface with default methods (C# 8+): Rejected — default interface methods are not the same as Template Method and blur the abstract/concrete boundary.
- Virtual method with `base.AnalyzeLogs()` call: Rejected — callers could skip the base call, breaking the template.

---

## Decision 2: Strategy Pattern — IDetectionStrategy

**Decision**: `IDetectionStrategy` is a single-method interface: `bool Detect(IList<LoginLog> logs)`. `FailedLoginStrategy` is the concrete implementation. The strategy is passed to `LoginLogAnalyzer` via constructor injection.

**Rationale**: A single-method interface is idiomatic C# for the Strategy pattern. Constructor injection makes the dependency explicit and keeps the class unit-testable without mocking a static call.

**Alternatives considered**:
- `Func<IList<LoginLog>, bool>` delegate: Rejected — a named interface type makes the pattern more visible in code and is more instructive for the educational purpose.
- Property injection: Rejected — constructor injection is simpler and signals that the strategy is a required dependency.

---

## Decision 3: Factory Method — StrategyFactory

**Decision**: `StrategyFactory` is a static class with one static method `Create(string type)`. It uses a case-insensitive comparison and throws `ArgumentException` for unknown types.

**Rationale**: A static factory is the simplest C# idiom for this pattern in a WinForms app with no DI container. Throwing on unknown input surfaces bugs early.

**Alternatives considered**:
- Dictionary-based factory: Rejected — over-engineered for a single strategy; hides the factory logic.
- Returning `null` for unknown types: Rejected — forces null checks on callers, which is error-prone.
- Enum parameter instead of string: Rejected — the spec explicitly calls for a string-based factory.

---

## Decision 4: .NET Target Version

**Decision**: .NET Framework 4.7.2 (Windows).

**Rationale**: Default for new WinForms projects in Visual Studio 2019/2022. Requires zero additional setup and works with all Visual Studio Community editions. Keeps the project simple as required by the spec.

**Alternatives considered**:
- .NET 8 WinForms: Supported but requires SDK-style `.csproj` and may need extra steps in older VS installations. Rejected to keep setup frictionless.

---

## Decision 5: Testing Framework

**Decision**: NUnit 4 in a separate `LoginThreatDetector.Tests` project.

**Rationale**: NUnit is widely used for C# desktop projects, well-integrated with Visual Studio Test Explorer, and has a clean assertion syntax. A separate test project keeps the main project free of test dependencies.

**Alternatives considered**:
- MSTest: Both work equally. NUnit chosen for cleaner `Assert.That` syntax.

---

## Decision 6: WinForms TDD Boundary

**Decision**: WinForms `Forms/` classes are excluded from TDD. All business logic (Models, Strategies, Factory, Template) is fully unit-tested. `MainForm` contains only wiring code (constructing objects, calling `AnalyzeLogs()`, updating controls).

**Rationale**: WinForms controls require an `Application.Run` message loop; headless unit testing of form event handlers requires heavy mocking infrastructure disproportionate for this demo. The constitution's TDD principle (Principle II) is satisfied by 100% test coverage of all non-UI classes.

**Constitution reference**: Principle II permits documented exceptions with written justification in the Complexity Tracking table.

---

## All NEEDS CLARIFICATION Resolved

No unknowns remained after reviewing the spec. All classes, folder structure, detection logic, and UI elements were fully specified by the user.
