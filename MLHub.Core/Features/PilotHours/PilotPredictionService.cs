namespace MLHub.Core.Features.PilotHours;

public record PilotPrediction(
    string PilotId, int Year, int Month,
    float DayFlyMinutes, float NightFlyMinutes,
    float? ActualDay, float? ActualNight);   // actuals are null for months not flown yet

// Answers questions from the data the trainer saved.
public class PilotPredictionService(ModelStore store)
{
    private readonly PilotModel _pilotModel = new();

    // False until the trainer has saved its first file.
    public bool IsReady => store.Get() is not null;

    // Returns every pilot, sorted by pilot number, as of the last training run.
    public IEnumerable<Pilot> GetPilots()
    {
        return store.Get()?.Pilots ?? [];
    }

    // Returns null when there is no history for the pilot.
    public PilotPrediction? Predict(string pilotId, int year, int month)
    {
        // Read once, so the models and rows come from the same training run.
        var data = store.Get();
        if (data is null || !data.Rows.Any(r => r.PilotId == pilotId)) return null;

        var input = new MissionRow { PilotId = pilotId, Year = year, Month = month };
        var recorded = data.Rows.FirstOrDefault(r => r.PilotId == pilotId && r.Year == year && r.Month == month);

        return new PilotPrediction(
            pilotId, year, month,
            MathF.Round(_pilotModel.Predict(data.DayModel, input)),
            MathF.Round(_pilotModel.Predict(data.NightModel, input)),
            recorded?.DayFlyMinutes,
            recorded?.NightFlyMinutes);
    }
}
