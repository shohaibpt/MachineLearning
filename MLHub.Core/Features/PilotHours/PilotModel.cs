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
        var pipeline = _ml.Transforms.Categorical.OneHotEncoding("PilotEncoded", nameof(MissionRow.PilotId))
            .Append(_ml.Transforms.Concatenate("Features",
                "PilotEncoded", nameof(MissionRow.MonthSin), nameof(MissionRow.MonthCos)))
            .Append(_ml.Regression.Trainers.FastTree(labelColumnName: label));
        return pipeline.Fit(data);
    }

    public float Predict(ITransformer model, MissionRow input)
    {
        // A PredictionEngine is not safe to share between web requests, so make one per call.
        using var engine = _ml.Model.CreatePredictionEngine<MissionRow, MinutesPrediction>(model);
        return MathF.Max(0, engine.Predict(input).Minutes);
    }
}
