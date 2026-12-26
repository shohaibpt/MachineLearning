# Large Mission Data Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** The API starts reliably, and answers predictions quickly, when `PilotMissions` holds millions of rows.

**Architecture:** Totals are read once at startup, limited to a recent window, and kept in a dictionary. Prediction requests never query the database. Measure first, then optimise the query only as far as the numbers require.

**Tech Stack:** .NET 9, EF Core 9, PostgreSQL 18, ML.NET 6.0.0

**Spec:** "In a production database with huge data, how does the first call of `GetMonthlyTotals` cope, and is it called on every prediction?"

## How it works today

- `GetMonthlyTotals()` runs **once, at startup**, before the API accepts requests. It does not run on prediction calls.
- PostgreSQL reads **every** mission, adds them up per pilot per month, and sorts the result.
- C# receives at most one row per pilot per month and keeps them all.
- Each prediction scans that list twice, then runs the two models in memory.
- The query has the default 30-second command timeout. If it takes longer, the API fails to start.

## Global Constraints

- Target `net9.0`; layers stay API → ML → DataAccess.
- Repositories and `PilotDataMapping` use LINQ query syntax, with no lambdas.
- The JSON of `/api/pilots` and `/api/predictions` keeps its shape.
- Load testing uses a database named `MLNetDB_load`, never `MLNetDB`.

## Review Focus

- Startup query slower than the timeout: the log says so clearly.
- Window across a year boundary: 3 months ending February 2026 starts on 1 December 2025.
- Empty `PilotMissions`: the API starts and predictions return 404.
- A pilot with no missions inside the window: predictions return 404.
- A mission with a wrong far-future date: it must not silently move the window past the real data.

---

### Task 1: Measure

**Files:**
- Create: `db/load_test_data.sql`

- [ ] **Step 1:** Write a script for `MLNetDB_load`: the same two tables, 2,000 pilots, 5,000,000 missions over 10 years, using `generate_series`.
- [ ] **Step 2:** Point the API at it and record startup time, peak memory, rows returned, time per prediction, and `EXPLAIN (ANALYZE, BUFFERS)` of the totals query.

Use these numbers to judge every later task.

### Task 2: Limit the history

**Files:**
- Modify: `PilotHours.DataAccess/IPilotRepository.cs`, `PilotHours.DataAccess/PilotRepository.cs`, `PilotHours.ML/PilotDataMapping.cs`, `PilotHours.ML/PilotPredictionService.cs`, `PilotHoursApi/Program.cs`, `PilotHoursApi/appsettings.json`

**Interfaces:**
- Produces: `DateTime? GetLatestMissionDate()`, `List<MonthlyTotal> GetMonthlyTotals(DateTime from)`

- [ ] **Step 1:** Add setting `Training:MonthsOfHistory`, default `60`. `from` is the first day of the month, that many months back, counting the latest mission's month. Ignore mission dates later than today when finding the latest.
- [ ] **Step 2:** Filter with `where mission.MissionDate >= from`, comparing the column directly so an index can be used.
- [ ] **Step 3:** Check that 3 months ending February 2026 gives `2025-12-01`, and that an empty table starts without training.

### Task 3: Make predictions independent of history size

**Files:**
- Modify: `PilotHours.ML/PilotPredictionService.cs`

- [ ] **Step 1:** Replace the list searches with a `Dictionary<(string PilotId, int Year, int Month), MissionRow>` and a `HashSet<string>` of pilot ids, built once. Do not keep the list after training.
- [ ] **Step 2:** Check that `/api/predictions?pilotId=1002&year=2025&month=3` returns the same JSON as before the change.

### Task 4: Speed up startup, only if Task 1 shows it is needed

Apply in this order, measuring after each, and stop when startup is acceptable.

- [ ] **Step 1:** Add the index.

```sql
CREATE INDEX CONCURRENTLY "PilotMissions_date_idx"
ON "PilotMissions" ("MissionDate") INCLUDE ("pilotId", "dayFlyMinutes", "NightFlyMinutes");
```

- [ ] **Step 2:** Raise the command timeout in `AddPilotDataAccess` to 120 seconds.
- [ ] **Step 3:** Create a materialized view of monthly totals, refreshed nightly, and read from it.
- [ ] **Step 4:** Move training to a separate job that saves model files for the API to load.

### Task 5: Make the accuracy check scale

**Files:**
- Modify: `PilotHours.ML/Evaluation.cs`

- [ ] **Step 1:** Test on the newest 12 months instead of the fixed October 2025 cut-off.
- [ ] **Step 2:** Compute the simple guess once into a dictionary by pilot and month, and skip and count test rows with no earlier history.
