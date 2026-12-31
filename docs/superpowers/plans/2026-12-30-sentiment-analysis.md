# Sentiment Analysis Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Type a comment on the Sentiment Analysis page and see whether ML.NET thinks it is positive or negative, and how sure it is.

**Architecture:** A new feature folder, `ML/SentimentAnalysis`, sits beside `ML/PilotHourRegression`. `dotnet run -- train-sentiment` reads a labelled text file, prints the accuracy and saves a model file. The API loads that file and answers `POST /api/sentiment`, which the Angular page calls.

**Tech Stack:** .NET 6, ML.NET 6.0.0 (already installed), xUnit, Angular 21

**Spec:** "What is the next feature I have to learn in ML.NET?", plus the existing page `frontend/src/app/sentiment-analysis`, which says "Connect a source of labelled reviews or comments to start training models."

## Why this feature

| | Sentiment analysis | Time-series forecasting |
|---|---|---|
| New idea | Classification: predict yes or no, from text | Predict the next values of a series |
| Data | 1,000 free labelled comments | 33 or 34 months per pilot |
| Result in a trial | 79% correct, against 50% for guessing | Worse than your current model in every setting tried |
| In your app | The page exists and is empty | Would compete with the pilot predictor |

In the trial, forecasting (`ForecastBySsa`) learned from your months up to October 2025 and predicted the rest. Its day minutes were off by 503 or more on average. FastTree was off by 163 and the simple guess by 177. Forecasting must be given more than twice as many months as its window, so a 12-month window needs at least 25 months, and only 22 or 23 are left once a year is held back for testing. Come back to it with 4 or more years of data.

## What you will learn

| Term | Meaning | Compared with the pilot model |
|---|---|---|
| Binary classification | Predicts one of two answers | Regression predicts a number |
| `FeaturizeText` | Turns text into numbers, from its words and groups of letters | Does the job of `OneHotEncoding` |
| Probability | How sure the model is, from 0 to 1 | New |
| Accuracy | Share of answers that are right | Replaces "off by N minutes" |
| Confusion matrix | Counts each kind of right and wrong answer | New |

## Global Constraints

- Target `net6.0` and C# 10: no primary constructors, `[]` collection expressions or `Lock`.
- `Microsoft.ML` stays at `6.0.0`. The API project needs no new package.
- `/api/pilots`, `/api/predictions` and the pilot training stay as they are.
- Training runs only by command. The comments file does not change, so `TrainingWorker` must not retrain it.
- Stop the running API before building, or Windows locks its files.
- Git covers `backend` only. Three pilot files there have uncommitted changes, so add files by name, never `git add .`.

## Review Focus

- Text with no words the model knows, such as Arabic or only numbers: it returns about 54% positive, so the page must say "Not sure". (Task 3)
- Double negatives, such as "Not bad at all!": the model wrongly says negative. This is a limit of the method, so the page says it can be wrong. (Task 3)
- Empty text, only spaces, or more than 1,000 characters: 400, never a prediction. (Task 2)
- API started before training: 503 with a clear message. (Task 2)
- Comments file missing or incomplete: training stops and the old model file stays. (Task 1)

---

### Task 1: Train, measure and save the model

**Files:**
- Create: `backend/data/yelp_labelled.txt`
- Create in `backend/MLHub.Api/ML/SentimentAnalysis/`: `Models/CommentRow.cs`, `Models/SentimentPrediction.cs`, `Models/SentimentModel.cs`, `Training/SentimentTraining.cs`, `SentimentRegistration.cs`
- Modify: `backend/MLHub.Api/Program.cs`, `backend/MLHub.sln`
- Test: `backend/MLHub.Tests/MLHub.Tests.csproj`, `backend/MLHub.Tests/SentimentModelTests.cs`

**Interfaces:**
- Produces:
  - `class CommentRow { string Text; bool IsPositive; }`, as properties. `Text` is file column 0. `IsPositive` is file column 1, named `"Label"` for ML.NET.
  - `class SentimentPrediction { bool IsPositive; float Probability; }`, as properties. `IsPositive` maps to `"PredictedLabel"`. `Probability` is the chance that the text is positive.
  - `class SentimentModel` with `IDataView LoadComments(string path)`, `ITransformer Train(IDataView comments)`, `CalibratedBinaryClassificationMetrics Evaluate(IDataView comments)`, `SentimentPrediction Predict(ITransformer model, string text)`, `void Save(ITransformer model, IDataView comments, string path)`, `ITransformer Load(string path)`
  - `static void SentimentTraining.Run(string dataPath, string modelPath)`
  - `static string SentimentRegistration.GetDataPath(string contentRoot)` and `static string SentimentRegistration.GetModelPath(IConfiguration configuration, string contentRoot)`

