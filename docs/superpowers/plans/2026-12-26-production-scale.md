# Production Readiness for 100k+ Missions Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** With more than 100,000 missions, predictions stay accurate, fast and checked before they reach users.

**Architecture:** The database keeps adding missions up into monthly totals. The Trainer builds features, evaluates, publishes a model only if it is good enough, and precomputes the answers. The API only looks them up.

**Tech Stack:** .NET 9, ML.NET 6.0.0 (FastTree), EF Core 9, PostgreSQL, xUnit

**Spec:** "Is there any other additional technique I should implement in production with more than 100k data?"

This replaces `2026-12-24-large-mission-data.md`, which was written before the Trainer was split from the API.

## Global Constraints

- Target `net9.0`. `MLHub.Api` and `MLHub.Trainer` reference `MLHub.Core`, never each other.
- Repositories and `PilotDataMapping` use LINQ query syntax, with no lambdas.
- The JSON of `/api/pilots` and `/api/predictions` keeps its shape.
- Load testing uses a database named `MLNetDB_load`, never `MLNetDB`.
- The security defaults in the global `CLAUDE.md` are done before deployment. They are not repeated here.
- The folder is not a Git repository. Run `git init` and check ignored files before adding commit steps.

## Review Focus

- A new pilot with under a year of history: still gets a prediction, from the month alone.
- A month with no missions for an active pilot: counts as 0 minutes, not as missing.
- A mission dated in the future, or with negative minutes: excluded and logged.
- A training run whose model is worse than the current one: the current one stays, with a warning.
- A request outside the precomputed months: 404 with a clear message, never a made-up number.

---

### Task 1: Load test data and measure

**Files:**
- Create: `db/load_test_data.sql`

- [ ] **Step 1:** In `MLNetDB_load`, generate 500 pilots and 500,000 missions over 5 years with `generate_series`, giving each pilot a different level and season.
- [ ] **Step 2:** Run the Trainer and API against it. Record training time, peak memory, model file size, time per prediction and `EXPLAIN (ANALYZE, BUFFERS)` of the totals query.

Every later task is judged against these numbers.

### Task 2: An evaluation you can trust

**Files:**
- Create: `MLHub.Tests/` (xUnit, references Core and Trainer)
- Modify: `MLHub.Trainer/Features/PilotHours/Evaluation.cs`

**Interfaces:**
- Produces: `record EvaluationResult(float DayError, float NightError, float DayBaseline, float NightBaseline)`, `EvaluationResult Evaluation.Run(List<MissionRow> rows, PilotModel model)`

- [ ] **Step 1:** Write `TestSetIsTheNewest12Months`: for rows from January 2022 to December 2025, the test set starts January 2025 and every training row is earlier. Run it and see it fail.
- [ ] **Step 2:** Replace the fixed October 2025 cut-off. Compute the simple guess once into a dictionary, and skip and count test rows with no history.
- [ ] **Step 3:** Compare FastTree, LightGBM and SDCA on the real data. Keep the one with the lowest error.

### Task 3: Give the model each pilot's history

This is likely to matter most. One column per pilot works for 3 pilots, but spreads the data thin over hundreds.

**Files:**
- Create: `MLHub.Core/Features/PilotHours/HistoryFeatures.cs`
- Modify: `MLHub.Core/Features/PilotHours/PilotModel.cs`

**Interfaces:**
- Produces: `static List<MissionRow> HistoryFeatures.Add(IReadOnlyList<MissionRow> rows)`, adding `DaySameMonth`, `NightSameMonth` (average of the same month in earlier years), `DayPreviousYear`, `NightPreviousYear` (average of the 12 months ending 12 months before the row) and `HasHistory` (0 or 1)

- [ ] **Step 1:** Write `FeaturesUseOnlyDataAtLeast12MonthsOld`: changing any value less than 12 months before a row leaves that row's features unchanged. Run it and see it fail.
- [ ] **Step 2:** Implement, and add the features to `Concatenate`. The 12-month gap means the same features exist when forecasting a year ahead.
- [ ] **Step 3:** Run `evaluate` with and without the pilot ID columns. Keep whichever has the lower error.

### Task 4: Publish only good models

**Files:**
- Create: `MLHub.Trainer/Features/PilotHours/ModelGate.cs`
- Modify: `PilotHoursTrainingJob.cs`, `MLHub.Core/Features/PilotHours/ModelFile.cs`

**Interfaces:**
- Consumes: `EvaluationResult`
- Produces: `static bool ModelGate.ShouldPublish(EvaluationResult candidate, EvaluationResult? current)`

- [ ] **Step 1:** Write tests: false if either error exceeds its baseline; false if either is more than 5% above `current`; true for a first model that beats the baseline.
- [ ] **Step 2:** Evaluate before training on all rows. Save the result with the model, and keep the last 7 model files for rollback.

### Task 5: Precompute the answers

**Files:**
- Modify: `TrainedPilotData.cs`, `ModelFile.cs`, `PilotPredictionService.cs`, `PilotHoursTrainingJob.cs`

**Interfaces:**
- Produces: `TrainedPilotData.Predictions` as `Dictionary<(string PilotId, int Year, int Month), PilotPrediction>`, covering the training window and 12 months ahead

- [ ] **Step 1:** Write `PredictReturnsNullOutsideTheWindow` and `PredictReturnsRecordedMinutesForAPastMonth`.
- [ ] **Step 2:** Fill the dictionary in the Trainer and look it up in the API. Stop saving raw rows and models in the file the API reads.
- [ ] **Step 3:** Repeat the Task 1 prediction timing. Expected: it no longer grows with the number of rows.

### Task 6: Clean and limit the data

**Files:**
- Modify: `PilotRepository.cs`, `IPilotRepository.cs`, `PilotDataMapping.cs`

**Interfaces:**
- Produces: `List<MonthlyTotal> GetMonthlyTotals(DateTime from, DateTime to)`

- [ ] **Step 1:** Write tests for the three data cases in Review Focus (empty month, future date, negative minutes).
- [ ] **Step 2:** Train on 60 complete months, excluding the current partial month. Add 0-minute rows only between a pilot's first and last mission, or up to the latest month if the pilot is still active.
- [ ] **Step 3:** Only if Task 1 shows a slow query, add this index and measure again:

```sql
CREATE INDEX CONCURRENTLY "PilotMissions_date_idx"
ON "PilotMissions" ("MissionDate") INCLUDE ("pilotId", "dayFlyMinutes", "NightFlyMinutes");
```

### Task 7: Run and watch it

**Files:**
- Modify: `TrainingWorker.cs`, `MLHub.Api/Program.cs`

- [ ] **Step 1:** Train nightly instead of every minute.
- [ ] **Step 2:** Add a `/health` endpoint that reports unhealthy when the model is missing or over 48 hours old.
- [ ] **Step 3:** At each month end, log the error between what was predicted for that month and what was flown. Alert when it is over 1.2 times the evaluation error.

## Not needed at this size

GPUs, TensorFlow, Spark and message queues. 100,000 missions become at most a few tens of thousands of monthly totals in realistic use, which ML.NET handles on one machine.
