using Microsoft.ML;
using Microsoft.ML.Data;

namespace MLHub.Core.Features.PilotHours;

public class MissionRow
{
    public string PilotId { get; set; } = "";
    public float Year { get; set; }
    public float Month { get; set; }
    public float DayFlyMinutes { get; set; }
    public float NightFlyMinutes { get; set; }

    // December and January are neighbours, but 12 and 1 look far apart.
    // Placing the month on a circle fixes that.
    public float MonthSin => MathF.Sin(2 * MathF.PI * Month / 12);
    public float MonthCos => MathF.Cos(2 * MathF.PI * Month / 12);
}

public class MinutesPrediction
{
    [ColumnName("Score")] public float Minutes { get; set; }
}

public class PilotModel
{
    private readonly MLContext _ml = new(seed: 1);

    // label is "DayFlyMinutes" or "NightFlyMinutes": one model for each
    public ITransformer Train(IEnumerable<MissionRow> rows, string label)
    {
        var data = _ml.Data.LoadFromEnumerable(rows);

        // Predicts flying minutes from the pilot and the month.
        // This only describes the steps. Nothing is learned until Fit() is called.
        //
        // Example: pilot 1001 in December becomes Features = [1, 0, 0, 0, 1]
        //   [1, 0, 0]  which pilot: one column each for 1001, 1002, 1003
        //   [0, 1]     which month: MonthSin and MonthCos for December
        var pipeline =
            // 1. Turn the pilot ID into 0/1 columns, with a single 1 marking the pilot.
            //    An ID is a name, not an amount, so it must not be used as a plain number.
            _ml.Transforms.Categorical.OneHotEncoding("PilotEncoded", nameof(MissionRow.PilotId))

            // 2. Join all inputs into one column. The trainer looks for the name "Features".
            .Append(_ml.Transforms.Concatenate("Features",
                "PilotEncoded", nameof(MissionRow.MonthSin), nameof(MissionRow.MonthCos)))

            // 3. Learn to predict the label (day or night minutes) using decision trees.
            .Append(_ml.Regression.Trainers.FastTree(labelColumnName: label));

        // Good to know:
        // - The trained model includes steps 1 and 2, so new inputs are converted the same way.
        // - The year is not a feature: December 2026 and December 2027 get the same prediction.
        // - A pilot who is not in the training data becomes [0, 0, 0]. Retrain to include them.
        // - Each pilot adds a column, so accuracy may drop with hundreds of pilots.
        return pipeline.Fit(data);
    }

    public float Predict(ITransformer model, MissionRow input)
    {
        // A PredictionEngine is not safe to share between web requests, so make one per call.
        using var engine = _ml.Model.CreatePredictionEngine<MissionRow, MinutesPrediction>(model);
        return MathF.Max(0, engine.Predict(input).Minutes);
    }
}
