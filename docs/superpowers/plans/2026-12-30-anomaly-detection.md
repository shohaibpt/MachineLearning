# Unusual Months (Anomaly Detection) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Pick a pilot on a new page and see which months had unusually high or low flying minutes.

**Architecture:** Your FastTree models already say how many minutes to expect. A new feature folder, `ML/AnomalyDetection`, subtracts that from the recorded minutes and gives the differences to ML.NET's spike detector. `GET /api/anomalies` returns every month with its result, and an Angular page shows them.

**Tech Stack:** .NET 6, ML.NET 6.0.0 plus `Microsoft.ML.TimeSeries` 6.0.0, xUnit, Angular 21

**Spec:** "Write me another feature in ML.NET to learn."

## Why this feature

- **It is a new kind of problem.** Regression and sentiment analysis learn from known answers. Here nobody has marked which months are unusual.
- **It builds on your work.** It reuses the saved models and monthly totals, and needs no new data or training job.
- **It worked on your data.** I changed each of the 27 pilot-months of 2026, one at a time, and counted how many were flagged:

| Change to one month | Day minutes | Night minutes |
|---|---|---|
| Set to 0 | 27 of 27 | 27 of 27 |
| Halved | 27 of 27 | 21 of 27 |
| 30% higher | 19 of 27 | 9 of 27 |
| 50% higher | 27 of 27 | 18 of 27 |
| Doubled | 27 of 27 | 25 of 27 |

With nothing changed, it flags one month: Shuhaib Khalid's night minutes in December 2025, 1,354 against about 1,215 expected. The data is invented, so treat that as a false alarm.

**A simple rule does about as well.** Flagging differences more than 3 standard deviations from the pilot's average also found all 27 halved day months, and 20 of 27 at night. Build this to learn the method, not because it beats simple statistics.

You can build this before or after sentiment analysis. Neither needs the other.

## What you will learn

| Term | Meaning |
|---|---|
| Unsupervised | There is no label column and so no accuracy score. You test by adding odd values yourself. |
| Residual | Recorded minutes minus expected minutes |
| `DetectIidSpike` | Flags a value that does not fit the values before it |
| P-value | How likely a value this extreme is in normal data. Small means unusual. |
| Confidence | How strict to be. 98 flags a p-value below 0.02. |

**Why residuals?** July is always busy, so 3,000 minutes may be normal in July and odd in January. With both at 99% confidence, the detector found 19 of 27 halved day months from raw minutes, and all 27 from residuals.

## Global Constraints

- Target `net6.0` and C# 10: no primary constructors, `[]` collection expressions or `Lock`.
- `Microsoft.ML.TimeSeries` must be `6.0.0`, the same as `Microsoft.ML`.
- Detector settings: confidence `98`, history `20` months, one series per pilot.
- `ML/PilotHourRegression`, `/api/pilots` and `/api/predictions` stay as they are.
- Stop the running API before building, or Windows locks its files.
- Git covers `backend` only. Three pilot files there have uncommitted changes, so add files by name, never `git add .`.

## Review Focus

- The current month is incomplete, so it would look unusually low: leave it out. (Task 2)
- The detector never flags a pilot's first 19 months, which looks like "normal": return `null`, shown as "Not checked". (Tasks 1 and 3)
- A pilot with fewer than 20 months: every month is "Not checked", with no error. (Task 1)
- A month with no missions has no row, so it cannot be flagged: the page says so. (Task 3)
- Two odd months in a row: the first hides the second. This is a limit of the method, so the page says it can miss some. (Task 3)

---

### Task 1: The spike detector

**Files:**
- Modify: `backend/MLHub.Api/MLHub.Api.csproj`, `backend/MLHub.sln`
- Create: `backend/MLHub.Api/ML/AnomalyDetection/Models/SpikeDetector.cs`
- Test: `backend/MLHub.Tests/MLHub.Tests.csproj`, `backend/MLHub.Tests/SpikeDetectorTests.cs`

**Interfaces:**
- Produces: `class SpikeDetector` with `const int History = 20`, `const double Confidence = 98` and `bool?[] FindSpikes(IReadOnlyList<float> differences)`. Input is oldest first. Each result is `true` (unusual), `false` (normal) or `null` (not checked).

- [ ] **Step 1: Add the package.** In `backend`, run `dotnet add MLHub.Api package Microsoft.ML.TimeSeries --version 6.0.0`.

- [ ] **Step 2: Add the test project**, unless the sentiment plan already created it:

```powershell
dotnet new xunit -n MLHub.Tests -f net6.0
dotnet add MLHub.Tests reference MLHub.Api
dotnet sln add MLHub.Tests
```

Delete the sample `UnitTest1.cs`. If your SDK does not offer `net6.0`, leave out `-f net6.0` and set `<TargetFramework>net6.0</TargetFramework>` in the new project file.

