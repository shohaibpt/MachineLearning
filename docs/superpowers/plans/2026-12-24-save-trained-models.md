# Save Trained Models Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Train once, save the models to files, and load them when the API starts.

**Architecture:** `dotnet run -- train` reads the monthly totals, trains both models and writes them to a `models` folder. A normal start only loads those files. Recorded minutes are read per request.

**Tech Stack:** .NET 9, ML.NET 6.0.0, EF Core 9

**Spec:** "How are you storing the trained data?" Today it is not stored: both models live only in memory.

## Global Constraints

- Target `net9.0`; layers stay API → ML → DataAccess.
- Repositories and `PilotDataMapping` use LINQ query syntax, with no lambdas.
- The JSON of `/api/pilots` and `/api/predictions` keeps its shape.
- Files: `models/day.zip`, `models/night.zip`, `models/info.json` (training time and pilot numbers used). Folder set by `Models:Folder`, default `models`.

## Review Focus

- No model files yet: the API stops with a message saying to run `dotnet run -- train`.
- A pilot added after training: predictions return 404 until retrained.
- Training fails halfway: the previous files stay usable.
- A damaged or missing single file: startup fails and names the file.
- No missions at all: `train` says so and writes nothing.

---

### Task 1: Save and load

**Files:**
- Create: `PilotHours.ML/ModelFiles.cs`
- Modify: `PilotHours.ML/PilotModel.cs`

**Interfaces:**
- Produces:
  - `record TrainedModels(ITransformer Day, ITransformer Night, DateTime TrainedAt, HashSet<string> PilotIds)`
  - `static void ModelFiles.Save(TrainedModels models, string folder)`
  - `static TrainedModels ModelFiles.Load(string folder)`

- [ ] **Step 1:** Implement with `MLContext.Model.Save` and `MLContext.Model.Load`. Write to temporary files, then move them into place.
- [ ] **Step 2:** Check that loaded models give the same predictions as the ones just trained.

### Task 2: Train command and startup

**Files:**
- Modify: `PilotHoursApi/Program.cs`, `PilotHoursApi/appsettings.json`, `PilotHours.ML/PilotPredictionService.cs`

**Interfaces:**
- Consumes: Task 1.

- [ ] **Step 1:** Add the `train` argument: load rows, train, save, exit.
- [ ] **Step 2:** On a normal start, call `ModelFiles.Load` instead of training.
- [ ] **Step 3:** Check that startup logs no query against `PilotMissions`.

### Task 3: Recorded minutes per request

**Files:**
- Modify: `PilotHours.DataAccess/IPilotRepository.cs`, `PilotHours.DataAccess/PilotRepository.cs`, `PilotHours.ML/PilotPredictionService.cs`, `PilotHoursApi/Program.cs`

**Interfaces:**
- Produces: `MonthlyTotal? GetMonthlyTotal(long pilotNumber, int year, int month)`

- [ ] **Step 1:** Add the query, filtering on a `MissionDate` range for that month and on the pilot.
- [ ] **Step 2:** Remove `_rows`; check known pilots against `TrainedModels.PilotIds`. Make the service scoped and the models a singleton.
- [ ] **Step 3:** Check that `/api/predictions?pilotId=1002&year=2025&month=3` returns the same JSON as before.
