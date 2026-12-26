# Generic Project Names and Pilot Hours Feature Folder Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Give the three projects generic names and put all pilot hours training and prediction code in a `Features/PilotHours` folder.

**Architecture:** `PilotHoursApi`, `PilotHours.ML` and `PilotHours.Trainer` become `MLHub.Api`, `MLHub.Core` and `MLHub.Trainer`. Each gets `Features/PilotHours/`. Outside that folder only startup code and the training schedule remain. Behavior does not change.

**Tech Stack:** .NET 9, ML.NET 6.0.0, EF Core 9, PostgreSQL

**Spec:** "Change the project names `PilotHoursApi`, `PilotHours.ML`, `PilotHours.Trainer` into a generic name, and create a folder for the feature pilot hour ML training and prediction functionality."

## Target layout

```
backend/
  MLHub.sln
  MLHub.Api/
    Program.cs
    Features/PilotHours/   PilotHoursRegistration.cs, PilotsController.cs, PredictionsController.cs
  MLHub.Core/
    Features/PilotHours/   PilotModel.cs, PilotPredictionService.cs, TrainedPilotData.cs, ModelFile.cs, ModelStore.cs
  MLHub.Trainer/
    Program.cs, TrainingWorker.cs
    Features/PilotHours/   PilotHoursRegistration.cs, PilotHoursTrainingJob.cs, Evaluation.cs
      Data/                the six database files
  models/pilot-models.zip
```

## Global Constraints

- Target stays `net9.0`. `MLHub.Api` and `MLHub.Trainer` reference `MLHub.Core`, never each other.
- Namespaces follow folders, for example `MLHub.Trainer.Features.PilotHours.Data`.
- Routes (`api/pilots`, `api/predictions`), JSON, ports, database names and `models/pilot-models.zip` do not change.
- Keep both `UserSecretsId` values (`1d503600-a986-4739-ba77-41767523e0bd`, `pilothours-trainer`). Changing one loses the stored secrets.
- The testing schedule (1 minute) and the commented midnight line stay as they are.
- Repositories and mapping keep LINQ query syntax, with no lambdas.
- `appsettings*.json` files stay ignored by `.gitignore`.
- The folder is not a Git repository, so there are no commit steps. Task 1 makes a backup copy instead.

## Review Focus

- Visual Studio left open: it locks files and recreates old folders. Close it first.
- Stale `bin`/`obj` after a folder rename: delete them before building.
- A model file saved before the rename: the renamed API must still load it.
- Trainer started after the rename: it must still find its connection string.
- Angular frontend: it must work unchanged, because URLs and JSON are the same.

---

### Task 1: Back up, record a baseline, rename the projects

**Files:**
- Create: `scripts/verify.sh`
- Rename: `PilotHours.sln` to `MLHub.sln`; `PilotHoursApi/` to `MLHub.Api/`; `PilotHours.ML/` to `MLHub.Core/`; `PilotHours.Trainer/` to `MLHub.Trainer/`; each `.csproj` (and `.csproj.user`) to match
- Modify: all `.cs`, `.csproj`, `.sln` files and `MLHub.Trainer/Properties/launchSettings.json`

**Interfaces:**
- Produces: `scripts/verify.sh save|check`, run while the API is listening on `http://localhost:5080`.

- [ ] **Step 1:** Close Visual Studio and stop any running API or Trainer.
- [ ] **Step 2:** Copy `backend` to `../backend_backup_2026-12-26`.
- [ ] **Step 3:** Create `scripts/verify.sh`:

```bash
#!/bin/sh
# Usage: sh scripts/verify.sh save|check   (the API must be running)
base=http://localhost:5080/api
capture() {
  curl -s -w ' [%{http_code}]\n' "$base/pilots"
  for q in "pilotId=1001&year=2025&month=3" "pilotId=1002&year=2027&month=1" "pilotId=9999&year=2025&month=3"; do
    curl -s -w ' [%{http_code}]\n' "$base/predictions?$q"
  done
}
if [ "$1" = save ]; then capture > scripts/baseline.txt; else capture | diff scripts/baseline.txt - && echo SAME; fi
```