- [ ] **Step 3: Write the failing tests.** `Normal()` returns 30 values: `-100, 40, 90, -60, 30`, repeated 6 times.

| Test | Assertion |
|---|---|
| `NormalMonthsAreNotFlagged` | For `Normal()`, results 0 to 18 are `null` and 19 to 29 are `false` |
| `OneOddMonthIsFlagged`, with `1500` and `-1500` | With index 25 set to that value, only result 25 is `true` |
| `ShortHistoryIsNotJudged` | `{ 10, 5000, -20 }` gives three `null` results |
| `NoMonthsGiveNoResults` | An empty list gives an empty array |

- [ ] **Step 4:** Run `dotnet test MLHub.Tests`. Expected: the build fails because `SpikeDetector` does not exist.

- [ ] **Step 5: Implement `FindSpikes`.** `Point` is a private class with one `float Value` property, and `_ml` is `new MLContext(seed: 1)`. The new ML.NET part is:

```csharp
// Fit() learns nothing here: the detector compares each value with the ones before it.
// That is why it can be given an empty list.
var detector = _ml.Transforms
    .DetectIidSpike("Spike", nameof(Point.Value), Confidence, History)
    .Fit(_ml.Data.LoadFromEnumerable(new List<Point>()));

// Each result holds three numbers: [is it a spike (1 or 0), the value, the p-value]
var results = detector.Transform(data).GetColumn<double[]>("Spike").ToList();
```

Return `null` for every index below `History - 1`, and `result[0] == 1` for the rest.

- [ ] **Step 6:** Run `dotnet test MLHub.Tests`. Expected: 5 passed, plus any sentiment tests.

- [ ] **Step 7: Commit** from `backend`:

```powershell
git add MLHub.sln MLHub.Tests MLHub.Api/MLHub.Api.csproj MLHub.Api/ML/AnomalyDetection
git commit -m "Add spike detector"
```

### Task 2: Answer from the API

**Files:**
- Create in `backend/MLHub.Api/ML/AnomalyDetection/`: `Models/MonthCheck.cs`, `Detection/AnomalyService.cs`, `Controllers/AnomaliesController.cs`, `AnomalyRegistration.cs`
- Modify: `backend/MLHub.Api/Program.cs`
- Test: `backend/MLHub.Tests/AnomalyServiceTests.cs`

**Interfaces:**
- Consumes: `SpikeDetector.FindSpikes`, and your existing `ModelStore.Get()` and `PilotModel.Predict`
- Produces:
  - `record MonthCheck(int Year, int Month, MinutesCheck Day, MinutesCheck Night)`
  - `record MinutesCheck(float Actual, float Expected, bool? IsUnusual)`
  - `class AnomalyService` with constructor `(ModelStore store)`, `bool IsReady` and `List<MonthCheck>? GetMonths(string pilotId, DateTime today)`, which returns null for a pilot with no history
  - `IServiceCollection AddAnomalyDetection(this IServiceCollection services)`, registering one shared `AnomalyService`
  - `GET /api/anomalies?pilotId=1001`, returning an array of `{"year":2026,"month":9,"day":{"actual":2361,"expected":2524,"isUnusual":false},"night":{...}}`

- [ ] **Step 1: Write the failing tests.** A helper makes 33 rows for pilot `"1"`, January 2024 to September 2026. Day is 2000 and night is 700, each plus the repeating values from Task 1. It can add 3000 to one day value. It trains both models with `PilotModel`, saves them with `ModelFile.Save` to a temporary file, and returns an `AnomalyService` over a `ModelStore` for that file (use `NullLogger<ModelStore>.Instance`).

| Test | Assertion |
|---|---|
| `FlagsOnlyTheOddDayMonth` | With 3000 added at index 30 and today 30 December 2026: 33 months, only July 2026 has `Day.IsUnusual == true`, and no night is unusual |
| `LeavesOutTheCurrentMonth` | With today 10 September 2026: 32 months, the last being August |
| `UnknownPilotGivesNull` | `GetMonths("9", today)` is null |

- [ ] **Step 2:** Run `dotnet test MLHub.Tests`. Expected: the build fails because `AnomalyService` does not exist.

- [ ] **Step 3: Implement `GetMonths`.** Read the store once. Keep this pilot's rows from before the current month, oldest first. Do this for day, then for night:
  1. Get the expected minutes with `PilotModel.Predict`.
  2. Pass recorded minus expected to `FindSpikes`.
  3. Round the expected minutes only for the answer.

- [ ] **Step 4: Implement the controller** in the style of `PredictionsController`: `[BindRequired] long pilotId`, the same 503 and 404 messages, and `DateTime.Today` for `today`. Call `AddAnomalyDetection()` in `Program.cs` after `AddPilotHoursTraining`.

