using Microsoft.ML.Data;

namespace MLHub.Api.ML.PilotHourRegression.Models;

public class MinutesPrediction
{
    [ColumnName("Score")] public float Minutes { get; set; }
}
