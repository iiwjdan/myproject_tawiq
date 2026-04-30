# Feature Specification: Login Threat Detector

**Feature Branch**: `003-threat-detection-simulator`
**Created**: 2026-04-29
**Status**: Draft
**Input**: User description: "Simple C# WinForms application called LoginThreatDetector demonstrating Template Method, Strategy, and Factory Method design patterns."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Add Login Entries and Detect Threats (Priority: P1)

A user operates the LoginThreatDetector desktop application, entering usernames and recording them as FAILED or SUCCESS login attempts. After adding entries, the user clicks "Analyze Logs" to find out whether the recorded activity constitutes a security threat.

**Why this priority**: This is the entire purpose of the application — adding logs and triggering analysis is the single core workflow that every other element supports.

**Independent Test**: Open the app, add 3 or more failed login entries for any username, click "Analyze Logs", and verify the result label shows "Threat Detected" in red. Then restart, add only 2 failed logins, click "Analyze Logs", and verify "System Safe" appears in green.

**Acceptance Scenarios**:

1. **Given** the app is open with no logs, **When** the user types a username, clicks "Add Failed Login" three times, and then clicks "Analyze Logs", **Then** the result label displays "Threat Detected" in red text.
2. **Given** the app is open with no logs, **When** the user adds 2 failed login entries and clicks "Analyze Logs", **Then** the result label displays "System Safe" in green text.
3. **Given** the app has a mix of success and failed logins totaling fewer than 3 failures, **When** the user clicks "Analyze Logs", **Then** the result label displays "System Safe" in green text.
4. **Given** the app is open with no logs, **When** the user clicks "Analyze Logs" immediately, **Then** the result label displays "System Safe" in green text (zero failures is below the threshold).

---

### User Story 2 - View Login Log History in Grid (Priority: P2)

After adding login entries, the user can see all recorded logs displayed in a tabular grid showing Username, Status, and Timestamp for each entry.

**Why this priority**: Seeing what has been recorded lets the user confirm the log state before triggering analysis and understand why a result was produced.

**Independent Test**: Add several entries with different usernames and statuses. Confirm the grid shows all entries in order, with the correct Username, Status, and Timestamp columns.

**Acceptance Scenarios**:

1. **Given** no logs exist, **When** the user enters "alice" and clicks "Add Failed Login", **Then** the grid shows one row: Username="alice", Status="FAILED", Timestamp=current date and time.
2. **Given** the grid already has entries, **When** the user enters "bob" and clicks "Add Success Login", **Then** a new row appears with Username="bob", Status="SUCCESS", and the current timestamp.
3. **Given** multiple entries have been added, **When** the user views the grid, **Then** all entries appear in the order they were added.

---

### User Story 3 - Verify Design Pattern Structure (Priority: P3)

A developer opens the project in Visual Studio and can clearly identify each of the three design patterns (Template Method, Strategy, Factory Method) through the class structure and in-code comments, without needing external documentation.

**Why this priority**: The educational value of the application depends on the patterns being clearly distinguishable; this is secondary to the working UI but is an explicit deliverable.

**Independent Test**: Open each class file in Visual Studio and locate the comment identifying its design pattern. Confirm each class plays the role described.

**Acceptance Scenarios**:

1. **Given** the project is open in Visual Studio, **When** the developer opens `/Template/LogAnalyzer.cs`, **Then** it is an abstract class whose `AnalyzeLogs()` method calls three steps in order — load logs, apply strategy, generate report — with a comment marking it as the Template Method pattern.
2. **Given** the project is open in Visual Studio, **When** the developer opens `/Strategies/IDetectionStrategy.cs` and `/Strategies/FailedLoginStrategy.cs`, **Then** they show an interface and a concrete implementation that returns true when 3 or more failed logins are present, each with a comment marking the Strategy pattern.
3. **Given** the project is open in Visual Studio, **When** the developer opens `/Factory/StrategyFactory.cs`, **Then** it shows a method accepting a string type and returning the correct `IDetectionStrategy` instance, with a comment marking the Factory Method pattern.