- [ ] **Step 5:** Run `dotnet test MLHub.Tests`. Expected: 8 passed, plus any sentiment tests.

- [ ] **Step 6: Try it.** Start the API and open http://localhost:5080/scalar/v1

| `pilotId` | Expected |
|---|---|
| `1001` | 200, 34 months, the first 19 with `isUnusual: null`, none unusual |
| `1002` | 200, 33 months, only night in December 2025 unusual |
| `9` | 404 |
| missing | 400 |

- [ ] **Step 7: Make an unusual month.** This adds one mission to your sample database:

```sql
INSERT INTO "PilotMissions" ("pilotId", "MissionDate", "dayFlyMinutes", "NightFlyMinutes")
SELECT "Id", '2026-09-20 10:00', 3000, 0 FROM "Pilots" WHERE "pilotNumber" = 1001;
```

Wait for the next training run (one minute with your testing setting), then ask for pilot 1001 again. Expected: day in September 2026 is unusual, with 5,361 recorded and about 3,431 expected. Expected was 2,524 before, because the model also learned from the odd month. Then remove the mission:

```sql
DELETE FROM "PilotMissions" WHERE "MissionDate" = '2026-09-20 10:00' AND "dayFlyMinutes" = 3000;
```

It should say 1 row was deleted. After the next training run, nothing is flagged for pilot 1001.

- [ ] **Step 8:** Run `sh scripts/verify.sh check` in Git Bash, from `backend`. Expected: `SAME`, so the pilot answers did not change.

- [ ] **Step 9: Commit** `MLHub.Api/ML/AnomalyDetection`, `MLHub.Api/Program.cs` and `MLHub.Tests` with the message `Add unusual months API`.

### Task 3: Add the page

**Files:**
- Create: `frontend/src/app/services/anomaly.service.ts`, and `unusual-months.ts`, `.html` and `.scss` in `frontend/src/app/unusual-months/`
- Modify: `frontend/src/app/app.routes.ts`, `frontend/src/app/home/home.html`, `frontend/src/app/home/home.scss`

**Interfaces:**
- Consumes: `GET /api/anomalies`, and `PilotService.getPilots()`
- Produces: `interface MinutesCheck { actual: number; expected: number; isUnusual: boolean | null }`, `interface MonthCheck { year: number; month: number; day: MinutesCheck; night: MinutesCheck }`, `AnomalyService.getMonths(pilotNumber: string): Observable<MonthCheck[]>` and `class UnusualMonths`

- [ ] **Step 1: Write the service**, following `pilot.service.ts`.
- [ ] **Step 2: Add the route** `unusual-months` with the title `Unusual Months`, above the `**` route, and a link to it on the home page. `.sentiment-link` has a fixed position, so place the new link where the two do not overlap, on narrow screens too.
- [ ] **Step 3: Build the page** with the layout and styles of the Sentiment Analysis page. Load the pilots and handle errors as `home.ts` does. Choosing a pilot loads the months into a table, newest first, with Month, Day and Night columns.
- [ ] **Step 4: Word each cell from `isUnusual`:**

| `isUnusual` | Shown |
|---|---|
| `true`, recorded above expected | `5,361, unusually high (expected 3,431)`, highlighted |
| `true`, recorded below expected | the same with `unusually low` |
| `false` | `2,361` |
| `null` | `2,284`, with `Not checked` in a lighter colour |

Above the table, show how many months are unusual, or "No unusual months found." Below it, show: "The first 19 months are not checked, because there is too little history. Months without missions are not listed. This check can miss some unusual months and flag some normal ones."

- [ ] **Step 5:** Run `npm run build` in `frontend`. Expected: no errors.
- [ ] **Step 6: Check in the browser.** Shuhaib Khalid shows one highlighted month, the other two pilots show none, and with the API stopped an error message appears.

## Experiments for afterwards

1. **Change the confidence.** At 95, unchanged data gave 3 flags instead of 1. At 99.5 it gave none, but found 16 of 27 halved night months instead of 21.
2. **Change the history.** With 6 months at 98 confidence, unchanged data gave 13 false alarms.
3. **Try two odd months in a row.** In a test with two equal spikes together, only the first was flagged. The first one makes the second look normal.
4. **Compare with `DetectIidChangePoint`.** It looks for a lasting change, such as a pilot moving to part-time, instead of one odd month. I have not tried it on your data.

## What was tested

Tasks 1 and 2 were built and run on a copy of your backend, on Linux with the .NET 8 runtime and a PostgreSQL 16 database holding your 100 monthly totals. All the test results, API answers and counts above come from there, except the 503 answer, the `dotnet new`, `dotnet add` and `dotnet sln` commands and `verify.sh`, which were not run. Task 3 has not been built. Nothing was run or changed on your PC, apart from saving this plan.
