using MLHub.Api.ML.PilotHourRegression.Models;

namespace MLHub.Api.ML.PilotHourRegression.Training;

public static class Evaluation
{
    // Learn from the older months, then check against the most recent ones.
    public static void Run(List<MissionRow> rows, PilotModel pilotModel)
    {
        bool IsOld(MissionRow r) => r.Year * 12 + r.Month <= 2025 * 12 + 10;   // up to October 2025
        var train = rows.Where(IsOld).ToList();
        var test = rows.Where(r => !IsOld(r)).ToList();

        Report("DayFlyMinutes", r => r.DayFlyMinutes);
        Report("NightFlyMinutes", r => r.NightFlyMinutes);

        void Report(string label, Func<MissionRow, float> actual)
        {
            var model = pilotModel.Train(train, label);
            var modelError = test.Average(r => MathF.Abs(actual(r) - pilotModel.Predict(model, r)));
            // Simple guess: this pilot's average for the same month in earlier years
            var guessError = test.Average(r => MathF.Abs(actual(r) -
                train.Where(t => t.PilotId == r.PilotId && t.Month == r.Month).Average(actual)));
            Console.WriteLine($"{label}: model is off by {modelError:0} minutes, simple guess by {guessError:0}");
        }
    }
}
