# Pattern Interface Contracts

**Feature**: 003-threat-detection-simulator (Login Threat Detector)
**Date**: 2026-04-29

---

## IDetectionStrategy (Strategy Pattern)

The interchangeable evaluation contract. Any detection rule implements this interface.

```
Method: bool Detect(IList<LoginLog> logs)

Input:
  logs — the full in-memory log collection (read-only access expected)

Output:
  true  → threat condition is met
  false → no threat

Invariants:
  - Implementors MUST NOT modify the logs collection
  - Method must be side-effect-free (pure function)
```

**Known implementations**: `FailedLoginStrategy`

---

## LogAnalyzer (Template Method — abstract)

The algorithm skeleton. Subclasses fill in the three steps; the template guarantees the execution order.

```
Public (non-virtual):
  string AnalyzeLogs()
    → calls step 1 then 2 then 3 in order
    → returns final result string

Protected abstract (overridden by subclass):
  List<LoginLog> LoadLogs()
    → provides the log collection to analyze

  bool ApplyStrategy(List<LoginLog> logs)
    → evaluates the logs; returns true if threat detected

  string GenerateReport(bool isThreat)
    → returns "Threat Detected" or "System Safe"
```

**Invariant**: `AnalyzeLogs()` is non-virtual. Subclasses cannot alter the step sequence.

**Known implementations**: `LoginLogAnalyzer`

---

## StrategyFactory (Factory Method)

```
Static method: IDetectionStrategy Create(string type)

Inputs:
  type — case-insensitive string selector

Outputs:
  "failed" (any case) → new FailedLoginStrategy()
  anything else       → throws ArgumentException

Invariant: always returns a concrete IDetectionStrategy; never returns null
```