---

### Edge Cases

- What happens when the user clicks "Analyze Logs" with an empty log list? The result shows "System Safe" (0 failures is below the threshold).
- What happens when the user enters an empty username? The entry is accepted and recorded with a blank username without crashing.
- What happens if the user clicks "Analyze Logs" multiple times? Each click re-analyzes the current logs and updates the result label accordingly.
- What happens when all entries are SUCCESS status? The result shows "System Safe" since there are zero failures.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The application MUST provide a text field for entering a username.
- **FR-002**: The application MUST provide a button to record the entered username as a FAILED login entry.
- **FR-003**: The application MUST provide a button to record the entered username as a SUCCESS login entry.
- **FR-004**: Each login entry MUST capture Username, Status (FAILED or SUCCESS), and Timestamp at the moment of creation.
- **FR-005**: The application MUST display all recorded login entries in a grid with columns for Username, Status, and Timestamp.
- **FR-006**: The application MUST provide a button to trigger log analysis.
- **FR-007**: When analysis is triggered, the system MUST count all FAILED entries in the current session.
- **FR-008**: If the FAILED entry count is 3 or more, the system MUST display "Threat Detected" in red text.
- **FR-009**: If the FAILED entry count is fewer than 3, the system MUST display "System Safe" in green text.
- **FR-010**: The application MUST implement the Template Method pattern: an abstract `LogAnalyzer` class with a `AnalyzeLogs()` method that executes exactly three steps in order — load logs, apply strategy, generate report.
- **FR-011**: The application MUST implement the Strategy pattern: an `IDetectionStrategy` interface and a `FailedLoginStrategy` concrete class that returns true when 3 or more failed logins are present.
- **FR-012**: The application MUST implement the Factory Method pattern: a `StrategyFactory` class that accepts a string type parameter and returns the appropriate `IDetectionStrategy` instance.
- **FR-013**: The codebase MUST be organized into these folders: `/Models`, `/Strategies`, `/Factory`, `/Template`, `/Forms`.
- **FR-014**: Each class file MUST include a comment identifying which design pattern it implements.
- **FR-015**: The application MUST NOT use a database or any external file storage; all data exists in memory for the current session only.

### Key Entities

- **LoginLog**: A single login attempt record. Attributes: Username (text), Status (FAILED or SUCCESS), Timestamp (date and time of creation).
- **IDetectionStrategy**: A behavioral contract representing an interchangeable evaluation rule applied to a collection of login logs to determine whether a threat condition is met.
- **LogAnalyzer**: An abstract orchestrator that defines a fixed sequence of analysis steps (Template Method), delegating the threat evaluation step to an `IDetectionStrategy`.
- **StrategyFactory**: A creator that produces the correct `IDetectionStrategy` instance given a string selector.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can record a login entry in 2 interactions or fewer: type a username and click one button.
- **SC-002**: The analysis result appears immediately after the user clicks "Analyze Logs" with no perceptible delay.
- **SC-003**: The application shows "Threat Detected" in 100% of test cases where 3 or more failed logins are present.
- **SC-004**: The application shows "System Safe" in 100% of test cases where fewer than 3 failed logins are present.
- **SC-005**: All three design patterns are identifiable by a developer through class structure and in-code comments alone, without any external documentation.
- **SC-006**: The project builds and runs in Visual Studio without errors and requires no additional setup steps beyond opening the solution file.

## Assumptions

- All login log data is stored in memory only; no persistence between application sessions is required or expected.
- The application is for a single desktop user; no multi-user, networked, or concurrent-access scenarios are in scope.
- Username input accepts any text; no format validation (length, allowed characters, uniqueness) is required.
- The application is an educational demonstration tool and does not connect to any real authentication system.
- The project targets Windows desktop via WinForms and is built using Visual Studio on Windows.
- No application-level authentication is required to use the tool.
- The only detection rule is: 3 or more failed logins equals a threat. No configurable thresholds or additional rules are in scope.