- [ ] **Step 1: Get the comments**

First, with the API running, run `sh scripts/verify.sh save` in Git Bash from `backend`. It records today's pilot answers for the check in Task 2.

Download the [UCI Sentiment Labelled Sentences](https://archive.ics.uci.edu/dataset/331/sentiment+labelled+sentences) zip and copy `yelp_labelled.txt` to `backend/data/`. Each line is a comment, a tab, then 1 (positive) or 0 (negative). The licence is CC BY 4.0, so credit "Kotzias et al., KDD 2015" if you publish it.

- [ ] **Step 2: Create the test project**

```powershell
cd "F:\Claude 2027\ML.net 2027\backend"
dotnet new xunit -n MLHub.Tests -f net6.0
dotnet sln add MLHub.Tests
dotnet add MLHub.Tests reference MLHub.Api
```

If the `net6.0` template is not offered, create it without `-f`. Then set `TargetFramework` to `net6.0`, `Microsoft.NET.Test.Sdk` to 17.3.2, `xunit` to 2.4.2 and `xunit.runner.visualstudio` to 2.4.5. Delete the sample `UnitTest1.cs`.

- [ ] **Step 3: Write the failing tests** in `SentimentModelTests.cs`

`DataPath` is `backend/data/yelp_labelled.txt`, found by going four folders up from `AppContext.BaseDirectory`. `_sentiment` is a `new SentimentModel()`.

| Test | Asserts |
|---|---|
| `LoadsEveryComment` | 1,000 rows, 500 positive, and the first text is `Wow... Loved this place.` |
| `MissingFileIsReported` | `LoadComments("missing.txt")` throws `FileNotFoundException` |
| `BeatsGuessing` | `Evaluate(...).Accuracy > 0.70` |
| `SavedModelGivesTheSameAnswers` | For "The food was great!" (positive) and "The service was terrible." (negative), the `Probability` is equal before saving and after loading |

- [ ] **Step 4:** Run `dotnet test MLHub.Tests`. Expected: the build fails because `SentimentModel` does not exist.

- [ ] **Step 5: Implement the classes above.** The new ML.NET part is this pipeline in `Train`:

```csharp
var pipeline =
    // 1. Turn the text into numbers. The trainer looks for the name "Features".
    _ml.Transforms.Text.FeaturizeText("Features", nameof(CommentRow.Text))

    // 2. Learn which words point to positive and which to negative.
    .Append(_ml.BinaryClassification.Trainers.SdcaLogisticRegression(
        new SdcaLogisticRegressionBinaryTrainer.Options { NumberOfThreads = 1 }));   // repeatable
```

- `_ml` is `new MLContext(seed: 1)`, as in `PilotModel`.
- `LoadComments` checks that the file exists, then uses `LoadFromTextFile<CommentRow>` with a tab separator and no header.
- `Evaluate` uses `TrainTestSplit` with `testFraction: 0.2`, trains on the 80%, and measures on the 20%.
- `Save` writes `path + ".tmp"`, then moves it over the old file, as `ModelFile` does.
- `Predict` makes a new `PredictionEngine` for each call, as `PilotModel` does.

- [ ] **Step 6:** Run `dotnet test MLHub.Tests`. Expected: 4 passed.

- [ ] **Step 7: Add the command**

`Run` loads the file, stops with an error if it holds fewer than 1,000 rows, evaluates, prints accuracy, AUC, F1 and `ConfusionMatrix.GetFormattedConfusionTable()`, then trains on all rows and saves. The data path is `../data/yelp_labelled.txt` from the content root. The model path is `sentiment-model.zip` in the `TrainingJob:ModelFolder` folder, or `../models` if that is not set. In `Program.cs`, handle `args.Contains("train-sentiment")` straight after the `if (evaluate)` block, and return before the web server starts.

- [ ] **Step 8:** In `backend/MLHub.Api`, run `dotnet run -- train-sentiment`. Expected: about 79% accuracy, 90% AUC and 78% F1, a confusion table, and `backend/models/sentiment-model.zip`.

- [ ] **Step 9: Commit**

```powershell
git add data/yelp_labelled.txt MLHub.sln MLHub.Tests MLHub.Api/Program.cs MLHub.Api/ML/SentimentAnalysis
git commit -m "Add sentiment model and training command"
```

Run this from `backend`.

### Task 2: Answer from the API

**Files:**
- Create in `backend/MLHub.Api/ML/SentimentAnalysis/`: `Prediction/SentimentService.cs`, `Controllers/SentimentController.cs`
- Modify: `SentimentRegistration.cs`, `backend/MLHub.Api/Program.cs`
- Test: `backend/MLHub.Tests/SentimentServiceTests.cs`

**Interfaces:**
- Consumes: `SentimentModel`, `SentimentPrediction`, `SentimentRegistration.GetModelPath`
- Produces:
  - `class SentimentService` with constructor `(string modelPath)` and `SentimentPrediction? Predict(string text)`, which returns null when there is no model file
  - `IServiceCollection AddSentimentAnalysis(this IServiceCollection services, IConfiguration configuration, string contentRoot)`, registering one shared `SentimentService`
  - `POST /api/sentiment` with body `{"text": "..."}`, returning `{"isPositive": true, "probability": 0.93}`

- [ ] **Step 1: Write the failing tests:** `NoModelFileGivesNull` (`new SentimentService("missing.zip").Predict("Great")` is null) and `UsesTheSavedModel` (train and save to a temporary folder; "The food was great!" is positive).
- [ ] **Step 2:** Run `dotnet test MLHub.Tests`. Expected: the build fails because `SentimentService` does not exist.
- [ ] **Step 3: Implement the service.** Load the model once, on first use, with `Lazy<ITransformer?>`. After training again, restart the API.
- [ ] **Step 4: Implement the controller** in the style of `PredictionsController`. The body is `record SentimentRequest([Required, StringLength(1000)] string Text)`; `[ApiController]` then returns 400 by itself. A null prediction returns 503 with "The sentiment model is not trained yet." Call `AddSentimentAnalysis` in `Program.cs` after `AddPilotHoursTraining`.
- [ ] **Step 5:** Run `dotnet test MLHub.Tests`. Expected: 6 passed.
- [ ] **Step 6: Try it** at http://localhost:5080/scalar/v1

| Text | Expected |
|---|---|
| `The food was great!` | 200, positive, about 0.93 |
| `The service was terrible.` | 200, negative, about 0.08 |
| empty, or only spaces | 400 |
| 1,001 characters | 400 |
| any text, with `sentiment-model.zip` renamed and the API restarted | 503 |

- [ ] **Step 7:** Run `sh scripts/verify.sh check` in Git Bash, from `backend`. Expected: `SAME`, so the pilot answers did not change.
- [ ] **Step 8: Commit** `MLHub.Api/ML/SentimentAnalysis`, `MLHub.Api/Program.cs` and `MLHub.Tests` with the message `Add sentiment API`.

### Task 3: Connect the page

**Files:**
- Create: `frontend/src/app/services/sentiment.service.ts`
- Modify: `frontend/src/app/sentiment-analysis/sentiment-analysis.ts`, `.html`, `.scss`

**Interfaces:**
- Consumes: `POST /api/sentiment`
- Produces: `interface SentimentResult { isPositive: boolean; probability: number }` and `SentimentService.analyse(text: string): Observable<SentimentResult>`

- [ ] **Step 1: Write the service**, following `pilot.service.ts` and using `environment.apiUrl`.
- [ ] **Step 2: Replace the "No text data yet" card** with a labelled text box (`maxlength="1000"`), an "Analyse" button and a result area. Use signals and an error message as `home.ts` does. Disable the button while the text is blank or a request is running, and clear the old result when the text changes.
- [ ] **Step 3: Word the result from `probability`:**

| Probability | Shown |
|---|---|
| 0.6 or more | `Positive (93% sure)` |
| 0.4 or less | `Negative (92% sure)`, which is 1 minus the probability |
| between | `Not sure` |

Under the result, show: "Learned from 1,000 restaurant reviews in English. It is wrong about 1 time in 5."

- [ ] **Step 4:** Run `npm run build` in `frontend`. Expected: no errors.
- [ ] **Step 5: Check in the browser.** "The food was great!" shows Positive, "The service was terrible." shows Negative, `12345` shows Not sure, and with the API stopped an error message appears.

## Experiments for afterwards

1. **Another trainer.** In a 5-part cross-check, SDCA and FastTree both got 79%, and `LbfgsLogisticRegression` got 69%.
2. **Another subject.** Trained on restaurants, the model got 76% on Amazon reviews and 68% on film reviews. The other two files in the zip let you repeat this.
3. **Your own subject.** The page has a cricket theme. A few hundred labelled cricket comments would teach you more than any setting change.

## What was tested

Tasks 1 and 2 were built and run on a copy of your backend, on Linux with the .NET 8 runtime. The accuracy, probabilities and API responses above come from that run, except the 1,000-row check in `Run`, which was not run. The comments came from a GitHub copy of the UCI file, not the UCI download. Task 3 has not been built. Nothing was run or changed on your PC, apart from saving this plan.
