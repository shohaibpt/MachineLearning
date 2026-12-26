# Remove the API Connection String and Change the Database Password

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** No password in any project file, and the old `admin` password no longer works.

**Architecture:** `MLHub.Api` only reads `models/pilot-models.zip`, so its connection string is deleted, not moved. `MLHub.Trainer` already reads its connection string from user secrets, so only the password in it changes. `La Escuela` signs in to the same server as `admin`, so its secret changes at the same time.

**Tech Stack:** .NET 9 user secrets, PostgreSQL in Docker (`pgvector-db`, port 5435)

**Spec:** "Remove the connection string from `MLHub.Api/appsettings.json`. The API never uses it, and your `.gitignore` only keeps it out of Git. Change that password too, and keep the Trainer's copy in user secrets."

## Current state (checked 2026-12-26)

| Place | Holds the password | Action |
|---|---|---|
| `backend/MLHub.Api/appsettings.json` | Yes | Delete the section |
| `backend_backup_2026-12-26/PilotHoursApi/appsettings.json` | Yes | Delete the section |
| User secrets `pilothours-trainer` (Trainer) | Yes | New password |
| User secrets `78fe5b78-e6ce-4e88-8d04-bbc4215cba75` (`La Escuela`, database `EscuelaDB`, user `admin`) | Yes | New password |
| `MLHub.Trainer/appsettings.example.json`, `PLAN.md` | Placeholder only | None |

## Global Constraints

- Never write the new password into a project file, a command line or a chat message.
- Keep both `UserSecretsId` values in this solution unchanged.
- In `appsettings.json`, keep `Logging` and `AllowedHosts`.
- The folder is not a Git repository, so there are no commit steps.

## Review Focus

- `La Escuela` left with the old password: it fails to sign in. Task 2 updates and tests it.
- Another tool that signs in as `admin` (pgAdmin, a script, a second PC): it needs the new password too. Only `F:\Claude` and `F:\Claude 2027` were searched.
- A password containing `;`, `'` or `"` breaks the connection string: use letters and digits only, 24 or more.
- A Trainer that is still running keeps trying the old password: stop it first.
- A container rebuilt with an empty data volume takes the password from its `POSTGRES_PASSWORD` setting again: update that setting wherever you create the container.

---

### Task 1: Remove the connection string from the API

**Files:**
- Modify: `backend/MLHub.Api/appsettings.json`
- Modify: `backend_backup_2026-12-26/PilotHoursApi/appsettings.json`

- [ ] **Step 1:** In both files, delete the whole `ConnectionStrings` section and the comma before it.
- [ ] **Step 2:** Start the API from `backend`: `dotnet run --project MLHub.Api --launch-profile http`
- [ ] **Step 3:** In a second terminal, run `curl.exe "http://localhost:5080/api/predictions?pilotId=1001&year=2026&month=12"`. Expected: JSON with `dayFlyMinutes` and `nightFlyMinutes`. This shows the API works without the database.
- [ ] **Step 4:** Stop the API.

Do not use `scripts/verify.sh check` here. Its baseline still has the old pilot names.

### Task 2: Change the password

Do this in one sitting. Between steps 2 and 4 neither application can sign in.

**Files:**
- Modify (outside the projects): the two `secrets.json` files under `%APPDATA%\Microsoft\UserSecrets\`

- [ ] **Step 1:** Stop the Trainer and `La Escuela`. Generate a new password in a password manager.
- [ ] **Step 2:** Change it. `psql` asks for it twice and does not show it:

```powershell
docker exec -it pgvector-db psql -U admin -d MLNetDB -c "\password admin"
```

- [ ] **Step 3:** Update the Trainer's secret. Replace only the value after `Password=`, then save:

```powershell
notepad "$env:APPDATA\Microsoft\UserSecrets\pilothours-trainer\secrets.json"
```

- [ ] **Step 4:** Do the same for `La Escuela`:

```powershell
notepad "$env:APPDATA\Microsoft\UserSecrets\78fe5b78-e6ce-4e88-8d04-bbc4215cba75\secrets.json"
```

- [ ] **Step 5:** From `backend`, run `dotnet run --project MLHub.Trainer -- evaluate`. Expected: one accuracy line for day minutes and one for night minutes.
- [ ] **Step 6:** Check that the old password is rejected. It is retired now, so typing it is safe:

```powershell
$env:ConnectionStrings__MLNetDB = "Host=localhost;Port=5435;Database=MLNetDB;Username=admin;Password=<old password>"
dotnet run --project MLHub.Trainer -- evaluate
Remove-Item Env:ConnectionStrings__MLNetDB
```

Expected: `28P01: password authentication failed for user "admin"`.

- [ ] **Step 7:** Start `La Escuela` and open a page that reads data. Expected: it loads with no sign-in error.
- [ ] **Step 8:** Start the API and the Trainer again. After about 70 seconds the Trainer logs `Trained on ... monthly totals and saved ...pilot-models.zip`.

**If something fails:** run step 2 again and set whichever password you want to use. Commands run inside the container don't ask for the old one.