- [ ] **Step 4:** Start the current API (`dotnet run --project PilotHoursApi`), run `sh scripts/verify.sh save`, and stop the API. Expected: `baseline.txt` has four lines with statuses 200, 200, 200, 404.
- [ ] **Step 5:** Rename the folders and project files, and delete every `bin` and `obj` folder.
- [ ] **Step 6:** Replace the text `PilotHoursApi` with `MLHub.Api`, `PilotHours.ML` with `MLHub.Core`, and `PilotHours.Trainer` with `MLHub.Trainer` in the files listed above. Keep the project GUIDs and `UserSecretsId` values.
- [ ] **Step 7:** Run `dotnet build MLHub.sln`. Expected: 0 warnings, 0 errors.
- [ ] **Step 8:** Start `MLHub.Api` with the existing model file and run `sh scripts/verify.sh check`. Expected: `SAME`.

### Task 2: Feature folder for prediction (ML and API)

**Files:**
- Move: the five `.cs` files in `MLHub.Core/` to `MLHub.Core/Features/PilotHours/`
- Move: `MLHub.Api/Controllers/*.cs` to `MLHub.Api/Features/PilotHours/`
- Create: `MLHub.Api/Features/PilotHours/PilotHoursRegistration.cs`
- Modify: `MLHub.Api/Program.cs`, and `using` lines in `MLHub.Trainer`

**Interfaces:**
- Produces:
  - namespace `MLHub.Core.Features.PilotHours` for all ML types
  - `static IServiceCollection AddPilotHoursPrediction(this IServiceCollection services, string contentRoot, string? modelsFolder)` in namespace `MLHub.Api.Features.PilotHours`

- [ ] **Step 1:** Move the files and update namespaces and `using` lines.
- [ ] **Step 2:** Move the `ModelStore` and `PilotPredictionService` registrations from `Program.cs` into `AddPilotHoursPrediction`. `Program.cs` calls it with `builder.Environment.ContentRootPath` and `builder.Configuration["Models:Folder"]`.
- [ ] **Step 3:** Run `dotnet build MLHub.sln`. Expected: 0 warnings, 0 errors.
- [ ] **Step 4:** Start the API and run `sh scripts/verify.sh check`. Expected: `SAME`.

### Task 3: Feature folder for training (Trainer)

**Files:**
- Move: `MLHub.Trainer/Data/` and `Evaluation.cs` to `MLHub.Trainer/Features/PilotHours/`
- Create: `Features/PilotHours/PilotHoursTrainingJob.cs`, `Features/PilotHours/PilotHoursRegistration.cs`
- Modify: `MLHub.Trainer/TrainingWorker.cs`, `MLHub.Trainer/Program.cs`

**Interfaces:**
- Consumes: namespace `MLHub.Core.Features.PilotHours`.
- Produces:
  - `class PilotHoursTrainingJob(IPilotRepository repository, string modelPath, ILogger<PilotHoursTrainingJob> logger)` with `void Run()`
  - `static IServiceCollection AddPilotHoursTraining(this IServiceCollection services, string connectionString, string modelPath)`
  - `TrainingWorker(IServiceScopeFactory scopes, ILogger<TrainingWorker> logger)`

- [ ] **Step 1:** Move the files and update namespaces.
- [ ] **Step 2:** Move the body of `TrainingWorker.Train()` into `PilotHoursTrainingJob.Run()`. The worker keeps the schedule and error handling, and calls the job inside a new scope.
- [ ] **Step 3:** Put the `DbContext`, repository and job (scoped) registrations in `AddPilotHoursTraining`. `Program.cs` keeps the `evaluate` argument and registers the worker with `AddHostedService<TrainingWorker>()`.
- [ ] **Step 4:** Run `dotnet build MLHub.sln`. Expected: 0 warnings, 0 errors.
- [ ] **Step 5:** Rename `models/pilot-models.zip` to `pilot-models.old.zip`, start the Trainer, and wait about 70 seconds. Expected: log line `Trained on ... monthly totals and saved ...pilot-models.zip`.
- [ ] **Step 6:** Start the API and run `sh scripts/verify.sh check`. Expected: `SAME`, as long as the database has not changed since Task 1.
- [ ] **Step 7:** Run `dotnet run --project MLHub.Trainer -- evaluate`. Expected: one accuracy line for day minutes and one for night minutes.
- [ ] **Step 8:** Delete `pilot-models.old.zip`. Reopen `MLHub.sln` in Visual Studio and set the startup projects again.
