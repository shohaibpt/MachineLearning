using MLHub.Api.ML.PilotHourRegression.Data;
using MLHub.Api.ML.PilotHourRegression.Models;

namespace MLHub.Api.ML.PilotHourRegression.Prediction;

// Answers questions from the data the trainer saved.
public class PilotPredictionService
{
    private readonly ModelStore _store;
    private readonly PilotModel _pilotModel = new();

    public PilotPredictionService(ModelStore store) => _store = store;

    // False until the trainer has saved its first file.
    public bool IsReady => _store.Get() is not null;

    // Returns every pilot, sorted by pilot number, as of the last training run.
    public IEnumerable<Pilot> GetPilots()
    {
        return _store.Get()?.Pilots ?? Enumerable.Empty<Pilot>();
    }

    // Returns null when there is no history for the pilot.
    public PilotPrediction? Predict(string pilotId, int year, int month)
    {
        // Read once, so the models and rows come from the same training run.
        var data = _store.Get();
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
