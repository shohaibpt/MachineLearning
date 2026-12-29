namespace MLHub.Api.ML.PilotHourRegression.Prediction;

public record PilotPrediction(
    string PilotId, int Year, int Month,
    float DayFlyMinutes, float NightFlyMinutes,
    float? ActualDay, float? ActualNight);   // actuals are null for months not flown yet
