# Remove Unused Backend Files Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Remove the backend files that nothing uses, without changing how the backend builds or runs.

**Architecture:** Delete three leftover files and the old generated output, then build the solution. If the owner prefers a holding folder, move the items to `_removed_2026-12-28/` in the project folder instead, keeping their relative paths.

**Tech Stack:** .NET 6, Visual Studio 2022

**Spec:** The request "remove unused files from the backend project" (28 December 2026)

## Global Constraints

- Project folder: `F:\Claude 2027\ML.net 2027`. All paths below are relative to it.
- Backend only. Do not touch `frontend/`.
- `backend/` has uncommitted work. Do not commit, stage, stash or reset anything.
- No source code changes.

## What goes

| Item | Size | Why it is unused | Other copy |
|---|---|---|---|
| `backend/PilotHours.sln` | 4 KB | Lists three projects that no longer exist. `MLHub.sln` replaced it. | Git |
| `backend/MLHub.Api/MLHub.Api.csproj.Backup.tmp` | 1 KB | Temporary copy of the project file; still points to the removed `MLHub.Core` | None |
| `backend/api.log` | 1 KB | Log from 24 December, from the old `PilotHoursApi` folder | None |

Old generated output, about 62 MB, which the tools can recreate:

- .NET 9 builds, from before the move to .NET 6: `backend/MLHub.Api/bin/Debug/net9.0`, `backend/MLHub.Api/obj/Debug/net9.0`, `backend/MLHub.Trainer/bin/Debug/net9.0`, `backend/MLHub.Trainer/obj/Debug/net9.0`, `backend/MLHub.Trainer/bin/Release`, `backend/MLHub.Trainer/obj/Release`
- Visual Studio caches for the old names: `backend/.vs/PilotHours`, `backend/.vs/ProjectEvaluation/pilothours.*.bin`, `backend/MLHub.Api/.vs`

## What stays, although it may look unused

| Item | Why |
|---|---|
| `backend/db/*.sql` | The backups are the only copies of the earlier table data in the project. The other two scripts record how the tables changed. |
| `backend/models/pilot-models.zip` | The API reads it |
| `backend/scripts/` | `verify.sh` compares API answers with `baseline.txt`. The baseline may be out of date, but the script is still usable. |
| `backend/MLHub.Trainer/appsettings.example.json` | Shows which settings to create |
| `backend/docs/`, `backend/CLAUDE.md` | Notes and past plans |
| `backend/.github/workflows/` | Empty, but created on 28 December, so probably about to be used |
| .NET 6 `bin` and `obj`, `backend/.vs/MLHub` | Current build output and Visual Studio settings |

`MLHub.Core` is already gone from disk. Git shows it as deleted but not committed; this plan leaves that alone.

## Review Focus

- A file edited or newly referenced since this plan was written: repeat the reference search before removing (Task 1, Step 1).
- Visual Studio open and holding its cache files: skip a locked cache and report it (Task 2, Step 1).

---

### Task 1: Remove the three leftover files

**Files:** Delete `backend/PilotHours.sln`, `backend/MLHub.Api/MLHub.Api.csproj.Backup.tmp` and `backend/api.log`.

- [ ] **Step 1: Search again for references**

Run in Git Bash, from the project folder:

```bash
grep -rnE --exclude-dir={.git,.vs,bin,obj} 'PilotHours\.sln|api\.log|Backup\.tmp' backend
```

Expected: matches only under `backend/docs/`. Keep any file that is referenced elsewhere.

- [ ] **Step 2: Delete the files.** To restore the solution file later: `git -C backend checkout -- PilotHours.sln`.

### Task 2: Remove old generated output

**Files:** Delete the folders and caches listed under "Old generated output".

- [ ] **Step 1: Delete them.** If Visual Studio has a file locked, leave that item and report it.

- [ ] **Step 2: Build the backend on the owner's PC**

Run: `cd backend && dotnet build MLHub.sln`
Expected: `Build succeeded`, `0 Error(s)`.
