# Data Model: E-Commerce Security Monitoring System

**Feature**: 001-ecommerce-security-monitor
**Date**: 2026-04-28
**Amended**: 2026-04-28 — OOP inheritance hierarchy added; Alert hierarchy documented

## Inheritance Hierarchy

```
BaseEntity (abstract)
├── User
├── Order
├── SecurityLog
└── Alert (abstract)
    ├── LowAlert
    ├── MediumAlert
    └── HighAlert
```

`BaseEntity` provides `Id` (int, private set) and `CreatedAt` (DateTime UTC, private set)
to all six classes, eliminating duplicate declarations.

`Alert` is abstract and adds `Title`, `Message`, and the abstract methods
`GetDisplayColor()` and `GetSeverityLabel()`, overridden by each concrete subclass.

---

## BaseEntity

Shared base for all domain entities. Fields have `private set` — external code cannot
mutate them after construction.

| Field | Type | Notes |
|-------|------|-------|
| Id | int (private set) | Set by DB autoincrement on insert |
| CreatedAt | DateTime (private set) | UTC; set in protected constructor |

---

## Entities

### User

Represents an account holder. Internal password hash is a private field — not exposed
as a public property. External callers use `VerifyPassword(string raw)`.

| Field | Type | Constraints | Visibility |
|-------|------|-------------|------------|
| Id | int | PK, auto-increment | public, private set (inherited) |
| CreatedAt | DateTime | NOT NULL, UTC | public, private set (inherited) |
| Username | string | NOT NULL, UNIQUE, max 100 | public, private set |
| _passwordHash | string | NOT NULL, BCrypt | private field |
| Role | Role (enum) | NOT NULL | public, private set |

**Methods**: `static Create(username, passwordHash, role)`, `VerifyPassword(raw)`
**Relationships**: One User → many Orders, many SecurityLogs

---

### Order

| Field | Type | Constraints | Visibility |
|-------|------|-------------|------------|
| Id | int | PK, auto-increment | public, private set (inherited) |
| CreatedAt | DateTime | NOT NULL, UTC | public, private set (inherited) |
| UserId | int | FK → User.Id, NOT NULL | public, private set |
| Amount | decimal | NOT NULL, > 0, stored as REAL | public, private set |

**Methods**: `static Create(userId, amount)`
**Relationships**: Many Orders → one User

---

### SecurityLog

Note: `Timestamp` is inherited as `CreatedAt` from `BaseEntity`. The `Details` field
holds supplementary context such as the order amount for CREATE_ORDER events.

| Field | Type | Constraints | Visibility |
|-------|------|-------------|------------|
| Id | int | PK, auto-increment | public, private set (inherited) |
| CreatedAt | DateTime | NOT NULL, UTC | public, private set (inherited) |
| UserId | int? | FK → User.Id, NULLABLE | public, private set |
| ActionType | ActionType (enum) | NOT NULL | public, private set |
| Details | string? | NULLABLE | public, private set |

**Methods**: `static Create(userId, actionType, details)`
**Relationships**: Many SecurityLogs → one User (nullable)

---

### Alert (abstract base)

Abstract class — never instantiated directly. Concrete subclasses are `LowAlert`,
`MediumAlert`, `HighAlert`.

| Field/Method | Type | Notes |
|---|---|---|
| Id | int | inherited from BaseEntity |
| CreatedAt | DateTime | inherited from BaseEntity |
| Title | string (private set) | Short threat description |
| Message | string (private set) | Full explanation |
| GetDisplayColor() | abstract Color | Overridden per severity |
| GetSeverityLabel() | abstract string | Overridden per severity |

---

### LowAlert : Alert

```
GetDisplayColor() → Color.LightGreen
GetSeverityLabel() → "LOW"
```
SQLite stores as Severity = 'Low'. Factory: `new LowAlert(title, message)`.

### MediumAlert : Alert

```
GetDisplayColor() → Color.Orange
GetSeverityLabel() → "MEDIUM"
```
SQLite stores as Severity = 'Medium'. Factory: `new MediumAlert(title, message)`.

### HighAlert : Alert

```
GetDisplayColor() → Color.Red
GetSeverityLabel() → "HIGH"
```
SQLite stores as Severity = 'High'. Factory: `new HighAlert(title, message)`.

---

## Enumerations

```csharp
public enum Role { Admin, User }
public enum ActionType { LOGIN_SUCCESS, LOGIN_FAILED, CREATE_ORDER }
// Note: No Severity enum — severity is expressed by class type (polymorphism)
```

---

## SQLite Schema (DDL)

`CreatedAt` replaces `Timestamp` in SecurityLogs (aligned with BaseEntity). Alert rows
store a `Severity` discriminator column so `AlertRepository` can reconstruct the correct
subclass on load.

```sql
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT    NOT NULL UNIQUE,
    PasswordHash TEXT    NOT NULL,
    Role         TEXT    NOT NULL CHECK(Role IN ('Admin','User')),
    CreatedAt    TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Orders (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId    INTEGER NOT NULL REFERENCES Users(Id),
    Amount    REAL    NOT NULL CHECK(Amount > 0),
    CreatedAt TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS SecurityLogs (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId     INTEGER REFERENCES Users(Id),
    ActionType TEXT    NOT NULL
               CHECK(ActionType IN ('LOGIN_SUCCESS','LOGIN_FAILED','CREATE_ORDER')),
    Details    TEXT,
    CreatedAt  TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Alerts (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Title     TEXT NOT NULL,
    Message   TEXT NOT NULL,
    Severity  TEXT NOT NULL CHECK(Severity IN ('Low','Medium','High')),
    CreatedAt TEXT NOT NULL
);
```

**Note on Alert reconstruction**: `AlertRepository.GetAll()` reads the `Severity`
column and uses a factory to instantiate the correct subclass:
`LowAlert`, `MediumAlert`, or `HighAlert`. The abstract `Alert.GetDisplayColor()` is
then called in the UI without any switch statement.

---

## Seed Data

```sql
INSERT INTO Users (Username, PasswordHash, Role, CreatedAt) VALUES
  ('admin',  '<bcrypt of Admin123!>', 'Admin', '<utc-iso>'),
  ('user1',  '<bcrypt of User123!>',  'User',  '<utc-iso>');
```

---

## Validation Rules

| Entity | Field | Rule |
|--------|-------|------|
| User | Username | Not empty; max 100 chars |
| User | Password input | Not empty |
| Order | Amount | > 0 and <= 1,000,000 |
| SecurityLog | ActionType | Must be one of the three enum values |

---

## Threat Detection Thresholds

| Rule Class | Threshold | Returns |
|------------|-----------|---------|
| FailedLoginRule | 5+ consecutive LOGIN_FAILED for same user | new HighAlert(...) |
| TooManyOrdersRule | 10+ CREATE_ORDER within a rolling 1-minute window | new MediumAlert(...) |
| HighOrderAmountRule | Single order Amount > 10,000 | new HighAlert(...) |
